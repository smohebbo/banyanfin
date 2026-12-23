using System.Data;
using Banyan.Entities.Models;
using Banyan.Entities.Models.adSchema;
using Banyan.Entities.Models.clSchema;
using Banyan.Utiltiy;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace Banyan.Repository.Models;

public interface IClientRepository
{
    Task<IReadOnlyList<Client_GetResult>> GetAllAsync(byte[] token, string secretKey, int sessionId,string searchTerm, int rows, CancellationToken cancellationToken = default);
    Task<int> AddAsync(byte[] token, string secretKey, Client client, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(byte[] token, string secretKey, Client client, CancellationToken cancellationToken = default);
    Task<Client_GetResult?> GetByIdAsync(byte[] token, string secretKey, int clientId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SubscriptionType>> GetSubscriptionTypesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ClientStatus>> GetClientStatusesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Profession>> GetProfessionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default);
}

public sealed class ClientRepository : IClientRepository
{
    private readonly BanyanFinContext _context;

    public ClientRepository(BanyanFinContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Client_GetResult>> GetAllAsync(
        byte[] token,
        string secretKey,
        int sessionId,
        string searchTerm,
        int rows,
        CancellationToken cancellationToken = default
        )
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentException.ThrowIfNullOrWhiteSpace(secretKey);
        if (token.Length is 0 or > 256)
        {
            throw new ArgumentOutOfRangeException(nameof(token), "The session token must contain between 1 and 256 bytes.");
        }

        if (secretKey.Length > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(secretKey), "The configured secret key exceeds the stored procedure limit.");
        }

        var clients = new List<Client_GetResult>();

        var connection = _context.Database.GetDbConnection();
        var openedHere = connection.State == ConnectionState.Closed;
        if (openedHere)
        {
            await _context.Database.OpenConnectionAsync(cancellationToken);
        }

        try
        {
            await SearchAsync(searchTerm, rows);
        }
        finally
        {
            if (openedHere)
            {
                await _context.Database.CloseConnectionAsync();
            }
        }

        return clients;
        //MCG:22-dec-2026: renamed from ReadClientTypeAsync. Changed it for it is now a client search function, calls cl.Client_Search procedure. it's name should also be changed
        async Task SearchAsync(string searchTerm, int maxRows)
        {
            //await using var command = new SqlCommand("[cl].[Client_Get]", (SqlConnection)connection)
            await using var command = new SqlCommand("[cl].[Client_Search]", (SqlConnection)connection)
            {
                CommandType = CommandType.StoredProcedure,
                Transaction = _context.Database.CurrentTransaction?.GetDbTransaction() as SqlTransaction
            };

            command.Parameters.Add("@Token", SqlDbType.VarBinary, 256).Value = token;
            command.Parameters.Add("@SecretKey", SqlDbType.VarChar, 100).Value = secretKey;
            command.Parameters.Add("@Search", SqlDbType.NVarChar).Value = (object?)searchTerm ?? DBNull.Value; ;
            command.Parameters.Add("@MaxRows", SqlDbType.Int).Value = maxRows;
            
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var ordinals = Enumerable.Range(0, reader.FieldCount)
                .ToDictionary(reader.GetName, ordinal => ordinal, StringComparer.OrdinalIgnoreCase);

            while (await reader.ReadAsync(cancellationToken))
            {
                clients.Add(MapClient(reader, ordinals));
            }
            
        }

        //MCG:22-dec-2026: New function for cl.Client_Get as Client ID (@ID) is mandatory now.
        async Task ReadClientByIDAsync(int ClientID,bool isInstitute)
        {
            await using var command = new SqlCommand("[cl].[Client_Get]", (SqlConnection)connection)
            {
                CommandType = CommandType.StoredProcedure,
                Transaction = _context.Database.CurrentTransaction?.GetDbTransaction() as SqlTransaction
            };

            command.Parameters.Add("@Token", SqlDbType.VarBinary, 256).Value = token;
            command.Parameters.Add("@SecretKey", SqlDbType.VarChar, 100).Value = secretKey;
            command.Parameters.Add("@ID", SqlDbType.Int).Value = ClientID;
            command.Parameters.Add("@IsInstitute", SqlDbType.Bit).Value = isInstitute;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var ordinals = Enumerable.Range(0, reader.FieldCount)
                .ToDictionary(reader.GetName, ordinal => ordinal, StringComparer.OrdinalIgnoreCase);

            while (await reader.ReadAsync(cancellationToken))
            {
                clients.Add(MapClient(reader, ordinals));
            }
        }
    }

    public async Task<int> AddAsync(byte[] token, string secretKey, Client client, CancellationToken cancellationToken = default)
    {
        var id = new Banyan.Entities.Models.OutputParameter<int?>();
        if (client.IsInstitute == true)
        {
            await _context.Procedures.ClientInstitution_CreateAsync(token, secretKey, new[] { MapInstitution(client) }, id, cancellationToken: cancellationToken);
        }
        else
        {
            await _context.Procedures.ClientIndividual_CreateAsync(token, secretKey, new[] { MapIndividual(client) }, id, cancellationToken: cancellationToken);
        }
        return id.Value ?? 0;
    }

    public async Task<bool> UpdateAsync(byte[] token, string secretKey, Client client, CancellationToken cancellationToken = default)
    {
        if (client.ID <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(client), "A valid client ID is required for update.");
        }

        if (client.IsInstitute == true)
        {
            var results = await _context.Procedures.ClientInstitution_UpdateAsync(token, secretKey, new[] { MapInstitution(client) }, cancellationToken: cancellationToken);
            return results.Count > 0;
        }

        var resultsIndividual = await _context.Procedures.ClientIndividual_UpdateAsync(token, secretKey, new[] { MapIndividual(client) }, cancellationToken: cancellationToken);
        return resultsIndividual.Count > 0;
    }

    public async Task<Client_GetResult?> GetByIdAsync(byte[] token, string secretKey, int clientId, CancellationToken cancellationToken = default)
    {
        var individual = await _context.Procedures.Client_GetAsync(token, secretKey, clientId, isInstitute: false, cancellationToken: cancellationToken);
        var match = individual.FirstOrDefault(client => client.ID == clientId);
        if (match is not null)
        {
            return match;
        }

        var institution = await _context.Procedures.Client_GetAsync(token, secretKey, clientId, isInstitute: true, cancellationToken: cancellationToken);
        return institution.FirstOrDefault(client => client.ID == clientId);
    }

    public async Task<IReadOnlyList<SubscriptionType>> GetSubscriptionTypesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SubscriptionType.AsNoTracking().Where(item => item.IsActive == true).OrderBy(item => item.Name).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ClientStatus>> GetClientStatusesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ClientStatus.AsNoTracking().Where(item => item.IsActive == true).OrderBy(item => item.Name).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Profession>> GetProfessionsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Profession.AsNoTracking().Where(item => item.IsActive).OrderBy(item => item.Name).ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.District.AsNoTracking().OrderBy(item => item.DistrictName).ToArrayAsync(cancellationToken);
    }

    private static Banyan.Entities.Models.Individual MapIndividual(Client client)
    {
        var details = client.IndividualDetails;
        return new Banyan.Entities.Models.Individual
        {
            ID = client.ID, ClientName = client.ClientName, ClientNameBangla = client.ClientNameBangla,
            ClientLastName = client.ClientLastName, MobileNo = client.MobileNo, EmailID = client.EmailID,
            SubscriptionTypeID = client.SubscriptionTypeID, SubscriptionTypeEffectiveDate = client.SubscriptionTypeEffectiveDate,
            MemberNo = client.MemberNo, IntroducerMemNo = client.IntroducerMemNo, ClientStatusID = client.ClientStatusID,
            ClientStatusEffectiveDate = client.ClientStatusEffectiveDate, IDIssueDate = client.IDIssueDate, IsVerified = client.IsVerified,
            FatherName = details?.FatherName, FatherNameBang = details?.FatherNameBang, FatherClientNo = details?.FatherClientNo,
            MotherName = details?.MotherName, MotherNameBang = details?.MotherNameBang, MotherClientNo = details?.MotherClientNo,
            SpouseName = details?.SpouseName, SpouseNameBang = details?.SpouseNameBang, SpouseClientNo = details?.SpouseClientNo,
            ProfessionID = details?.ProfessionID, Gender = details?.Gender, Religion = details?.Religion,
            MaritalStatus = details?.MaritalStatus, BloodGroup = details?.BloodGroup, DateOfBirth = details?.DateOfBirth,
            PresentAddressID = details?.PresentAddressID, PermanentAddressID = details?.PermanentAddressID,
            EmployerName = details?.EmployerName, EmployerAddressID = details?.EmployerAddressID, NID = details?.NID,
            PassportNo = details?.PassportNo, TIN = details?.TIN, BirthPlaceDistrictID = details?.BirthPlaceDistrictID,
            EducationalQualification = details?.EducationalQualification, BirthCertificateNo = details?.BirthCertificateNo,
            GuardianClientIDIfAssociate = details?.GuardianClientIDIfAssociate
        };
    }

    private static Banyan.Entities.Models.Institution MapInstitution(Client client)
    {
        var details = client.InstitutionDetails;
        return new Banyan.Entities.Models.Institution
        {
            ID = client.ID, ClientName = client.ClientName, ClientNameBangla = client.ClientNameBangla,
            MobileNo = client.MobileNo, EmailID = client.EmailID, SubscriptionTypeID = client.SubscriptionTypeID,
            SubscriptionTypeEffectiveDate = client.SubscriptionTypeEffectiveDate, MemberNo = client.MemberNo,
            IntroducerMemNo = client.IntroducerMemNo, ClientStatusID = client.ClientStatusID,
            ClientStatusEffectiveDate = client.ClientStatusEffectiveDate, IDIssueDate = client.IDIssueDate,
            IsVerified = client.IsVerified, SignatoryName1 = details?.SignatoryName1, SignatoryName2 = details?.SignatoryName2,
            AddressID = details?.AddressID, TradelicenseNo = details?.TradelicenseNo, RegNo = details?.RegNo
        };
    }

    private static Client_GetResult MapClient(
        SqlDataReader reader,
        IReadOnlyDictionary<string, int> ordinals)
    {
        return new Client_GetResult
        {
            ID = ReadRequired<int>(reader, ordinals, nameof(Client_GetResult.ID)),
            ClientName = ReadNullableString(reader, ordinals, nameof(Client_GetResult.ClientName)),
            ClientNameBangla = ReadNullableString(reader, ordinals, nameof(Client_GetResult.ClientNameBangla)),
            IsInstitute = ReadNullable<bool>(reader, ordinals, nameof(Client_GetResult.IsInstitute)),
            MemberNo = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.MemberNo)),
            MobileNo = ReadNullableString(reader, ordinals, nameof(Client_GetResult.MobileNo)),
            EmailID = ReadNullableString(reader, ordinals, nameof(Client_GetResult.EmailID)),
            SubscriptionType = ReadNullableString(reader, ordinals, nameof(Client_GetResult.SubscriptionType)),
            ClientStatus = ReadNullableString(reader, ordinals, nameof(Client_GetResult.ClientStatus))
            /*
            ClientLastName = ReadNullableString(reader, ordinals, nameof(Client_GetResult.ClientLastName)),
            SubscriptionTypeID = ReadNullable<byte>(reader, ordinals, nameof(Client_GetResult.SubscriptionTypeID)),
            SubscriptionTypeEffectiveDate = ReadNullableDate(reader, ordinals, nameof(Client_GetResult.SubscriptionTypeEffectiveDate)),
            IntroducerMemNo = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.IntroducerMemNo)),
            ClientStatusID = ReadNullable<byte>(reader, ordinals, nameof(Client_GetResult.ClientStatusID)),
            ClientStatusEffectiveDate = ReadNullableDate(reader, ordinals, nameof(Client_GetResult.ClientStatusEffectiveDate)),
            IDIssueDate = ReadNullableDate(reader, ordinals, nameof(Client_GetResult.IDIssueDate)),
            IsVerified = ReadRequired<bool>(reader, ordinals, nameof(Client_GetResult.IsVerified)),
            FatherName = ReadNullableString(reader, ordinals, nameof(Client_GetResult.FatherName)),
            FatherNameBang = ReadNullableString(reader, ordinals, nameof(Client_GetResult.FatherNameBang)),
            FatherClientNo = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.FatherClientNo)),
            MotherName = ReadNullableString(reader, ordinals, nameof(Client_GetResult.MotherName)),
            MotherNameBang = ReadNullableString(reader, ordinals, nameof(Client_GetResult.MotherNameBang)),
            MotherClientNo = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.MotherClientNo)),
            SpouseName = ReadNullableString(reader, ordinals, nameof(Client_GetResult.SpouseName)),
            SpouseNameBang = ReadNullableString(reader, ordinals, nameof(Client_GetResult.SpouseNameBang)),
            SpouseClientNo = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.SpouseClientNo)),
            ProfessionID = ReadNullable<byte>(reader, ordinals, nameof(Client_GetResult.ProfessionID)),
            Gender = ReadNullableString(reader, ordinals, nameof(Client_GetResult.Gender)),
            Religion = ReadNullableString(reader, ordinals, nameof(Client_GetResult.Religion)),
            MaritalStatus = ReadNullableString(reader, ordinals, nameof(Client_GetResult.MaritalStatus)),
            BloodGroup = ReadNullableString(reader, ordinals, nameof(Client_GetResult.BloodGroup)),
            DateOfBirth = ReadNullable<DateTime>(reader, ordinals, nameof(Client_GetResult.DateOfBirth)),
            PresentAddressID = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.PresentAddressID)),
            PermanentAddressID = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.PermanentAddressID)),
            EmployerName = ReadNullableString(reader, ordinals, nameof(Client_GetResult.EmployerName)),
            EmployerAddressID = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.EmployerAddressID)),
            NID = ReadNullableString(reader, ordinals, nameof(Client_GetResult.NID)),
            PassportNo = ReadNullableString(reader, ordinals, nameof(Client_GetResult.PassportNo)),
            TIN = ReadNullableString(reader, ordinals, nameof(Client_GetResult.TIN)),
            BirthPlaceDistrictID = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.BirthPlaceDistrictID)),
            EducationalQualification = ReadNullableString(reader, ordinals, nameof(Client_GetResult.EducationalQualification)),
            BirthCertificateNo = ReadNullableString(reader, ordinals, nameof(Client_GetResult.BirthCertificateNo)),
            GuardianClientIDIfAssociate = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.GuardianClientIDIfAssociate)),
            SignatoryName1 = ReadNullableString(reader, ordinals, nameof(Client_GetResult.SignatoryName1)),
            SignatoryName2 = ReadNullableString(reader, ordinals, nameof(Client_GetResult.SignatoryName2)),
            AddressID = ReadNullable<int>(reader, ordinals, nameof(Client_GetResult.AddressID)),
            TradelicenseNo = ReadNullableString(reader, ordinals, nameof(Client_GetResult.TradelicenseNo)),
            RegNo = ReadNullableString(reader, ordinals, nameof(Client_GetResult.RegNo))
            */
        };
    }

    private static T ReadRequired<T>(
        SqlDataReader reader,
        IReadOnlyDictionary<string, int> ordinals,
        string columnName)
    {
        return reader.ReadRequired<T>(ordinals, columnName);
    }

    private static T? ReadNullable<T>(
        SqlDataReader reader,
        IReadOnlyDictionary<string, int> ordinals,
        string columnName)
        where T : struct
    {
        return reader.ReadNullable<T>(ordinals, columnName);
    }

    private static string? ReadNullableString(
        SqlDataReader reader,
        IReadOnlyDictionary<string, int> ordinals,
        string columnName)
    {
        return reader.ReadNullableString(ordinals, columnName);
    }

    private static DateOnly? ReadNullableDate(
        SqlDataReader reader,
        IReadOnlyDictionary<string, int> ordinals,
        string columnName)
    {
        return reader.ReadNullableDate(ordinals, columnName);
    }
}

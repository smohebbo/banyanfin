using System.Data;
using Banyan.Entities.Models;
using Banyan.Entities.Models.lnSchema;
using Banyan.Entities.Models.prodSchema;
using Banyan.Entities.Models.savSchema;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Banyan.Repository.Models;

public interface IApplicationRepository
{
    Task<IReadOnlyList<LoanProducts>> GetLoanProductsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LoanPurposes>> GetLoanPurposesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SavingsProducts>> GetSavingsProductsAsync(CancellationToken cancellationToken = default);
    Task<int> CreateLoanApplicationAsync(
        byte[] token,
        string secretKey,
        int clientId,
        int authenticatedUserId,
        Applications application,
        CancellationToken cancellationToken = default);
    Task<int> CreateSavingsApplicationAsync(
        byte[] token,
        string secretKey,
        int clientId,
        SavingsApplication application,
        CancellationToken cancellationToken = default);
}

public sealed class ApplicationRepository : IApplicationRepository
{
    private readonly BanyanFinContext _context;

    public ApplicationRepository(BanyanFinContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LoanProducts>> GetLoanProductsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.LoanProducts
            .AsNoTracking()
            .Include(item => item.Product)
            .Where(item => item.Product.IsActive)
            .OrderBy(item => item.Product.Name)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LoanPurposes>> GetLoanPurposesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.LoanPurposes
            .AsNoTracking()
            .Where(item => item.IsActive == true)
            .OrderBy(item => item.Name)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SavingsProducts>> GetSavingsProductsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SavingsProducts
            .AsNoTracking()
            .Include(item => item.Product)
            .Where(item => item.Product.IsActive)
            .OrderBy(item => item.Product.Name)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<int> CreateLoanApplicationAsync(
        byte[] token,
        string secretKey,
        int clientId,
        int authenticatedUserId,
        Applications application,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentException.ThrowIfNullOrWhiteSpace(secretKey);
        ArgumentNullException.ThrowIfNull(application);
        if (token.Length is 0 or > 256)
        {
            throw new ArgumentOutOfRangeException(nameof(token), "The session token must contain between 1 and 256 bytes.");
        }
        if (secretKey.Length > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(secretKey), "The configured secret key exceeds the stored procedure limit.");
        }
        if (clientId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clientId), "A valid client ID is required.");
        }

        var status = await _context.ApplicationStatus
            .AsNoTracking()
            .Where(item => item.IsActive == true && item.Name == "Applied")
            .Select(item => (byte?)item.ID)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("The initial loan application status is unavailable.");

        var table = new DataTable();
        table.Columns.Add("ID", typeof(int));
        table.Columns.Add("ClientID", typeof(int));
        table.Columns.Add("LoanProductID", typeof(short));
        table.Columns.Add("ApplicationDate", typeof(DateTime));
        table.Columns.Add("PurposeID", typeof(byte));
        table.Columns.Add("PurposeIfOther", typeof(string));
        table.Columns.Add("TotalMonthlyIncomeShown", typeof(decimal));
        table.Columns.Add("TotalMonthlyExpenditureShown", typeof(decimal));
        table.Columns.Add("OtherInstitutionLoanAmount", typeof(decimal));
        table.Columns.Add("OtherInstitutionInstallmentAmount", typeof(decimal));
        table.Columns.Add("TotalGuarantorAmount", typeof(decimal));
        table.Columns.Add("TotalFDRAmount", typeof(decimal));
        table.Columns.Add("MortgageAmount", typeof(decimal));
        table.Columns.Add("StatusID", typeof(byte));
        table.Columns.Add("StatusChangedBy", typeof(short));
        table.Columns.Add("StatusNote", typeof(string));
        table.Columns.Add("StatusDate", typeof(DateTime));
        table.Columns.Add("RequestedAmount", typeof(decimal));
        table.Columns.Add("NoOfInstallment", typeof(byte));
        table.Columns.Add("InstallmentAmount", typeof(decimal));
        table.Columns.Add("FirstInstallmentYM", typeof(DateTime));
        table.Columns.Add("SanctionedAmount", typeof(decimal));

        table.Rows.Add(
            0,
            clientId,
            application.LoanProductID,
            application.ApplicationDate.ToDateTime(TimeOnly.MinValue),
            application.PurposeID,
            application.PurposeIfOther ?? (object)DBNull.Value,
            application.TotalMonthlyIncomeShown,
            application.TotalMonthlyExpenditureShown,
            application.OtherInstitutionLoanAmount ?? (object)DBNull.Value,
            application.OtherInstitutionInstallmentAmount ?? (object)DBNull.Value,
            application.TotalGuarantorAmount ?? (object)DBNull.Value,
            application.TotalFDRAmount ?? (object)DBNull.Value,
            application.MortgageAmount ?? (object)DBNull.Value,
            status,
            checked((short)authenticatedUserId),
            DBNull.Value,
            DateTime.Today,
            application.RequestedAmount,
            application.NoOfInstallment,
            application.InstallmentAmount,
            application.FirstInstallmentYM.ToDateTime(TimeOnly.MinValue),
            DBNull.Value);

        var connection = _context.Database.GetDbConnection();
        var openedHere = connection.State == ConnectionState.Closed;
        if (openedHere)
        {
            await _context.Database.OpenConnectionAsync(cancellationToken);
        }

        try
        {
            await using var command = new SqlCommand("[ln].[Application_Create]", (SqlConnection)connection)
            {
                CommandType = CommandType.StoredProcedure,
                Transaction = _context.Database.CurrentTransaction?.GetDbTransaction() as SqlTransaction
            };
            command.Parameters.Add("@Token", SqlDbType.VarBinary, 256).Value = token;
            command.Parameters.Add("@SecretKey", SqlDbType.VarChar, 100).Value = secretKey;
            command.Parameters.Add("@Application", SqlDbType.Structured)
                .TypeName = "[ln].[Applications]";
            command.Parameters["@Application"].Value = table;
            var output = command.Parameters.Add("@ID", SqlDbType.Int);
            output.Direction = ParameterDirection.Output;
            await command.ExecuteNonQueryAsync(cancellationToken);
            return output.Value is int id ? id : 0;
        }
        finally
        {
            if (openedHere)
            {
                await _context.Database.CloseConnectionAsync();
            }
        }
    }

    public async Task<int> CreateSavingsApplicationAsync(
        byte[] token,
        string secretKey,
        int clientId,
        SavingsApplication application,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentException.ThrowIfNullOrWhiteSpace(secretKey);
        ArgumentNullException.ThrowIfNull(application);
        if (token.Length is 0 or > 256)
        {
            throw new ArgumentOutOfRangeException(nameof(token), "The session token must contain between 1 and 256 bytes.");
        }
        if (secretKey.Length > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(secretKey), "The configured secret key exceeds the stored procedure limit.");
        }
        if (clientId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clientId), "A valid client ID is required.");
        }

        var table = new DataTable();
        table.Columns.Add("ID", typeof(int));
        table.Columns.Add("ClientID", typeof(int));
        table.Columns.Add("SavingsProductID", typeof(short));
        table.Columns.Add("ApplicationDate", typeof(DateTime));
        table.Columns.Add("Amount", typeof(decimal));
        table.Rows.Add(
            0,
            clientId,
            application.SavingsProductID,
            application.ApplicationDate.ToDateTime(TimeOnly.MinValue),
            application.Amount ?? 0m);

        var connection = _context.Database.GetDbConnection();
        var openedHere = connection.State == ConnectionState.Closed;
        if (openedHere)
        {
            await _context.Database.OpenConnectionAsync(cancellationToken);
        }

        try
        {
            await using var command = new SqlCommand("[sav].[SavingsApplication_Create]", (SqlConnection)connection)
            {
                CommandType = CommandType.StoredProcedure,
                Transaction = _context.Database.CurrentTransaction?.GetDbTransaction() as SqlTransaction
            };
            command.Parameters.Add("@Token", SqlDbType.VarBinary, 256).Value = token;
            command.Parameters.Add("@SecretKey", SqlDbType.VarChar, 100).Value = secretKey;
            command.Parameters.Add("@SavingsApplication", SqlDbType.Structured)
                .TypeName = "[sav].[SavingsApplication]";
            command.Parameters["@SavingsApplication"].Value = table;
            var output = command.Parameters.Add("@ID", SqlDbType.Int);
            output.Direction = ParameterDirection.Output;
            await command.ExecuteNonQueryAsync(cancellationToken);
            return output.Value is int id ? id : 0;
        }
        finally
        {
            if (openedHere)
            {
                await _context.Database.CloseConnectionAsync();
            }
        }
    }
}

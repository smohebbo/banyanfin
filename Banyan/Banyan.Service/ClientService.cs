using System.Globalization;
using Banyan.Entities.Models.adSchema;
using Banyan.Entities.Models.clSchema;
using Banyan.Repository.Models;

namespace Banyan.Service;

public interface IClientService
{
    Task<IReadOnlyList<Client_GetResult>> GetClientsAsync(
        byte[] token,
        string secretKey,
        int sessionId,
        string? searchTerm,
        CancellationToken cancellationToken = default);

    Task<int> AddNewClientAsync(
        byte[] token,
        string secretKey,
        Client client,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateClientAsync(
        byte[] token,
        string secretKey,
        Client client,
        CancellationToken cancellationToken = default);

    Task<Client_GetResult?> GetByIdAsync(
        byte[] token,
        string secretKey,
        int clientId,
        CancellationToken cancellationToken = default);

    Task<bool> VerifyClientAsync(
        byte[] token,
        string secretKey,
        int clientId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SubscriptionType>> GetSubscriptionTypesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ClientStatus>> GetClientStatusesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Profession>> GetProfessionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default);
}

public sealed class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;

    public ClientService(IClientRepository clientRepository)
    {
        _clientRepository = clientRepository;
    }

    public async Task<int> AddNewClientAsync(
        byte[] token,
        string secretKey,
        Client client,
        CancellationToken cancellationToken = default)
    {
        ValidateClient(client, requireId: false);
        return await _clientRepository.AddAsync(token, secretKey, client, cancellationToken);
    }

    public async Task<bool> UpdateClientAsync(
        byte[] token,
        string secretKey,
        Client client,
        CancellationToken cancellationToken = default)
    {
        ValidateClient(client, requireId: true);
        return await _clientRepository.UpdateAsync(token, secretKey, client, cancellationToken);
    }

    public Task<Client_GetResult?> GetByIdAsync(
        byte[] token,
        string secretKey,
        int clientId,
        CancellationToken cancellationToken = default)
    {
        if (clientId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clientId), "A valid client ID is required.");
        }

        return _clientRepository.GetByIdAsync(token, secretKey, clientId, cancellationToken);
    }

    public Task<bool> VerifyClientAsync(
        byte[] token,
        string secretKey,
        int clientId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentException.ThrowIfNullOrWhiteSpace(secretKey);
        if (token.Length is 0 or > 256)
        {
            throw new ArgumentOutOfRangeException(nameof(token), "The session token must contain between 1 and 256 bytes.");
        }
        if (secretKey.Length > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(secretKey), "The secret key exceeds the stored procedure limit.");
        }
        if (clientId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clientId), "A valid client ID is required.");
        }

        return _clientRepository.VerifyAsync(token, secretKey, clientId, cancellationToken);
    }

    public Task<IReadOnlyList<SubscriptionType>> GetSubscriptionTypesAsync(CancellationToken cancellationToken = default)
        => _clientRepository.GetSubscriptionTypesAsync(cancellationToken);

    public Task<IReadOnlyList<ClientStatus>> GetClientStatusesAsync(CancellationToken cancellationToken = default)
        => _clientRepository.GetClientStatusesAsync(cancellationToken);

    public Task<IReadOnlyList<Profession>> GetProfessionsAsync(CancellationToken cancellationToken = default)
        => _clientRepository.GetProfessionsAsync(cancellationToken);

    public Task<IReadOnlyList<District>> GetDistrictsAsync(CancellationToken cancellationToken = default)
        => _clientRepository.GetDistrictsAsync(cancellationToken);

    public async Task<IReadOnlyList<Client_GetResult>> GetClientsAsync(
        byte[] token,
        string secretKey,
        int sessionId,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var clients = await _clientRepository.GetAllAsync(
            token,
            secretKey,
            sessionId,
            cancellationToken);

        var filter = searchTerm?.Trim();
        if (string.IsNullOrEmpty(filter))
        {
            return clients
                .OrderBy(client => client.ClientName)
                .ThenBy(client => client.ClientLastName)
                .ThenBy(client => client.ID)
                .ToArray();
        }

        return clients
            .Where(client => Matches(client, filter))
            .OrderBy(client => client.ClientName)
            .ThenBy(client => client.ClientLastName)
            .ThenBy(client => client.ID)
            .ToArray();
    }

    private static void ValidateClient(Client client, bool requireId)
    {
        ArgumentNullException.ThrowIfNull(client);
        if (requireId && client.ID <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(client.ID), "A valid client ID is required.");
        }

        if (client.IsInstitute is null)
        {
            throw new ArgumentException("The client type is required.", nameof(client));
        }

        if (string.IsNullOrWhiteSpace(client.ClientName))
        {
            throw new ArgumentException("The client name is required.", nameof(client));
        }
    }

    private static bool Matches(Client_GetResult client, string filter)
    {
        return Contains(client.ClientName, filter)
            || Contains(client.ClientNameBangla, filter)
            || Contains(client.ClientLastName, filter)
            || Contains(client.MobileNo, filter)
            || Contains(client.EmailID, filter)
            || Contains(client.ID.ToString(CultureInfo.InvariantCulture), filter)
            || Contains(client.MemberNo?.ToString(CultureInfo.InvariantCulture), filter);
    }

    private static bool Contains(string? value, string filter)
    {
        return value?.Contains(filter, StringComparison.OrdinalIgnoreCase) == true;
    }
}

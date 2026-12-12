using System.Data;
using Banyan.Entities.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Banyan.Repository.Models;

public sealed record AuthenticationResult(byte[] Token, int UserId, byte RoleId);

public interface IAuthenticationRepository
{
    Task<AuthenticationResult?> Authenticate(
        string userName,
        string password,
        string secretKey,
        CancellationToken cancellationToken = default);
}

public sealed class AuthenticationRepository : IAuthenticationRepository
{
    private readonly BanyanFinContext _context;

    public AuthenticationRepository(BanyanFinContext context)
    {
        _context = context;
    }

    public async Task<AuthenticationResult?> Authenticate(
        string userName,
        string password,
        string secretKey,
        CancellationToken cancellationToken = default)
    {
        var token = new OutputParameter<byte[]>();
        var returnValue = new OutputParameter<int>();

        try
        {
            await _context.Procedures.AuthenticateUserAsync(
                employeeID: null,
                userName: userName,
                password: password,
                secretKey: secretKey,
                token: token,
                returnValue: returnValue,
                cancellationToken: cancellationToken);
        }
        catch (SqlException exception) when (exception.Number == 50001)
        {
            return null;
        }

        var tokenValue = token.Value;
        if (returnValue.Value != 0 || tokenValue is not { Length: > 0 })
        {
            return null;
        }

        var connection = _context.Database.GetDbConnection();
        var openedHere = connection.State == ConnectionState.Closed;
        if (openedHere)
        {
            await _context.Database.OpenConnectionAsync(cancellationToken);
        }

        try
        {
            await using var command = new SqlCommand(
                "SELECT CAST(DECRYPTBYPASSPHRASE(@SecretKey, @Token) AS varchar(50))",
                (SqlConnection)connection)
            {
                CommandType = CommandType.Text,
                Transaction = _context.Database.CurrentTransaction?.GetDbTransaction() as SqlTransaction
            };

            command.Parameters.Add("@SecretKey", SqlDbType.VarChar, 100).Value = secretKey;
            command.Parameters.Add("@Token", SqlDbType.VarBinary, 256).Value = tokenValue;

            var combined = await command.ExecuteScalarAsync(cancellationToken) as string;
            var parts = combined?.Split('|', 2, StringSplitOptions.TrimEntries);

            if (parts is not { Length: 2 }
                || !int.TryParse(parts[0], out var userId)
                || !byte.TryParse(parts[1], out var roleId))
            {
                return null;
            }

            return new AuthenticationResult(tokenValue, userId, roleId);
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

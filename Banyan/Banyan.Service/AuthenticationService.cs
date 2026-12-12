using Banyan.Entities.Models;
using Banyan.Entities.viewModel;
using Banyan.Repository.Models;

namespace Banyan.Service;

public interface IAuthenticationService
{
    Task<UserSession?> Authenticate(
        loginViewModel loginViewModel,
        CancellationToken cancellationToken = default);
}

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly IAuthenticationRepository _authenticationRepository;

    public AuthenticationService(IAuthenticationRepository authenticationRepository)
    {
        _authenticationRepository = authenticationRepository;
    }

    public async Task<UserSession?> Authenticate(
        loginViewModel loginViewModel,
        CancellationToken cancellationToken = default)
    {
        var authentication = await _authenticationRepository.Authenticate(
            loginViewModel.UserId,
            loginViewModel.Password,
            loginViewModel.SecretKey,
            cancellationToken);

        if (authentication is null)
        {
            return null;
        }

        return new UserSession
        {
            ID = authentication.UserId,
            UserId = loginViewModel.UserId,
            Token = Convert.ToBase64String(authentication.Token),
            SecretKey = loginViewModel.SecretKey,
            RoleId = authentication.RoleId,
            RolePrivileges = null
        };
    }
}

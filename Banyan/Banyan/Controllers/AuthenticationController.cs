using Banyan.Entities.viewModel;
using Banyan.Service;
using Banyan.Utiltiy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace Banyan.Controllers;

public class AuthenticationController : Controller
{
    private const string UserSessionKey = "_userSession";
    private readonly IAuthenticationService _authenticationService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthenticationController> _logger;

    public AuthenticationController(
        IAuthenticationService authenticationService,
        IConfiguration configuration,
        ILogger<AuthenticationController> logger)
    {
        _authenticationService = authenticationService;
        _configuration = configuration;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View("~/Views/Home/Index.cshtml", new loginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();

        if (TempData.Count > 0)
        {
            TempData.Clear();
        }

        TempData["AlertType"] = "success";
        TempData["AlertMessage"] = Constant.AUTHENTICATION_LOGOUT_SUCCESS;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Authenticate(
        loginViewModel loginInfo,
        CancellationToken cancellationToken)
    {
        HttpContext.Session.Remove(UserSessionKey);
        if (TempData.Count > 0)
        {
            TempData.Clear();
        }
        if (!ModelState.IsValid)
        {
            return View("~/Views/Home/Index.cshtml", loginInfo);
        }

        var secretKey = _configuration["SecretKey"];
        if (string.IsNullOrWhiteSpace(secretKey))
        {
            _logger.LogError("Authentication cannot run because SecretKey configuration is missing.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = Constant.AUTHENTICATION_AUTHENTICATE_UNAVAILABLE_ERROR;
            return View("~/Views/Home/Index.cshtml", loginInfo);
        }

        loginInfo.SecretKey = secretKey;

        try
        {
            var userSession = await _authenticationService.Authenticate(loginInfo, cancellationToken);
            if (userSession is null)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = Constant.AUTHENTICATION_AUTHENTICATE_INVALID_CREDENTIALS_ERROR;
                return View("~/Views/Home/Index.cshtml", loginInfo);
            }

            HttpContext.Session.SetString(UserSessionKey, JsonSerializer.Serialize(userSession));
            TempData["AlertType"] = "success";
            TempData["AlertMessage"] = Constant.AUTHENTICATION_AUTHENTICATE_SUCCESS;
            return RedirectToAction("Index", "Dashboard");
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while authenticating a user.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = Constant.AUTHENTICATION_AUTHENTICATE_DBERROR;
            return View("~/Views/Home/Index.cshtml", loginInfo);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unexpected error occurred while authenticating a user.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = Constant.AUTHENTICATION_AUTHENTICATE_UNAVAILABLE_ERROR;
            return View("~/Views/Home/Index.cshtml", loginInfo);
        }
    }
}

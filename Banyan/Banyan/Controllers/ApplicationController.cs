using System.Text.Json;
using Banyan.Entities.Models.lnSchema;
using Banyan.Entities.Models.savSchema;
using Banyan.Entities.viewModel;
using Banyan.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Banyan.Controllers;

public class ApplicationController : Controller
{
    private const string UserSessionKey = "_userSession";
    private const string SelectedClientKey = "_selectedClientId";
    private readonly IApplicationService _applicationService;
    private readonly IClientService _clientService;
    private readonly ILogger<ApplicationController> _logger;

    public ApplicationController(
        IApplicationService applicationService,
        IClientService clientService,
        ILogger<ApplicationController> logger)
    {
        _applicationService = applicationService;
        _clientService = clientService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> LoanApplication()
    {
        var cancellationToken = HttpContext.RequestAborted;
        if (!TryGetSession(out var userSession, out var token)
            || !TryGetSelectedClient(out var clientId))
        {
            return RedirectToAction("Index", "Authentication");
        }

        try
        {
            var client = await _clientService.GetByIdAsync(token, userSession.SecretKey, clientId, cancellationToken);
            if (client is null)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The selected client could not be found.";
                return RedirectToAction("Index", "Client");
            }

            var model = new Applications
            {
                ClientID = clientId,
                ApplicationDate = DateOnly.FromDateTime(DateTime.Today),
                StatusDate = DateOnly.FromDateTime(DateTime.Today),
                FirstInstallmentYM = DateOnly.FromDateTime(DateTime.Today)
            };
            ViewData["ClientId"] = clientId;
            ViewData["ClientName"] = client.ClientName;
            ViewData["LoanProducts"] = await _applicationService.GetLoanProductsAsync(cancellationToken);
            ViewData["LoanPurposes"] = await _applicationService.GetLoanPurposesAsync(cancellationToken);
            ViewData["UserId"] = userSession.UserId;
            return View(model);
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while loading the loan application form.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The loan application form is temporarily unavailable.";
            return RedirectToAction("Index", "Client");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoanApplication(Applications application, CancellationToken cancellationToken)
    {
        if (!TryGetSession(out var userSession, out var token)
            || !TryGetSelectedClient(out var clientId))
        {
            return RedirectToAction("Index", "Authentication");
        }

        application.ClientID = clientId;
        application.StatusChangedBy = 0;
        application.StatusNote = null;
        application.SanctionedAmount = null;
        application.UserID = 0;
        application.SetDate = DateTime.UtcNow;

        if (!ModelState.IsValid)
        {
            return await InvalidLoanViewAsync(application, clientId, userSession, token, cancellationToken);
        }

        try
        {
            var client = await _clientService.GetByIdAsync(token, userSession.SecretKey, clientId, cancellationToken);
            if (client is null)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The selected client could not be found.";
                return RedirectToAction("Index", "Client");
            }

            var id = await _applicationService.CreateLoanApplicationAsync(
                token,
                userSession.SecretKey,
                clientId,
                userSession.ID,
                application,
                cancellationToken);
            if (id <= 0)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The loan application could not be created.";
                return RedirectToAction("Index", "Client");
            }

            HttpContext.Session.Remove(SelectedClientKey);
            TempData["AlertType"] = "success";
            TempData["AlertMessage"] = $"Loan application #{id} created successfully.";
            return RedirectToAction("Index", "Client");
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return await InvalidLoanViewAsync(application, clientId, userSession, token, cancellationToken);
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while creating a loan application.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The loan application could not be created. Please try again later.";
            return await InvalidLoanViewAsync(application, clientId, userSession, token, cancellationToken);
        }
    }

    [HttpGet]
    public async Task<IActionResult> SavingsApplication()
    {
        var cancellationToken = HttpContext.RequestAborted;
        if (!TryGetSession(out var userSession, out var token)
            || !TryGetSelectedClient(out var clientId))
        {
            return RedirectToAction("Index", "Authentication");
        }

        try
        {
            var client = await _clientService.GetByIdAsync(token, userSession.SecretKey, clientId, cancellationToken);
            if (client is null)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The selected client could not be found.";
                return RedirectToAction("Index", "Client");
            }

            var model = new SavingsApplication
            {
                ClientID = clientId,
                ApplicationDate = DateOnly.FromDateTime(DateTime.Today)
            };
            ViewData["ClientId"] = clientId;
            ViewData["ClientName"] = client.ClientName;
            ViewData["SavingsProducts"] = await _applicationService.GetSavingsProductsAsync(cancellationToken);
            ViewData["UserId"] = userSession.UserId;
            return View(model);
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while loading the savings application form.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The savings application form is temporarily unavailable.";
            return RedirectToAction("Index", "Client");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavingsApplication(SavingsApplication application, CancellationToken cancellationToken)
    {
        if (!TryGetSession(out var userSession, out var token)
            || !TryGetSelectedClient(out var clientId))
        {
            return RedirectToAction("Index", "Authentication");
        }

        application.ClientID = clientId;
        application.IsAccountCreated = false;
        application.UserID = 0;
        application.SetDate = DateTime.UtcNow;

        if (!ModelState.IsValid)
        {
            return await InvalidSavingsViewAsync(application, clientId, userSession, token, cancellationToken);
        }

        try
        {
            var client = await _clientService.GetByIdAsync(token, userSession.SecretKey, clientId, cancellationToken);
            if (client is null)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The selected client could not be found.";
                return RedirectToAction("Index", "Client");
            }

            var id = await _applicationService.CreateSavingsApplicationAsync(
                token,
                userSession.SecretKey,
                clientId,
                application,
                cancellationToken);
            if (id <= 0)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The savings application could not be created.";
                return RedirectToAction("Index", "Client");
            }

            HttpContext.Session.Remove(SelectedClientKey);
            TempData["AlertType"] = "success";
            TempData["AlertMessage"] = $"Savings application #{id} created successfully.";
            return RedirectToAction("Index", "Client");
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return await InvalidSavingsViewAsync(application, clientId, userSession, token, cancellationToken);
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while creating a savings application.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The savings application could not be created. Please try again later.";
            return await InvalidSavingsViewAsync(application, clientId, userSession, token, cancellationToken);
        }
    }

    private async Task<IActionResult> InvalidLoanViewAsync(
        Applications application,
        int clientId,
        UserSession userSession,
        byte[] token,
        CancellationToken cancellationToken)
    {
        var client = await _clientService.GetByIdAsync(token, userSession.SecretKey, clientId, cancellationToken);
        ViewData["ClientId"] = clientId;
        ViewData["ClientName"] = client?.ClientName;
        ViewData["LoanProducts"] = await _applicationService.GetLoanProductsAsync(cancellationToken);
        ViewData["LoanPurposes"] = await _applicationService.GetLoanPurposesAsync(cancellationToken);
        ViewData["UserId"] = userSession.UserId;
        return View("LoanApplication", application);
    }

    private async Task<IActionResult> InvalidSavingsViewAsync(
        SavingsApplication application,
        int clientId,
        UserSession userSession,
        byte[] token,
        CancellationToken cancellationToken)
    {
        var client = await _clientService.GetByIdAsync(token, userSession.SecretKey, clientId, cancellationToken);
        ViewData["ClientId"] = clientId;
        ViewData["ClientName"] = client?.ClientName;
        ViewData["SavingsProducts"] = await _applicationService.GetSavingsProductsAsync(cancellationToken);
        ViewData["UserId"] = userSession.UserId;
        return View("SavingsApplication", application);
    }

    private bool TryGetSelectedClient(out int clientId)
    {
        clientId = 0;
        if (Request.Query.TryGetValue("clientId", out var values)
            && int.TryParse(values.FirstOrDefault(), out var queryClientId)
            && queryClientId > 0)
        {
            HttpContext.Session.SetInt32(SelectedClientKey, queryClientId);
        }
        var selected = HttpContext.Session.GetInt32(SelectedClientKey);
        if (selected is > 0)
        {
            clientId = selected.Value;
            return true;
        }
        return false;
    }

    private bool TryGetSession(out UserSession userSession, out byte[] token)
    {
        userSession = null!;
        token = Array.Empty<byte>();
        var serializedSession = HttpContext.Session.GetString(UserSessionKey);
        if (string.IsNullOrWhiteSpace(serializedSession))
        {
            return false;
        }

        try
        {
            userSession = JsonSerializer.Deserialize<UserSession>(serializedSession)!;
        }
        catch (JsonException)
        {
            HttpContext.Session.Remove(UserSessionKey);
            return false;
        }

        if (userSession is null
            || string.IsNullOrWhiteSpace(userSession.Token)
            || string.IsNullOrWhiteSpace(userSession.SecretKey)
            || userSession.SecretKey.Length > 100
            || userSession.ID <= 0)
        {
            HttpContext.Session.Remove(UserSessionKey);
            return false;
        }

        try
        {
            token = Convert.FromBase64String(userSession.Token);
        }
        catch (FormatException)
        {
            HttpContext.Session.Remove(UserSessionKey);
            return false;
        }
        return token.Length is > 0 and <= 256;
    }
}

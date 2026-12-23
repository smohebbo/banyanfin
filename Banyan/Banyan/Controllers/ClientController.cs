using System.Text.Json;
using Banyan.Entities.Models.clSchema;
using Banyan.Entities.viewModel;
using Banyan.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Banyan.Controllers
{
    public class ClientController : Controller
    {
        private const string UserSessionKey = "_userSession";
        private readonly IClientService _clientService;
        private readonly ILogger<ClientController> _logger;

        public ClientController(
            IClientService clientService,
            ILogger<ClientController> logger)
        {
            _clientService = clientService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, CancellationToken cancellationToken)
        {
            var serializedSession = HttpContext.Session.GetString(UserSessionKey);
            if (string.IsNullOrWhiteSpace(serializedSession))
            {
                return RedirectToAction("Index", "Authentication");
            }

            UserSession? userSession;
            try
            {
                userSession = JsonSerializer.Deserialize<UserSession>(serializedSession);
            }
            catch (JsonException)
            {
                HttpContext.Session.Remove(UserSessionKey);
                return RedirectToAction("Index", "Authentication");
            }

            if (userSession is null
                || string.IsNullOrWhiteSpace(userSession.Token)
                || string.IsNullOrWhiteSpace(userSession.SecretKey)
                || userSession.SecretKey.Length > 100
                || userSession.ID <= 0)
            {
                HttpContext.Session.Remove(UserSessionKey);
                return RedirectToAction("Index", "Authentication");
            }

            byte[] token;
            try
            {
                token = Convert.FromBase64String(userSession.Token);
            }
            catch (FormatException)
            {
                HttpContext.Session.Remove(UserSessionKey);
                return RedirectToAction("Index", "Authentication");
            }

            if (token.Length is 0 or > 256)
            {
                HttpContext.Session.Remove(UserSessionKey);
                return RedirectToAction("Index", "Authentication");
            }

            var model = new ClientIndexViewModel
            {
                SearchTerm = searchTerm?.Trim()
            };
            ViewData["UserId"] = userSession.UserId;

            try
            {
                model = new ClientIndexViewModel
                {
                    SearchTerm = searchTerm?.Trim(),
                    Clients = await _clientService.GetClientsAsync(
                        token,
                        userSession.SecretKey,
                        userSession.ID,
                        searchTerm,
                        cancellationToken)
                };
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception, "A database error occurred while retrieving the client directory.");
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The client list is temporarily unavailable. Please try again later.";
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> AddNewClient(bool isInstitute = false, string? returnUrl = null, CancellationToken cancellationToken = default)
        {
            if (!TryGetSession(out var userSession, out var token))
            {
                return RedirectToAction("Index", "Authentication");
            }

            var model = new ClientFormViewModel
            {
                ReturnUrl = NormalizeClientReturnUrl(returnUrl),
                Client = new Client
                {
                    IsInstitute = isInstitute,
                    IsVerified = false,
                    IndividualDetails = isInstitute ? null : new IndividualDetails(),
                    InstitutionDetails = isInstitute ? new InstitutionDetails() : null
                }
            };

            try
            {
                await LoadLookupsAsync(model, cancellationToken);
                ViewData["UserId"] = userSession.UserId;
                return View(model);
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception, "A database error occurred while loading client form lookups.");
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "Client form data is temporarily unavailable. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNewClient(Client client, string? returnUrl, CancellationToken cancellationToken)
        {
            if (!TryGetSession(out var userSession, out var token))
            {
                return RedirectToAction("Index", "Authentication");
            }

            if (!ModelState.IsValid)
            {
                var invalidModel = new ClientFormViewModel { Client = client, ReturnUrl = NormalizeClientReturnUrl(returnUrl) };
                await LoadLookupsAsync(invalidModel, cancellationToken);
                return View(invalidModel);
            }

            if (client.IsInstitute is null)
            {
                ModelState.AddModelError(nameof(Client.IsInstitute), "Select Individual or Institution client type.");
                var invalidModel = new ClientFormViewModel { Client = client, ReturnUrl = NormalizeClientReturnUrl(returnUrl) };
                await LoadLookupsAsync(invalidModel, cancellationToken);
                return View(invalidModel);
            }

            client.IsVerified = false;
            client.VerifiedBy = null;
            client.VerifiedDate = null;
            client.UserID = null;
            client.SetDate = null;
            client.LastHistoryDate = null;

            try
            {
                var clientId = await _clientService.AddNewClientAsync(token, userSession.SecretKey, client, cancellationToken);
                if (clientId <= 0)
                {
                    TempData["AlertType"] = "danger";
                    TempData["AlertMessage"] = "The client could not be created.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["AlertType"] = "success";
                TempData["AlertMessage"] = "Client created successfully.";
                return RedirectToSafeUrl(NormalizeClientReturnUrl(returnUrl));
            }
            catch (ArgumentException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                var invalidModel = new ClientFormViewModel { Client = client, ReturnUrl = NormalizeClientReturnUrl(returnUrl) };
                await LoadLookupsAsync(invalidModel, cancellationToken);
                return View(invalidModel);
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception, "A database error occurred while creating a client.");
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The client could not be created. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifiedClient(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "A valid client ID is required.";
                return RedirectToAction(nameof(Index));
            }

            if (!TryGetSession(out var userSession, out var token))
            {
                return RedirectToAction("Index", "Authentication");
            }

            try
            {
                var client = await _clientService.GetByIdAsync(token, userSession.SecretKey, id, cancellationToken);
                if (client is null)
                {
                    TempData["AlertType"] = "danger";
                    TempData["AlertMessage"] = "The requested client could not be found.";
                    return RedirectToAction(nameof(Index));
                }

                if (client.IsVerified)
                {
                    TempData["AlertType"] = "warning";
                    TempData["AlertMessage"] = "The client is already verified.";
                    return RedirectToAction(nameof(Index));
                }

                var verified = await _clientService.VerifyClientAsync(token, userSession.SecretKey, id, cancellationToken);
                if (!verified)
                {
                    TempData["AlertType"] = "danger";
                    TempData["AlertMessage"] = "The client could not be verified.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["AlertType"] = "success";
                TempData["AlertMessage"] = "Client verified successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException exception)
            {
                _logger.LogWarning(exception, "Invalid client verification request for client {ClientId}.", id);
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The client could not be verified.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception, "A database error occurred while verifying client {ClientId}.", id);
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The client could not be verified. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditClient(int id, string? returnUrl = null, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "A valid client ID is required.";
                return RedirectToAction(nameof(Index));
            }

            if (!TryGetSession(out var userSession, out var token))
            {
                return RedirectToAction("Index", "Authentication");
            }

            try
            {
                var result = await _clientService.GetByIdAsync(token, userSession.SecretKey, id, cancellationToken);
                if (result is null)
                {
                    TempData["AlertType"] = "danger";
                    TempData["AlertMessage"] = "The requested client could not be found.";
                    return RedirectToAction(nameof(Index));
                }

                var client = MapResultToClient(result);
                var model = new ClientFormViewModel { Client = client, ReturnUrl = NormalizeClientReturnUrl(returnUrl) };
                await LoadLookupsAsync(model, cancellationToken);
                ViewData["UserId"] = userSession.UserId;
                return View("AddNewClient", model);
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception, "A database error occurred while retrieving client {ClientId}.", id);
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The client could not be loaded. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditClient(Client client, string? returnUrl, CancellationToken cancellationToken)
        {
            if (client.ID <= 0)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "A valid client ID is required.";
                return RedirectToAction(nameof(Index));
            }

            if (!TryGetSession(out var userSession, out var token))
            {
                return RedirectToAction("Index", "Authentication");
            }

            if (!ModelState.IsValid || client.IsInstitute is null)
            {
                if (client.IsInstitute is null)
                {
                    ModelState.AddModelError(nameof(Client.IsInstitute), "Select Individual or Institution client type.");
                }
                var invalidModel = new ClientFormViewModel { Client = client, ReturnUrl = NormalizeClientReturnUrl(returnUrl) };
                await LoadLookupsAsync(invalidModel, cancellationToken);
                return View("AddNewClient", invalidModel);
            }

            try
            {
                var existing = await _clientService.GetByIdAsync(token, userSession.SecretKey, client.ID, cancellationToken);
                if (existing is null)
                {
                    TempData["AlertType"] = "danger";
                    TempData["AlertMessage"] = "The requested client could not be found.";
                    return RedirectToAction(nameof(Index));
                }

                client.IsVerified = existing.IsVerified;
                var updated = await _clientService.UpdateClientAsync(token, userSession.SecretKey, client, cancellationToken);
                if (!updated)
                {
                    TempData["AlertType"] = "danger";
                    TempData["AlertMessage"] = "The client could not be updated.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["AlertType"] = "success";
                TempData["AlertMessage"] = "Client updated successfully.";
                return RedirectToSafeUrl(NormalizeClientReturnUrl(returnUrl));
            }
            catch (ArgumentException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
                var invalidModel = new ClientFormViewModel { Client = client, ReturnUrl = NormalizeClientReturnUrl(returnUrl) };
                await LoadLookupsAsync(invalidModel, cancellationToken);
                return View("AddNewClient", invalidModel);
            }
            catch (SqlException exception)
            {
                _logger.LogError(exception, "A database error occurred while updating client {ClientId}.", client.ID);
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The client could not be updated. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        private string NormalizeClientReturnUrl(string? returnUrl)
        {
            return Url.IsLocalUrl(returnUrl) ? returnUrl! : Url.Action(nameof(Index), "Client") ?? "/Client/Index";
        }

        private IActionResult RedirectToSafeUrl(string? returnUrl)
        {
            var safeUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action(nameof(Index), "Client") ?? "/Client/Index";
            return Redirect(safeUrl!);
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

        private async Task LoadLookupsAsync(ClientFormViewModel model, CancellationToken cancellationToken)
        {
            model.SubscriptionTypes = await _clientService.GetSubscriptionTypesAsync(cancellationToken);
            model.ClientStatuses = await _clientService.GetClientStatusesAsync(cancellationToken);
            model.Professions = await _clientService.GetProfessionsAsync(cancellationToken);
            model.Districts = await _clientService.GetDistrictsAsync(cancellationToken);

            model.Client.SubscriptionType = null;
            model.Client.ClientStatus = null;
        }

        private static Client MapResultToClient(Client_GetResult result)
        {
            var client = new Client
            {
                ID = result.ID,
                ClientName = result.ClientName,
                ClientNameBangla = result.ClientNameBangla,
                ClientLastName = result.ClientLastName,
                MobileNo = result.MobileNo,
                EmailID = result.EmailID,
                IsInstitute = result.IsInstitute,
                SubscriptionTypeID = result.SubscriptionTypeID,
                SubscriptionTypeEffectiveDate = result.SubscriptionTypeEffectiveDate,
                MemberNo = result.MemberNo,
                IntroducerMemNo = result.IntroducerMemNo,
                ClientStatusID = result.ClientStatusID,
                ClientStatusEffectiveDate = result.ClientStatusEffectiveDate,
                IDIssueDate = result.IDIssueDate,
                IsVerified = result.IsVerified
            };

            if (result.IsInstitute == true)
            {
                client.InstitutionDetails = new InstitutionDetails
                {
                    ClientID = result.ID,
                    SignatoryName1 = result.SignatoryName1,
                    SignatoryName2 = result.SignatoryName2,
                    AddressID = result.AddressID,
                    TradelicenseNo = result.TradelicenseNo,
                    RegNo = result.RegNo
                };
            }
            else
            {
                client.IndividualDetails = new IndividualDetails
                {
                    ClientID = result.ID,
                    FatherName = result.FatherName,
                    FatherNameBang = result.FatherNameBang,
                    FatherClientNo = result.FatherClientNo,
                    MotherName = result.MotherName,
                    MotherNameBang = result.MotherNameBang,
                    MotherClientNo = result.MotherClientNo,
                    SpouseName = result.SpouseName,
                    SpouseNameBang = result.SpouseNameBang,
                    SpouseClientNo = result.SpouseClientNo,
                    ProfessionID = result.ProfessionID,
                    Gender = result.Gender,
                    Religion = result.Religion,
                    MaritalStatus = result.MaritalStatus,
                    BloodGroup = result.BloodGroup,
                    DateOfBirth = result.DateOfBirth,
                    PresentAddressID = result.PresentAddressID,
                    PermanentAddressID = result.PermanentAddressID,
                    EmployerName = result.EmployerName,
                    EmployerAddressID = result.EmployerAddressID,
                    NID = result.NID,
                    PassportNo = result.PassportNo,
                    TIN = result.TIN,
                    BirthPlaceDistrictID = result.BirthPlaceDistrictID,
                    EducationalQualification = result.EducationalQualification,
                    BirthCertificateNo = result.BirthCertificateNo,
                    GuardianClientIDIfAssociate = result.GuardianClientIDIfAssociate
                };
            }

            return client;
        }
    }
}

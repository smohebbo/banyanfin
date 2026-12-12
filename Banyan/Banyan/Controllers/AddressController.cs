using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Banyan.Entities.Models.adSchema;
using Banyan.Entities.Models.clSchema;
using Banyan.Entities.viewModel;
using Banyan.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Banyan.Controllers;

public sealed class AddressController : Controller
{
    private const string UserSessionKey = "_userSession";
    private readonly IAddressService _addressService;
    private readonly IClientService _clientService;
    private readonly ILogger<AddressController> _logger;

    public AddressController(IAddressService addressService, IClientService clientService, ILogger<AddressController> logger)
    {
        _addressService = addressService;
        _clientService = clientService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? searchTerm, CancellationToken cancellationToken)
    {
        if (!TryGetSession(out var userSession, out var token))
        {
            return RedirectToAction("Index", "Authentication");
        }

        var model = new AddressIndexViewModel { SearchTerm = searchTerm?.Trim() };
        ViewData["UserId"] = userSession.UserId;

        try
        {
            model = new AddressIndexViewModel
            {
                SearchTerm = searchTerm?.Trim(),
                Addresses = await _addressService.GetAllAddressAsync(searchTerm, cancellationToken)
            };
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while retrieving the address directory.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The address list is temporarily unavailable. Please try again later.";
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> AddNewAddress(int? clientId, string? addressType, string? returnUrl, CancellationToken cancellationToken)
    {
        if (!TryGetSession(out _, out _))
        {
            return RedirectToAction("Index", "Authentication");
        }

        var model = new AddressFormViewModel
        {
            ClientId = clientId,
            ClientAddressType = addressType,
            ReturnUrl = NormalizeAddressReturnUrl(returnUrl, clientId)
        };
        await LoadLookupsAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNewAddress(AddressFormViewModel model, CancellationToken cancellationToken)
    {
        if (!TryGetSession(out var userSession, out var token))
        {
            return RedirectToAction("Index", "Authentication");
        }

        if (!ModelState.IsValid)
        {
            await LoadLookupsAsync(model, cancellationToken);
            return View(model);
        }

        try
        {
            var addressId = await _addressService.AddNewAddressAsync(model.Address, cancellationToken);
            if (addressId <= 0)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The address could not be created.";
                return RedirectToAction(nameof(Index));
            }

            if (model.ClientId.HasValue)
            {
                await LinkAddressToClientAsync(token, userSession, model.ClientId.Value, model.ClientAddressType, addressId, cancellationToken);
            }

            TempData["AlertType"] = "success";
            TempData["AlertMessage"] = "Address created successfully.";
            model.ReturnUrl = NormalizeAddressReturnUrl(model.ReturnUrl, model.ClientId);
            return RedirectToSafeAddressUrl(model.ReturnUrl);
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await LoadLookupsAsync(model, cancellationToken);
            return View(model);
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while creating an address.");
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The address could not be created. Please try again later.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditAddress(int id, string? returnUrl, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "A valid address ID is required.";
            return RedirectToAction(nameof(Index));
        }

        if (!TryGetSession(out _, out _))
        {
            return RedirectToAction("Index", "Authentication");
        }

        try
        {
            var address = await _addressService.GetAddressAsync(id, cancellationToken);
            if (address is null)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The requested address could not be found.";
                return RedirectToAction(nameof(Index));
            }

            var model = new AddressFormViewModel { Address = address, ReturnUrl = NormalizeAddressReturnUrl(returnUrl, null) };
            await LoadLookupsAsync(model, cancellationToken);
            return View("AddNewAddress", model);
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while retrieving address {AddressId}.", id);
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The address could not be loaded. Please try again later.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAddress(AddressFormViewModel model, CancellationToken cancellationToken)
    {
        if (model.Address.ID <= 0)
        {
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "A valid address ID is required.";
            return RedirectToAction(nameof(Index));
        }

        if (!TryGetSession(out _, out _))
        {
            return RedirectToAction("Index", "Authentication");
        }

        if (!ModelState.IsValid)
        {
            model.ReturnUrl = NormalizeAddressReturnUrl(model.ReturnUrl, model.ClientId);
            await LoadLookupsAsync(model, cancellationToken);
            return View("AddNewAddress", model);
        }

        try
        {
            var updated = await _addressService.UpdateAddressAsync(model.Address, cancellationToken);
            if (updated is null)
            {
                TempData["AlertType"] = "danger";
                TempData["AlertMessage"] = "The requested address could not be found.";
                return RedirectToAction(nameof(Index));
            }

            TempData["AlertType"] = "success";
            TempData["AlertMessage"] = "Address updated successfully.";
            return RedirectToSafeAddressUrl(model.ReturnUrl);
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await LoadLookupsAsync(model, cancellationToken);
            return View("AddNewAddress", model);
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while updating address {AddressId}.", model.Address.ID);
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The address could not be updated. Please try again later.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "A valid address ID is required.";
            return RedirectToAction(nameof(Index));
        }

        if (!TryGetSession(out _, out _))
        {
            return RedirectToAction("Index", "Authentication");
        }

        try
        {
            var deleted = await _addressService.DeleteAddressAsync(id, cancellationToken);
            TempData["AlertType"] = deleted ? "success" : "warning";
            TempData["AlertMessage"] = deleted
                ? "Address deleted successfully."
                : "The address could not be deleted.";
        }
        catch (SqlException exception)
        {
            _logger.LogError(exception, "A database error occurred while deleting address {AddressId}.", id);
            TempData["AlertType"] = "danger";
            TempData["AlertMessage"] = "The address could not be deleted because it is in use or unavailable.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Upazilas(int districtId, CancellationToken cancellationToken)
    {
        if (districtId <= 0)
        {
            return BadRequest();
        }

        var items = await _addressService.GetUpazilasAsync(districtId, cancellationToken);
        return Json(items.Select(item => new { id = item.ID, name = item.UpazilaName }));
    }

    [HttpGet]
    public async Task<IActionResult> Unions(int upazilaId, CancellationToken cancellationToken)
    {
        if (upazilaId <= 0)
        {
            return BadRequest();
        }

        var items = await _addressService.GetUnionsAsync(upazilaId, cancellationToken);
        return Json(items.Select(item => new { id = item.ID, name = item.UnionName }));
    }

    [HttpGet]
    public async Task<IActionResult> Villages(int unionId, CancellationToken cancellationToken)
    {
        if (unionId <= 0)
        {
            return BadRequest();
        }

        var items = await _addressService.GetVillagesAsync(unionId, cancellationToken);
        return Json(items.Select(item => new { id = item.ID, name = item.VillageName }));
    }

    private async Task LoadLookupsAsync(AddressFormViewModel model, CancellationToken cancellationToken)
    {
        model.Districts = await _addressService.GetDistrictsAsync(cancellationToken);
        model.Upazilas = Array.Empty<Banyan.Entities.Models.adSchema.Upazila>();
        model.Unions = Array.Empty<Banyan.Entities.Models.adSchema.Union>();
        model.Villages = Array.Empty<Banyan.Entities.Models.adSchema.Village>();
    }

    private string NormalizeAddressReturnUrl(string? returnUrl, int? clientId)
    {
        if (Url.IsLocalUrl(returnUrl))
        {
            return returnUrl!;
        }

        return clientId.HasValue
            ? Url.Action("Index", "Client") ?? "/Client/Index"
            : Url.Action("Index", "Address") ?? "/Address/Index";
    }

    private IActionResult RedirectToSafeAddressUrl(string? returnUrl)
    {
        var safeUrl = Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Action("Index", "Address") ?? "/Address/Index";
        return Redirect(safeUrl!);
    }

    private async Task LinkAddressToClientAsync(
        byte[] token,
        UserSession userSession,
        int clientId,
        string? addressType,
        int addressId,
        CancellationToken cancellationToken)
    {
        var result = await _clientService.GetByIdAsync(token, userSession.SecretKey, clientId, cancellationToken);
        if (result is null)
        {
            return;
        }

        var client = MapClient(result);
        if (client.IsInstitute == true)
        {
            client.InstitutionDetails ??= new Banyan.Entities.Models.clSchema.InstitutionDetails();
            client.InstitutionDetails.AddressID = addressId;
        }
        else if (string.Equals(addressType, "Permanent", StringComparison.OrdinalIgnoreCase))
        {
            client.IndividualDetails ??= new Banyan.Entities.Models.clSchema.IndividualDetails();
            client.IndividualDetails.PermanentAddressID = addressId;
        }
        else
        {
            client.IndividualDetails ??= new Banyan.Entities.Models.clSchema.IndividualDetails();
            client.IndividualDetails.PresentAddressID = addressId;
        }

        await _clientService.UpdateClientAsync(token, userSession.SecretKey, client, cancellationToken);
    }

    private static Banyan.Entities.Models.clSchema.Client MapClient(Client_GetResult result)
    {
        var client = new Banyan.Entities.Models.clSchema.Client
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

        if (userSession is null || string.IsNullOrWhiteSpace(userSession.Token) ||
            string.IsNullOrWhiteSpace(userSession.SecretKey) || userSession.SecretKey.Length > 100)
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

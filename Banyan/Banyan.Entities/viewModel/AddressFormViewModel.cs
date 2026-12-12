using System.ComponentModel.DataAnnotations;
using Banyan.Entities.Models.adSchema;

namespace Banyan.Entities.viewModel;

public sealed class AddressFormViewModel
{
    public AddressBook Address { get; set; } = new();

    public IReadOnlyList<District> Districts { get; set; } = Array.Empty<District>();
    public IReadOnlyList<Upazila> Upazilas { get; set; } = Array.Empty<Upazila>();
    public IReadOnlyList<Union> Unions { get; set; } = Array.Empty<Union>();
    public IReadOnlyList<Village> Villages { get; set; } = Array.Empty<Village>();

    public int? ClientId { get; set; }
    public string? ClientAddressType { get; set; }
    public string? ReturnUrl { get; set; }
}

public sealed class AddressIndexViewModel
{
    public string? SearchTerm { get; init; }
    public IReadOnlyList<AddressBook> Addresses { get; init; } = Array.Empty<AddressBook>();
}

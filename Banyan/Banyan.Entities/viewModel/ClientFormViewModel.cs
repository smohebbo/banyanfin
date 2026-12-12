using Banyan.Entities.Models.adSchema;
using Banyan.Entities.Models.clSchema;

namespace Banyan.Entities.viewModel;

public sealed class ClientFormViewModel
{
    public Client Client { get; set; } = new();
    public IReadOnlyList<SubscriptionType> SubscriptionTypes { get; set; } = Array.Empty<SubscriptionType>();
    public IReadOnlyList<ClientStatus> ClientStatuses { get; set; } = Array.Empty<ClientStatus>();
    public IReadOnlyList<Profession> Professions { get; set; } = Array.Empty<Profession>();
    public IReadOnlyList<District> Districts { get; set; } = Array.Empty<District>();
    public string? ReturnUrl { get; set; }
}

namespace LeaveManagementSystem.Web.Models;

public sealed record PricingPageViewModel(IReadOnlyList<PricingPlanViewModel> Plans);

public sealed record PricingPlanViewModel(
    string Name,
    string Description,
    string Price,
    string PriceUnit,
    IReadOnlyList<string> Features,
    bool CanSelfRegister = false,
    bool IsFeatured = false);

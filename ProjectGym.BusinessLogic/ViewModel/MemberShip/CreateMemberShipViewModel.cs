using System.ComponentModel.DataAnnotations;

namespace ProjectGym.BusinessLogic.ViewModel.MemberShip;

public sealed class CreateMemberShipViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a member.")]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a plan.")]
    public int PlanId { get; set; }
}

public sealed class MembershipLookupViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

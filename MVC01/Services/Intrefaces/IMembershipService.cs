using MVC01.ViewModels.Membership;

namespace MVC01.Services.Intrefaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default);
     }
}
using MVC01.ViewModels.Membership;

namespace MVC01.Services.Intrefaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}

using MVC01.Entities;
using MVC01.ViewModels.Members;

namespace MVC01.Services.Intrefaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(MemberCreateViewModel model, CancellationToken ct = default);
    }
}

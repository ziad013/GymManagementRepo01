using MVC01.ViewModels;

namespace MVC01.Services.Intrefaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}

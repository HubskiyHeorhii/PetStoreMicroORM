using PetStoreMicroORM.Models.ViewModels.Dashboard;
using PetStoreMicroORM.Repositories.Interfaces;
using PetStoreMicroORM.Services.Interfaces;

namespace PetStoreMicroORM.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public Task<DashboardViewModel> GetDashboardAsync()
    {
        return _dashboardRepository.GetDashboardAsync();
    }
}

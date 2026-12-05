using PetStoreMicroORM.Models.ViewModels.Dashboard;

namespace PetStoreMicroORM.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardViewModel> GetDashboardAsync();
}

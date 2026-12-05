using PetStoreMicroORM.Models.ViewModels.Dashboard;

namespace PetStoreMicroORM.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}

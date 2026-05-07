using Application.DTOs.Dashboard;
using Application.Results;

namespace Application.Interfaces.IServices;

public interface IDashboardService
{
    Task<Result<DashboardStatisticsDto>> GetStatisticsAsync();
}

using ProjectGmao.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Specialized repository for MaintenanceRequest operations
    /// </summary>
    public interface IMaintenanceRequestRepository : IRepository<MaintenanceRequest>
    {
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByStatusAsync(string status);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByAssetAsync(int assetId);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByAssigneeAsync(int userId);
        Task<IEnumerable<MaintenanceRequest>> GetOverdueRequestsAsync();
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByPriorityAsync(string priority);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}

using ProjectGmao.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Services
{
    /// <summary>
    /// Maintenance management service interface
    /// </summary>
    public interface IMaintenanceService
    {
        Task<MaintenanceRequest> CreateMaintenanceRequestAsync(MaintenanceRequest request);
        Task<MaintenanceRequest> GetMaintenanceRequestByIdAsync(int id);
        Task<IEnumerable<MaintenanceRequest>> GetAllMaintenanceRequestsAsync();
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByAssetAsync(int assetId);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByStatusAsync(string status);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByAssigneeAsync(int userId);
        Task<MaintenanceRequest> UpdateMaintenanceRequestAsync(MaintenanceRequest request);
        Task<bool> CompleteMaintenanceRequestAsync(int requestId, string completionNotes);
        Task<bool> AssignMaintenanceRequestAsync(int requestId, int userId);
        Task<IEnumerable<MaintenanceRequest>> GetOverdueRequestsAsync();
        Task<MaintenanceSchedule> CreateScheduleAsync(MaintenanceSchedule schedule);
    }
}

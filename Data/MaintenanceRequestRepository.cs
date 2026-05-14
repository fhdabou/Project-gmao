using Microsoft.EntityFrameworkCore;
using ProjectGmao.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Repository implementation for MaintenanceRequest-specific queries
    /// </summary>
    public class MaintenanceRequestRepository : Repository<MaintenanceRequest>, IMaintenanceRequestRepository
    {
        public MaintenanceRequestRepository(GmaoContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByStatusAsync(string status)
        {
            return await _dbSet
                .Where(mr => mr.Status == status)
                .Include(mr => mr.Asset)
                .Include(mr => mr.AssignedToUser)
                .OrderByDescending(mr => mr.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByAssetAsync(int assetId)
        {
            return await _dbSet
                .Where(mr => mr.AssetId == assetId)
                .Include(mr => mr.Asset)
                .Include(mr => mr.AssignedToUser)
                .OrderByDescending(mr => mr.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByAssigneeAsync(int userId)
        {
            return await _dbSet
                .Where(mr => mr.AssignedToUserId == userId)
                .Include(mr => mr.Asset)
                .Include(mr => mr.AssignedToUser)
                .OrderByDescending(mr => mr.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetOverdueRequestsAsync()
        {
            return await _dbSet
                .Where(mr => mr.Status != "Completed" && mr.Status != "Cancelled" &&
                             mr.ScheduledDate.HasValue && mr.ScheduledDate < DateTime.Now)
                .Include(mr => mr.Asset)
                .Include(mr => mr.AssignedToUser)
                .OrderBy(mr => mr.ScheduledDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByPriorityAsync(string priority)
        {
            return await _dbSet
                .Where(mr => mr.Priority == priority)
                .Include(mr => mr.Asset)
                .Include(mr => mr.AssignedToUser)
                .OrderByDescending(mr => mr.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(mr => mr.RequestDate >= startDate && mr.RequestDate <= endDate)
                .Include(mr => mr.Asset)
                .Include(mr => mr.AssignedToUser)
                .OrderByDescending(mr => mr.RequestDate)
                .ToListAsync();
        }
    }
}

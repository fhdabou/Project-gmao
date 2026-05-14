using Microsoft.EntityFrameworkCore;
using ProjectGmao.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Repository implementation for Asset-specific queries
    /// </summary>
    public class AssetRepository : Repository<Asset>, IAssetRepository
    {
        public AssetRepository(GmaoContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Asset>> GetAssetsByDepartmentAsync(int departmentId)
        {
            return await _dbSet
                .Where(a => a.DepartmentId == departmentId)
                .Include(a => a.Department)
                .ToListAsync();
        }

        public async Task<IEnumerable<Asset>> GetAssetsByStatusAsync(string status)
        {
            return await _dbSet
                .Where(a => a.Status == status)
                .Include(a => a.Department)
                .ToListAsync();
        }

        public async Task<IEnumerable<Asset>> GetAssetsByLocationAsync(string location)
        {
            return await _dbSet
                .Where(a => a.Location == location)
                .Include(a => a.Department)
                .ToListAsync();
        }

        public async Task<IEnumerable<Asset>> GetOverdueMaintenanceAssetsAsync()
        {
            return await _dbSet
                .Include(a => a.Department)
                .Where(a => a.MaintenanceRequests.Any(mr => 
                    mr.Status != "Completed" && mr.Status != "Cancelled" &&
                    mr.ScheduledDate.HasValue && mr.ScheduledDate < DateTime.Now))
                .ToListAsync();
        }
    }
}

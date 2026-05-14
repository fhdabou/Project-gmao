using ProjectGmao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Specialized repository for Asset operations
    /// </summary>
    public interface IAssetRepository : IRepository<Asset>
    {
        Task<IEnumerable<Asset>> GetAssetsByDepartmentAsync(int departmentId);
        Task<IEnumerable<Asset>> GetAssetsByStatusAsync(string status);
        Task<IEnumerable<Asset>> GetAssetsByLocationAsync(string location);
        Task<IEnumerable<Asset>> GetOverdueMaintenanceAssetsAsync();
    }
}

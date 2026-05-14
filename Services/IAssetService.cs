using ProjectGmao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Services
{
    /// <summary>
    /// Asset management service interface
    /// </summary>
    public interface IAssetService
    {
        Task<Asset> CreateAssetAsync(Asset asset);
        Task<Asset> GetAssetByIdAsync(int id);
        Task<IEnumerable<Asset>> GetAllAssetsAsync();
        Task<IEnumerable<Asset>> GetAssetsByDepartmentAsync(int departmentId);
        Task<IEnumerable<Asset>> GetAssetsByStatusAsync(string status);
        Task<Asset> UpdateAssetAsync(Asset asset);
        Task<bool> DeleteAssetAsync(int id);
        Task<bool> UpdateAssetStatusAsync(int assetId, string newStatus);
        Task<IEnumerable<Asset>> GetOverdueMaintenanceAssetsAsync();
    }
}

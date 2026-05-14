using ProjectGmao.Data;
using ProjectGmao.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Services
{
    /// <summary>
    /// Asset management service implementation
    /// </summary>
    public class AssetService : IAssetService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AssetService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Asset> CreateAssetAsync(Asset asset)
        {
            if (asset == null)
                throw new ArgumentNullException(nameof(asset));

            asset.CreatedDate = DateTime.Now;
            asset.LastModifiedDate = DateTime.Now;
            asset.Status = asset.Status ?? "Active";

            await _unitOfWork.Assets.AddAsync(asset);
            await _unitOfWork.SaveChangesAsync();

            // Log asset creation in history
            await LogAssetChangeAsync(asset.Id, "Created", "Asset created", string.Empty);

            return asset;
        }

        public async Task<Asset> GetAssetByIdAsync(int id)
        {
            return await _unitOfWork.Assets.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Asset>> GetAllAssetsAsync()
        {
            return await _unitOfWork.Assets.GetAllAsync();
        }

        public async Task<IEnumerable<Asset>> GetAssetsByDepartmentAsync(int departmentId)
        {
            return await _unitOfWork.Assets.GetAssetsByDepartmentAsync(departmentId);
        }

        public async Task<IEnumerable<Asset>> GetAssetsByStatusAsync(string status)
        {
            return await _unitOfWork.Assets.GetAssetsByStatusAsync(status);
        }

        public async Task<Asset> UpdateAssetAsync(Asset asset)
        {
            if (asset == null)
                throw new ArgumentNullException(nameof(asset));

            asset.LastModifiedDate = DateTime.Now;
            _unitOfWork.Assets.Update(asset);
            await _unitOfWork.SaveChangesAsync();

            await LogAssetChangeAsync(asset.Id, "Modified", "Asset updated", string.Empty);

            return asset;
        }

        public async Task<bool> DeleteAssetAsync(int id)
        {
            var asset = await _unitOfWork.Assets.GetByIdAsync(id);
            if (asset == null)
                return false;

            _unitOfWork.Assets.Remove(asset);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAssetStatusAsync(int assetId, string newStatus)
        {
            var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);
            if (asset == null)
                return false;

            string oldStatus = asset.Status;
            asset.Status = newStatus;
            asset.LastModifiedDate = DateTime.Now;

            _unitOfWork.Assets.Update(asset);
            await _unitOfWork.SaveChangesAsync();

            await LogAssetChangeAsync(assetId, "StatusChanged", oldStatus, newStatus);

            return true;
        }

        public async Task<IEnumerable<Asset>> GetOverdueMaintenanceAssetsAsync()
        {
            return await _unitOfWork.Assets.GetOverdueMaintenanceAssetsAsync();
        }

        private async Task LogAssetChangeAsync(int assetId, string changeType, string oldValue, string newValue)
        {
            var history = new AssetHistory
            {
                AssetId = assetId,
                FieldName = "Status",
                OldValue = oldValue,
                NewValue = newValue,
                ChangeType = changeType,
                ChangedBy = "System",
                ChangedDate = DateTime.Now
            };

            await _unitOfWork.AssetHistories.AddAsync(history);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}

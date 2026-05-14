using System;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Unit of Work pattern interface for coordinating repositories
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IAssetRepository Assets { get; }
        IMaintenanceRequestRepository MaintenanceRequests { get; }
        IPartRepository Parts { get; }
        IUserRepository Users { get; }
        IRepository<Models.Department> Departments { get; }
        IRepository<Models.MaintenanceTask> MaintenanceTasks { get; }
        IRepository<Models.MaintenanceSchedule> MaintenanceSchedules { get; }
        IRepository<Models.PartInventory> PartInventories { get; }
        IRepository<Models.AssetHistory> AssetHistories { get; }

        Task<int> SaveChangesAsync();
        Task<bool> BeginTransactionAsync();
        Task<bool> CommitTransactionAsync();
        Task<bool> RollbackTransactionAsync();
    }
}

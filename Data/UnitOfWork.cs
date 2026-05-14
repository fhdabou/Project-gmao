using Microsoft.EntityFrameworkCore.Storage;
using ProjectGmao.Models;
using System;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Unit of Work implementation for coordinating all repositories
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GmaoContext _context;
        private IAssetRepository _assetRepository;
        private IMaintenanceRequestRepository _maintenanceRequestRepository;
        private IPartRepository _partRepository;
        private IUserRepository _userRepository;
        private IRepository<Department> _departmentRepository;
        private IRepository<MaintenanceTask> _maintenanceTaskRepository;
        private IRepository<MaintenanceSchedule> _maintenanceScheduleRepository;
        private IRepository<PartInventory> _partInventoryRepository;
        private IRepository<AssetHistory> _assetHistoryRepository;
        private IDbContextTransaction _transaction;

        public UnitOfWork(GmaoContext context)
        {
            _context = context;
        }

        public IAssetRepository Assets => _assetRepository ??= new AssetRepository(_context);
        public IMaintenanceRequestRepository MaintenanceRequests => _maintenanceRequestRepository ??= new MaintenanceRequestRepository(_context);
        public IPartRepository Parts => _partRepository ??= new PartRepository(_context);
        public IUserRepository Users => _userRepository ??= new UserRepository(_context);
        public IRepository<Department> Departments => _departmentRepository ??= new Repository<Department>(_context);
        public IRepository<MaintenanceTask> MaintenanceTasks => _maintenanceTaskRepository ??= new Repository<MaintenanceTask>(_context);
        public IRepository<MaintenanceSchedule> MaintenanceSchedules => _maintenanceScheduleRepository ??= new Repository<MaintenanceSchedule>(_context);
        public IRepository<PartInventory> PartInventories => _partInventoryRepository ??= new Repository<PartInventory>(_context);
        public IRepository<AssetHistory> AssetHistories => _assetHistoryRepository ??= new Repository<AssetHistory>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
            return true;
        }

        public async Task<bool> CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                await _transaction?.CommitAsync();
                return true;
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                _transaction?.Dispose();
            }
        }

        public async Task<bool> RollbackTransactionAsync()
        {
            try
            {
                await _transaction?.RollbackAsync();
                return true;
            }
            finally
            {
                _transaction?.Dispose();
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }
    }
}

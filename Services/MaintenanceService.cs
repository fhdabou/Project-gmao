using ProjectGmao.Data;
using ProjectGmao.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Services
{
    /// <summary>
    /// Maintenance management service implementation
    /// </summary>
    public class MaintenanceService : IMaintenanceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MaintenanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<MaintenanceRequest> CreateMaintenanceRequestAsync(MaintenanceRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            request.RequestNumber = GenerateRequestNumber();
            request.Status = request.Status ?? "Open";
            request.RequestDate = DateTime.Now;
            request.CreatedDate = DateTime.Now;
            request.LastModifiedDate = DateTime.Now;

            await _unitOfWork.MaintenanceRequests.AddAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return request;
        }

        public async Task<MaintenanceRequest> GetMaintenanceRequestByIdAsync(int id)
        {
            return await _unitOfWork.MaintenanceRequests.GetByIdAsync(id);
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetAllMaintenanceRequestsAsync()
        {
            return await _unitOfWork.MaintenanceRequests.GetAllAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByAssetAsync(int assetId)
        {
            return await _unitOfWork.MaintenanceRequests.GetRequestsByAssetAsync(assetId);
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByStatusAsync(string status)
        {
            return await _unitOfWork.MaintenanceRequests.GetRequestsByStatusAsync(status);
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByAssigneeAsync(int userId)
        {
            return await _unitOfWork.MaintenanceRequests.GetRequestsByAssigneeAsync(userId);
        }

        public async Task<MaintenanceRequest> UpdateMaintenanceRequestAsync(MaintenanceRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            request.LastModifiedDate = DateTime.Now;
            _unitOfWork.MaintenanceRequests.Update(request);
            await _unitOfWork.SaveChangesAsync();

            return request;
        }

        public async Task<bool> CompleteMaintenanceRequestAsync(int requestId, string completionNotes)
        {
            var request = await _unitOfWork.MaintenanceRequests.GetByIdAsync(requestId);
            if (request == null)
                return false;

            request.Status = "Completed";
            request.CompletionDate = DateTime.Now;
            request.CompletionNotes = completionNotes;
            request.LastModifiedDate = DateTime.Now;

            _unitOfWork.MaintenanceRequests.Update(request);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AssignMaintenanceRequestAsync(int requestId, int userId)
        {
            var request = await _unitOfWork.MaintenanceRequests.GetByIdAsync(requestId);
            if (request == null)
                return false;

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
                return false;

            request.AssignedToUserId = userId;
            request.Status = "In Progress";
            request.StartDate = DateTime.Now;
            request.LastModifiedDate = DateTime.Now;

            _unitOfWork.MaintenanceRequests.Update(request);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetOverdueRequestsAsync()
        {
            return await _unitOfWork.MaintenanceRequests.GetOverdueRequestsAsync();
        }

        public async Task<MaintenanceSchedule> CreateScheduleAsync(MaintenanceSchedule schedule)
        {
            if (schedule == null)
                throw new ArgumentNullException(nameof(schedule));

            schedule.CreatedDate = DateTime.Now;
            schedule.LastModifiedDate = DateTime.Now;
            schedule.IsActive = true;

            await _unitOfWork.MaintenanceSchedules.AddAsync(schedule);
            await _unitOfWork.SaveChangesAsync();

            return schedule;
        }

        private string GenerateRequestNumber()
        {
            return $"MR-{DateTime.Now:yyyyMMddHHmmss}";
        }
    }
}

using ProjectGmao.Data;
using ProjectGmao.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Services
{
    /// <summary>
    /// Inventory management service implementation
    /// </summary>
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Part> CreatePartAsync(Part part)
        {
            if (part == null)
                throw new ArgumentNullException(nameof(part));

            part.CreatedDate = DateTime.Now;
            part.LastModifiedDate = DateTime.Now;
            part.IsActive = true;

            await _unitOfWork.Parts.AddAsync(part);
            await _unitOfWork.SaveChangesAsync();

            return part;
        }

        public async Task<Part> GetPartByIdAsync(int id)
        {
            return await _unitOfWork.Parts.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Part>> GetAllPartsAsync()
        {
            return await _unitOfWork.Parts.GetAllAsync();
        }

        public async Task<IEnumerable<Part>> GetLowStockPartsAsync()
        {
            return await _unitOfWork.Parts.GetLowStockPartsAsync();
        }

        public async Task<IEnumerable<Part>> GetPartsByCategoryAsync(string category)
        {
            return await _unitOfWork.Parts.GetPartsByCategoryAsync(category);
        }

        public async Task<Part> UpdatePartAsync(Part part)
        {
            if (part == null)
                throw new ArgumentNullException(nameof(part));

            part.LastModifiedDate = DateTime.Now;
            _unitOfWork.Parts.Update(part);
            await _unitOfWork.SaveChangesAsync();

            return part;
        }

        public async Task<bool> UpdatePartStockAsync(int partId, int quantity, string movementType, string reference)
        {
            var part = await _unitOfWork.Parts.GetByIdAsync(partId);
            if (part == null)
                return false;

            // Update stock quantity
            if (movementType == "In")
                part.QuantityInStock += quantity;
            else if (movementType == "Out" || movementType == "Return")
                part.QuantityInStock -= quantity;

            if (part.QuantityInStock < 0)
                part.QuantityInStock = 0;

            part.LastModifiedDate = DateTime.Now;
            _unitOfWork.Parts.Update(part);

            // Log the inventory movement
            var inventory = new PartInventory
            {
                PartId = partId,
                MovementType = movementType,
                Quantity = quantity,
                MovementDate = DateTime.Now,
                Reference = reference,
                CreatedBy = "System",
                CreatedDate = DateTime.Now
            };

            await _unitOfWork.PartInventories.AddAsync(inventory);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<PartInventory>> GetPartInventoryHistoryAsync(int partId)
        {
            return await _unitOfWork.PartInventories.FindAsync(pi => pi.PartId == partId);
        }
    }
}

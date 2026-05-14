using ProjectGmao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Services
{
    /// <summary>
    /// Inventory management service interface
    /// </summary>
    public interface IInventoryService
    {
        Task<Part> CreatePartAsync(Part part);
        Task<Part> GetPartByIdAsync(int id);
        Task<IEnumerable<Part>> GetAllPartsAsync();
        Task<IEnumerable<Part>> GetLowStockPartsAsync();
        Task<IEnumerable<Part>> GetPartsByCategoryAsync(string category);
        Task<Part> UpdatePartAsync(Part part);
        Task<bool> UpdatePartStockAsync(int partId, int quantity, string movementType, string reference);
        Task<IEnumerable<PartInventory>> GetPartInventoryHistoryAsync(int partId);
    }
}

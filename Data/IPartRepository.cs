using ProjectGmao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Specialized repository for Part operations
    /// </summary>
    public interface IPartRepository : IRepository<Part>
    {
        Task<IEnumerable<Part>> GetLowStockPartsAsync();
        Task<IEnumerable<Part>> GetPartsByCategoryAsync(string category);
        Task<IEnumerable<Part>> GetPartsByManufacturerAsync(string manufacturer);
        Task<Part> GetPartByNumberAsync(string partNumber);
    }
}

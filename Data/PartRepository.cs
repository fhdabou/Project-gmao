using Microsoft.EntityFrameworkCore;
using ProjectGmao.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Repository implementation for Part-specific queries
    /// </summary>
    public class PartRepository : Repository<Part>, IPartRepository
    {
        public PartRepository(GmaoContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Part>> GetLowStockPartsAsync()
        {
            return await _dbSet
                .Where(p => p.QuantityInStock <= p.MinimumStockLevel && p.IsActive)
                .OrderBy(p => p.QuantityInStock)
                .ToListAsync();
        }

        public async Task<IEnumerable<Part>> GetPartsByCategoryAsync(string category)
        {
            return await _dbSet
                .Where(p => p.Category == category && p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Part>> GetPartsByManufacturerAsync(string manufacturer)
        {
            return await _dbSet
                .Where(p => p.Manufacturer == manufacturer && p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Part> GetPartByNumberAsync(string partNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(p => p.PartNumber == partNumber);
        }
    }
}

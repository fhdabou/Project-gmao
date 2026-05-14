using System;
using System.Collections.Generic;

namespace ProjectGmao.Models
{
    /// <summary>
    /// Represents a spare part or component in inventory
    /// </summary>
    public class Part
    {
        public int Id { get; set; }
        public string PartNumber { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Manufacturer { get; set; }
        public decimal UnitCost { get; set; }
        public int QuantityInStock { get; set; }
        public int MinimumStockLevel { get; set; }
        public int ReorderQuantity { get; set; }
        public string Unit { get; set; } // Piece, Box, Kg, Liter, etc.
        public string Location { get; set; } // Storage location
        public string Supplier { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }

        public virtual ICollection<PartInventory> InventoryHistory { get; set; }
    }
}

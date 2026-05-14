using System;

namespace ProjectGmao.Models
{
    /// <summary>
    /// Represents inventory movement history for parts
    /// </summary>
    public class PartInventory
    {
        public int Id { get; set; }
        public int PartId { get; set; }
        public string MovementType { get; set; } // In, Out, Adjustment, Return
        public int Quantity { get; set; }
        public DateTime MovementDate { get; set; }
        public string Reference { get; set; } // Maintenance request number, purchase order, etc.
        public string Notes { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual Part Part { get; set; }
    }
}

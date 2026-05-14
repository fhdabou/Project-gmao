using System;
using System.Collections.Generic;

namespace ProjectGmao.Models
{
    /// <summary>
    /// Represents a preventive maintenance schedule for an asset
    /// </summary>
    public class MaintenanceSchedule
    {
        public int Id { get; set; }
        public string ScheduleName { get; set; }
        public string Description { get; set; }
        public int AssetId { get; set; }
        public string Frequency { get; set; } // Daily, Weekly, Monthly, Quarterly, Yearly
        public int FrequencyValue { get; set; } // Number of days/weeks/months between maintenance
        public DateTime NextMaintenanceDate { get; set; }
        public DateTime LastMaintenanceDate { get; set; }
        public bool IsActive { get; set; }
        public decimal EstimatedCost { get; set; }
        public string MaintenanceType { get; set; } // Inspection, Lubrication, Cleaning, Repair, Replacement
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }

        public virtual Asset Asset { get; set; }
    }
}

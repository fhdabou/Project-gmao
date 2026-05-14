using System;

namespace ProjectGmao.Models
{
    /// <summary>
    /// Represents an individual task within a maintenance request
    /// </summary>
    public class MaintenanceTask
    {
        public int Id { get; set; }
        public string TaskNumber { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // Not Started, In Progress, Completed
        public DateTime? StartDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public decimal EstimatedHours { get; set; }
        public decimal? ActualHours { get; set; }
        public int MaintenanceRequestId { get; set; }
        public int AssetId { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }

        public virtual MaintenanceRequest MaintenanceRequest { get; set; }
        public virtual Asset Asset { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace ProjectGmao.Models
{
    /// <summary>
    /// Represents a maintenance request for an asset
    /// </summary>
    public class MaintenanceRequest
    {
        public int Id { get; set; }
        public string RequestNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; } // Low, Medium, High, Critical
        public string Status { get; set; } // Open, In Progress, Completed, Cancelled, On Hold
        public string RequestType { get; set; } // Preventive, Corrective, Emergency
        public DateTime RequestDate { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? CompletionDate { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
        public int AssetId { get; set; }
        public int? AssignedToUserId { get; set; }
        public string CompletionNotes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }

        public virtual Asset Asset { get; set; }
        public virtual User AssignedToUser { get; set; }
        public virtual ICollection<MaintenanceTask> MaintenanceTasks { get; set; }
    }
}

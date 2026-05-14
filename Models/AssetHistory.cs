using System;

namespace ProjectGmao.Models
{
    /// <summary>
    /// Represents the audit trail for asset modifications
    /// </summary>
    public class AssetHistory
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string FieldName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string ChangeType { get; set; } // Created, Modified, StatusChanged, MaintenancePerformed
        public string ChangedBy { get; set; }
        public DateTime ChangedDate { get; set; }

        public virtual Asset Asset { get; set; }
    }
}

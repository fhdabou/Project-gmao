using System;
using System.Collections.Generic;

namespace ProjectGmao.Models
{
    /// <summary>
    /// Represents a department or facility in the organization
    /// </summary>
    public class Department
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string Manager { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }

        public virtual ICollection<Asset> Assets { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }
}

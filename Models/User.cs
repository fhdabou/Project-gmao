using System;
using System.Collections.Generic;

namespace ProjectGmao.Models
{
    /// <summary>
    /// Represents a user in the GMAO system with authentication and authorization
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public string Role { get; set; } // Admin, Supervisor, Technician, Requester
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public int DepartmentId { get; set; }

        public virtual Department Department { get; set; }
        public virtual ICollection<MaintenanceRequest> AssignedRequests { get; set; }
    }
}

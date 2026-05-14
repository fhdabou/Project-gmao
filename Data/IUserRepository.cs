using ProjectGmao.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectGmao.Data
{
    /// <summary>
    /// Specialized repository for User operations
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserByEmailAsync(string email);
        Task<IEnumerable<User>> GetUsersByDepartmentAsync(int departmentId);
        Task<IEnumerable<User>> GetUsersByRoleAsync(string role);
        Task<bool> IsUsernameUniqueAsync(string username);
        Task<bool> IsEmailUniqueAsync(string email);
    }
}

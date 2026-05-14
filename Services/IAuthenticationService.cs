using ProjectGmao.Models;
using System.Threading.Tasks;

namespace ProjectGmao.Services
{
    /// <summary>
    /// Authentication service interface
    /// </summary>
    public interface IAuthenticationService
    {
        Task<User> RegisterAsync(string username, string email, string firstName, string lastName, string password, string role, int departmentId);
        Task<User> LoginAsync(string username, string password);
        Task<bool> ValidatePasswordAsync(User user, string password);
        Task<User> UpdatePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> ChangeUserStatusAsync(int userId, bool isActive);
    }
}

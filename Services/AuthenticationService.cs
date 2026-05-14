using ProjectGmao.Data;
using ProjectGmao.Models;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProjectGmao.Services
{
    /// <summary>
    /// Authentication service implementation with secure password hashing
    /// </summary>
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private const int SaltSize = 16;
        private const int HashSize = 20;
        private const int Iterations = 10000;

        public AuthenticationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User> RegisterAsync(string username, string email, string firstName, string lastName, string password, string role, int departmentId)
        {
            // Check if username already exists
            if (!await _unitOfWork.Users.IsUsernameUniqueAsync(username))
                throw new InvalidOperationException("Username already exists");

            if (!await _unitOfWork.Users.IsEmailUniqueAsync(email))
                throw new InvalidOperationException("Email already exists");

            var (hash, salt) = HashPassword(password);

            var user = new User
            {
                Username = username,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = role,
                DepartmentId = departmentId,
                IsActive = true,
                CreatedDate = DateTime.Now,
                LastModifiedDate = DateTime.Now
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
            return user;
        }

        public async Task<User> LoginAsync(string username, string password)
        {
            var user = await _unitOfWork.Users.GetUserByUsernameAsync(username);
            if (user == null || !user.IsActive)
                throw new InvalidOperationException("Invalid username or password");

            if (!ValidatePassword(password, user.PasswordHash, user.PasswordSalt))
                throw new InvalidOperationException("Invalid username or password");

            return user;
        }

        public async Task<bool> ValidatePasswordAsync(User user, string password)
        {
            if (user == null)
                return false;

            return ValidatePassword(password, user.PasswordHash, user.PasswordSalt);
        }

        public async Task<User> UpdatePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
                throw new InvalidOperationException("User not found");

            if (!ValidatePassword(currentPassword, user.PasswordHash, user.PasswordSalt))
                throw new InvalidOperationException("Current password is incorrect");

            var (hash, salt) = HashPassword(newPassword);
            user.PasswordHash = hash;
            user.PasswordSalt = salt;
            user.LastModifiedDate = DateTime.Now;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();
            return user;
        }

        public async Task<bool> ChangeUserStatusAsync(int userId, bool isActive)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
                throw new InvalidOperationException("User not found");

            user.IsActive = isActive;
            user.LastModifiedDate = DateTime.Now;
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private (string hash, string salt) HashPassword(string password)
        {
            using (var rng = new Rfc2898DeriveBytes(password, SaltSize, Iterations, HashAlgorithmName.SHA256))
            {
                var salt = Convert.ToBase64String(rng.Salt);
                var hash = Convert.ToBase64String(rng.GetBytes(HashSize));
                return (hash, salt);
            }
        }

        private bool ValidatePassword(string password, string hash, string salt)
        {
            try
            {
                var saltBytes = Convert.FromBase64String(salt);
                using (var rng = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256))
                {
                    var computedHash = Convert.ToBase64String(rng.GetBytes(HashSize));
                    return hash == computedHash;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}

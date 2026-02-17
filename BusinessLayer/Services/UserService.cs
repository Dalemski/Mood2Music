using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using BusinessLayer.Interfaces;

namespace BusinessLayer.Services
{
    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(UserRepository userRepository, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> IsEmailInUseAsync(string email)
        {
            return await _userRepository.IsEmailInUseAsync(email);
        }

        public async Task RegisterUserAsync(RegisterModel registerModel)
        {
            var predefinedAvatars = new List<string>
            {
                "~/images/avatars/avatar1.png",
                "~/images/avatars/avatar2.png",
                "~/images/avatars/avatar3.png",
                "~/images/avatars/avatar4.png"
            };

            var random = new Random();
            var randomAvatar = predefinedAvatars[random.Next(predefinedAvatars.Count)];

            var user = new User
            {
                Name = registerModel.Name,
                Email = registerModel.Email,
                Password = _passwordHasher.HashPassword(null, registerModel.Password),
                IsActive = true,
                ProfilePictureUrl = randomAvatar
            };

            await _userRepository.AddUserAsync(user);
        }

        public async Task<User> AuthenticateUserAsync(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);

            if (user == null)
            {
                return null; 
                
            }

            var passwordVerificationResult = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
            if (passwordVerificationResult != PasswordVerificationResult.Success)
            {
                return null; 
            }

            return user; 
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _userRepository.GetUserByIdAsync(userId);
        }
        public async Task UpdateUserProfilePictureAsync(int userId, string profilePictureUrl)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user != null)
            {
                user.ProfilePictureUrl = profilePictureUrl;
                await _userRepository.UpdateUserAsync(user);
            }
        }

        public async Task<string> GetProfilePictureUrlAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            return user?.ProfilePictureUrl ?? string.Empty;
        }
   }
}
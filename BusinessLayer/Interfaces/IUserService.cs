using System.Threading.Tasks;
using DataAccessLayer.Models;

namespace BusinessLayer.Interfaces
{
   public interface IUserService
   {
      Task RegisterUserAsync(RegisterModel registerModel);
      Task<User> AuthenticateUserAsync(string email, string password);
      Task<User> GetUserByIdAsync(int userId);
      Task UpdateUserProfilePictureAsync(int userId, string profilePictureUrl);
      Task<bool> IsEmailInUseAsync(string email);
      
    }
}

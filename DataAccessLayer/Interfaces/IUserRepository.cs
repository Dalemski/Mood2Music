using DataAccessLayer.Models;

namespace DataAccessLayer.Interfaces
{
   public interface IUserRepository
   {
      Task<bool> IsEmailInUseAsync(string email);
      Task AddUserAsync(User user);
      Task<User> GetUserByEmailAsync(string email);
      Task<User> GetUserByIdAsync(int userId);
      Task UpdateUserAsync(User user);
      Task DeleteUserAsync(int userId);
   }
}
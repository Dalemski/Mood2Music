using DataAccessLayer.Models;

namespace DataAccessLayer.Interfaces
{
   public interface IPlaylistRepository
   {
         Task<PlaylistModel> CreatePlaylistAsync(string name, int userId, string pictureUrl);
         Task<List<PlaylistModel>> GetPlaylistsByUserIdAsync(int userId);
         Task DeletePlaylistAsync(int playlistId);
         Task AddSongToPlaylistAsync(int playlistId, int songId);
         Task RemoveSongFromPlaylistAsync(int playlistId, int songId);
   }
}
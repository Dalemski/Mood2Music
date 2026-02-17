
using DataAccessLayer.Models;

namespace BusinessLayer.Interfaces
{
    public interface IPlaylistService
    {
        Task<PlaylistModel> CreatePlaylistAsync(string name, int userId, string pictureUrl);
        Task<List<PlaylistModel>> GetPlaylistsByUserIdAsync(int userId);
        Task DeletePlaylistAsync(int playlistId);
        Task AddSongToPlaylistAsync(int playlistId, int songId);
        Task RemoveSongFromPlaylistAsync(int playlistId, int songId);
        Task<List<PlaylistModel>> GetSongsFromPlaylistAsync(int playlistId);
        Task<PlaylistModel> GetPlaylistByIdAsync(int playlistId);
        Task<PlaylistModel> UpdatePlaylistAsync(int playlistId, string name, string pictureUrl);
        Task<bool> IsSongInPlaylistAsync(SongModel song, int playlistId);
    }
}

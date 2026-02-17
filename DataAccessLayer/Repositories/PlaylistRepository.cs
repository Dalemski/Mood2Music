namespace DataAccessLayer.Repositories
{
    using DataAccessLayer.Models;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using DataAccessLayer.Interfaces;

    public class PlaylistRepository : IPlaylistRepository
    {
        private readonly ApplicationDbContext _context;

        public PlaylistRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PlaylistModel> CreatePlaylistAsync(string name, int userId, string _pictureUrl)
        {
            var playlist = new PlaylistModel
            {
                Name = name,
                UserId = userId,
                PictureUrl = _pictureUrl
            };

            _context.Playlists.Add(playlist);
            await _context.SaveChangesAsync();
            return playlist;
        }

        public async Task<List<PlaylistModel>> GetPlaylistsByUserIdAsync(int userId)
        {
            return await _context.Playlists
                .Where(p => p.UserId == userId)
                .Include(p => p.PlaylistSongs)
                .ThenInclude(ps => ps.Song)
                .ToListAsync();
        }

        public async Task DeletePlaylistAsync(int playlistId)
        {
            var playlist = await _context.Playlists.FindAsync(playlistId);
            if (playlist != null)
            {
                _context.Playlists.Remove(playlist);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddSongToPlaylistAsync(int playlistId, int songId)
        {
            var playlistSong = new PlaylistSongModel { PlaylistId = playlistId, SongId = songId };
            _context.PlaylistSongs.Add(playlistSong);
            await _context.SaveChangesAsync();
        }
        public async Task RemoveSongFromPlaylistAsync(int playlistId, int songId)
        {
            var playlistSong = await _context.PlaylistSongs
                  .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);
            if (playlistSong != null)
            {
                _context.PlaylistSongs.Remove(playlistSong);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<PlaylistModel>> GetSongsFromPlaylistAsync(int playlistId)
        {
            return await _context.Playlists
                .Where(p => p.Id == playlistId)
                .Include(p => p.PlaylistSongs)
                .ThenInclude(ps => ps.Song)
                .ToListAsync();
        }

        public async Task<PlaylistModel> GetPlaylistByIdAsync(int playlistId)
        {
            return await _context.Playlists
                .Include(p => p.PlaylistSongs)
                .ThenInclude(ps => ps.Song)
                .FirstOrDefaultAsync(p => p.Id == playlistId);
        }

        public async Task<PlaylistModel> UpdatePlaylistAsync(int playlistId, string name, string pictureUrl)
        {
            var playlist = await _context.Playlists.FindAsync(playlistId);
            if (playlist != null)
            {
                playlist.Name = name;
                playlist.PictureUrl = pictureUrl;
                await _context.SaveChangesAsync();
            }
            return playlist;
        }
    }
}
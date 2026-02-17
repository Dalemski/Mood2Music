using DataAccessLayer.Interfaces;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories
{
    public class SongRepository : ISongRepository
    {
        private readonly ApplicationDbContext _context;

        public SongRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SaveSongAsync(SongModel song)
        {
            var existingSong = await _context.Songs.FirstOrDefaultAsync(s => s.SongName == song.SongName && s.Artist == song.Artist);
            if (existingSong == null)
            {
                _context.Songs.Add(song);
            }
            else
            {
                existingSong.LikeCount = song.LikeCount;
                existingSong.YouTubeLink = song.YouTubeLink;
                existingSong.Genre = song.Genre;
                existingSong.Mood = song.Mood;
                
            }
            await _context.SaveChangesAsync();
        }

        public async Task<SongModel> GetSongFromDataBase(string songName, string artist)
        {
            return await _context.Songs.FirstOrDefaultAsync(s => s.SongName == songName && s.Artist == artist);
        }

        public async Task<SongModel> GetSongById(int id)
        {
            return await _context.Songs.FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
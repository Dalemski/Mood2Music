using DataAccessLayer.Models;

namespace DataAccessLayer.Interfaces
{
   public interface ISongRepository
   {
         Task SaveSongAsync(SongModel song);
         Task<SongModel> GetSongFromDataBase(string songName, string artist);
         Task<SongModel> GetSongById(int id);
   }
}
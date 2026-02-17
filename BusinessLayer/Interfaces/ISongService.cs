using System.Collections.Generic;
using System.Threading.Tasks;
using DataAccessLayer.Models;

namespace BusinessLayer.Interfaces
{
   public interface ISongService
   {
      Task<string> GetSongAsync(string genre, string mood);
      Task<string> GetSimilarSongsAsync(string songName, string artist);
      Task<string> GetNextSongAsync(string genre, string mood);
      Task<string> GetLastSongAsync();
      Task<int> LikeSong(int songId);
      Task<int> DislikeSong(int songId);
      Task<SongModel> GetSongByIdAsync(int id);
    }
}

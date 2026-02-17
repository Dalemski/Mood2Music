using System.Collections.Generic;
using System.Threading.Tasks;
using DataAccessLayer.Models;

namespace BusinessLayer.Interfaces
{
   public interface IApiService
   {
      Task<List<SongModel>> FetchSongsFromLastFmAsync(string genre, string mood);
      Task<string> FetchSongFromYouTubeAsync(string query);
        
      Task<List<SongModel>> GetSimilarSongsAsync(string songName, string artist);
    }
}

using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using BusinessLayer.Interfaces;

namespace BusinessLayer.Services
{
    public class SongService : ISongService
    {
        private readonly ApiService _externalApiService;
        private readonly SongRepository _songRepository;
        private List<SongModel> _cachedSongs = new List<SongModel>();
        private int _currentSongIndex = -1;

        public List<SongModel> CachedSongs
        {
            get => _cachedSongs;
            set => _cachedSongs = value;
        }

        public int CurrentSongIndex
        {
            get => _currentSongIndex;
            set => _currentSongIndex = value;
        }

        public SongService(ApiService externalApiService, SongRepository songRepository)
        {
            _externalApiService = externalApiService;
            _songRepository = songRepository;
        }
        /// <summary>
        /// Retrieves a song based on the provided genre and mood.
        /// </summary>
        /// <param name="genre"></param>
        /// <param name="mood"></param>
        /// <returns></returns>
        public async Task<string> GetSongAsync(string genre, string mood)
        {
            if (!_cachedSongs.Any() || _currentSongIndex >= _cachedSongs.Count - 1)
            {
                var songs = await _externalApiService.FetchSongsFromLastFmAsync(genre, mood);

                if (songs == null || !songs.Any())
                {
                    return null;
                }

                _cachedSongs = songs;
                _currentSongIndex = -1;
            }

            _currentSongIndex++;
            var currentSong = _cachedSongs[_currentSongIndex];

            var songFromDb = await _songRepository.GetSongFromDataBase(currentSong.SongName, currentSong.Artist);
            if (songFromDb != null)
            {
                currentSong.Id = songFromDb.Id;
                currentSong.LikeCount = songFromDb.LikeCount;
                return songFromDb.YouTubeLink;
            }

            var videoId = await _externalApiService.FetchSongFromYouTubeAsync($"{currentSong.SongName} {currentSong.Artist}");
            if (string.IsNullOrEmpty(videoId))
            {
                return null;
            }

            currentSong.YouTubeLink = $"https://www.youtube.com/embed/{videoId}";
            await _songRepository.SaveSongAsync(currentSong);

            return currentSong.YouTubeLink;
        }

        /// <summary>
        /// Retrieves similar songs based on the provided artist and song name.
        /// </summary>
        /// <param name="artist"></param>
        /// <param name="song"></param>
        /// <returns></returns>
        public async Task<string> GetSimilarSongsAsync(string artist, string song)
        {
            if (!_cachedSongs.Any() || _currentSongIndex >= _cachedSongs.Count - 1)
            {
                var songs = await _externalApiService.GetSimilarSongsAsync(artist, song);

                if (songs == null || !songs.Any())
                {
                    return "No songs found for the given genre and mood.";
                }

                _cachedSongs = songs;
                _currentSongIndex = -1;
            }

            _currentSongIndex++;
            var currentSong = _cachedSongs[_currentSongIndex];

            var songFromDb = await _songRepository.GetSongFromDataBase(currentSong.SongName, currentSong.Artist);
            if (songFromDb != null)
            {
                currentSong.Id = songFromDb.Id;
                currentSong.LikeCount = songFromDb.LikeCount;
                return songFromDb.YouTubeLink;
            }

            var videoId = await _externalApiService.FetchSongFromYouTubeAsync($"{currentSong.SongName} {currentSong.Artist}");
            if (string.IsNullOrEmpty(videoId))
            {
                return "No YouTube link found for the song.";
            }

            currentSong.YouTubeLink = $"https://www.youtube.com/embed/{videoId}";
            await _songRepository.SaveSongAsync(currentSong);
            System.Console.WriteLine($"Song saved to database: {currentSong.SongName} by {currentSong.Artist}");
            return currentSong.YouTubeLink;
        }
        /// <summary>
        /// Retrieves the next song from cashed songs.
        /// </summary>
        /// <param name="genre"></param>
        /// <param name="mood"></param>
        /// <returns></returns>
        public async Task<string> GetNextSongAsync(string genre, string mood)
        {
            if (!_cachedSongs.Any() || _currentSongIndex >= _cachedSongs.Count - 1)
            {
                var songs = await _externalApiService.FetchSongsFromLastFmAsync(genre, mood);

                if (songs == null || !songs.Any())
                {
                    return "No songs found for the given genre and mood.";
                }

                _cachedSongs = songs;
                _currentSongIndex = -1;
            }

            _currentSongIndex++;

            if (_currentSongIndex < 0 || _currentSongIndex >= _cachedSongs.Count)
            {
                return "No more songs available.";
            }

            var currentSong = _cachedSongs[_currentSongIndex];

            var songFromDb = await _songRepository.GetSongFromDataBase(currentSong.SongName, currentSong.Artist);
            if (songFromDb != null)
            {
                currentSong.Id = songFromDb.Id;
                currentSong.LikeCount = songFromDb.LikeCount;
                currentSong.YouTubeLink = songFromDb.YouTubeLink;
            }
            else
            {
                var videoId = await _externalApiService.FetchSongFromYouTubeAsync($"{currentSong.SongName} {currentSong.Artist}");
                if (!string.IsNullOrEmpty(videoId))
                {
                    currentSong.YouTubeLink = $"https://www.youtube.com/embed/{videoId}";
                }

                await _songRepository.SaveSongAsync(currentSong);
            }

            return currentSong.YouTubeLink;
        }

        public async Task<string> GetLastSongAsync()
        {
            if (_cachedSongs.Any() && _currentSongIndex > 0)
            {
                _currentSongIndex--;
                var lastSong = _cachedSongs[_currentSongIndex];

                var songFromDb = await _songRepository.GetSongFromDataBase(lastSong.SongName, lastSong.Artist);
                if (songFromDb != null)
                {
                    lastSong.YouTubeLink = songFromDb.YouTubeLink;
                }

                return lastSong.YouTubeLink ?? "YouTube link not available.";
            }

            return "No previous song available.";
        }

        public async Task<int> LikeSong(int songId)
        {
            var song = await _songRepository.GetSongById(songId);
            if (song != null)
            {
                song.LikeCount++;
                await _songRepository.SaveSongAsync(song);
                return song.LikeCount;
            }
            return 0;
        }

        public async Task<int> DislikeSong(int songId)
        {
            var song = await _songRepository.GetSongById(songId);
            if (song != null)
            {
                song.LikeCount--;
                await _songRepository.SaveSongAsync(song);
                return song.LikeCount;
            }
            return 0;
        }

        public async Task<SongModel> GetSongByIdAsync(int id)
        {
            return await _songRepository.GetSongById(id);
        }

        public async Task<string> DisplaySongAsync(int id)
        {
            var song = await _songRepository.GetSongById(id);
            if (song != null)
            {
                return song.YouTubeLink;
            }
            else
            {
                return "Song not found.";
            }
        }

       
    }
}
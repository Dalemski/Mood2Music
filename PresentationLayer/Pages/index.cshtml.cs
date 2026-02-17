using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using DataAccessLayer.Models;
using Newtonsoft.Json;

namespace PresentationLayer.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SongService _songService;
        private readonly PlaylistService _playlistService;
        private readonly UserService _userService;
        public List<PlaylistModel> Playlists { get; set; } = new List<PlaylistModel>();
        public string YouTubeLink { get; set; }

        [BindProperty]
        public string Genre { get; set; }

        [BindProperty]
        public string Mood { get; set; }
        public int LikeCount { get; set; }
        public string SongName { get; set; }
        public string Artist { get; set; }
        public bool IsSongPlaying { get; set; }
        public bool IsFirstSong => _songService.CurrentSongIndex <= 0;
        public bool IsLastSong => _songService.CurrentSongIndex >= _songService.CachedSongs.Count - 1;

        public bool isLoggedIn => HttpContext.Session.TryGetValue("UserId", out _);

        public IndexModel(SongService songService, PlaylistService playlistService, UserService userService)
        {
            _songService = songService;
            _userService = userService;
            _playlistService = playlistService;
        }

        public async Task OnGetAsync()
        {

            if (HttpContext.Session.TryGetValue("UserId", out _))
            {
                int? userId = HttpContext.Session.GetInt32("UserId");

                if (userId.HasValue)
                {
                    int accountId = userId.Value;
                    Playlists = await _playlistService.GetPlaylistsByUserIdAsync(accountId);
                }
            }
            else
            {
                // TempData["ErrorMessage"] = "You need to be logged in to add songs to a playlist.";
                Playlists = null; 
            }
            
        }

        public async Task<IActionResult> OnPostFindTrackAsync()
        {
            if (!string.IsNullOrEmpty(Genre) && !string.IsNullOrEmpty(Mood))
            {
                _songService.CachedSongs = new List<SongModel>();
                _songService.CurrentSongIndex = -1;

                YouTubeLink = await _songService.GetSongAsync(Genre, Mood);

                if (!string.IsNullOrEmpty(YouTubeLink))
                {
                    HttpContext.Session.SetString("CachedSongs", JsonConvert.SerializeObject(_songService.CachedSongs));
                    HttpContext.Session.SetInt32("CurrentSongIndex", _songService.CurrentSongIndex);

                    if (_songService.CurrentSongIndex >= 0 && _songService.CurrentSongIndex < _songService.CachedSongs.Count)
                    {
                        var currentSong = _songService.CachedSongs[_songService.CurrentSongIndex];
                        LikeCount = currentSong.LikeCount;
                        SongName = currentSong.SongName;
                        Artist = currentSong.Artist;
                        IsSongPlaying = true;
                        int? userId = HttpContext.Session.GetInt32("UserId");
                        if (userId.HasValue)
                        {
                            int accountId = userId.Value;
                            Playlists = await _playlistService.GetPlaylistsByUserIdAsync(accountId);
                        }
                    }
                }
                else
                {
                    YouTubeLink = null;
                    TempData["ErrorMessage"] = "No songs found for the given genre and mood.";
                    return Page();
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Please enter both genre and mood.");
                return Page();
            }


            return Page();
        }

        public async Task<IActionResult> OnPostStopSongAsync()
        {
            YouTubeLink = null;
            SongName = null;
            Artist = null;
            IsSongPlaying = false; 
            return Page();
        }

        public async Task<IActionResult> OnPostNextSongAsync()
        {
            var cachedSongsJson = HttpContext.Session.GetString("CachedSongs");
            if (!string.IsNullOrEmpty(cachedSongsJson))
            {
                _songService.CachedSongs = JsonConvert.DeserializeObject<List<SongModel>>(cachedSongsJson);
            }
            _songService.CurrentSongIndex = HttpContext.Session.GetInt32("CurrentSongIndex") ?? -1;

            YouTubeLink = await _songService.GetNextSongAsync(Genre, Mood);

            if (!string.IsNullOrEmpty(YouTubeLink))
            {
                HttpContext.Session.SetString("CachedSongs", JsonConvert.SerializeObject(_songService.CachedSongs));
                HttpContext.Session.SetInt32("CurrentSongIndex", _songService.CurrentSongIndex);

                if (_songService.CurrentSongIndex >= 0 && _songService.CurrentSongIndex < _songService.CachedSongs.Count)
                {
                    var currentSong = _songService.CachedSongs[_songService.CurrentSongIndex];
                    LikeCount = currentSong.LikeCount;
                    SongName = currentSong.SongName;
                    Artist = currentSong.Artist;
                    IsSongPlaying = true;

                    int? userId = HttpContext.Session.GetInt32("UserId");
                        if (userId.HasValue)
                        {
                            int accountId = userId.Value;
                            Playlists = await _playlistService.GetPlaylistsByUserIdAsync(accountId);
                        } 
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostLastSongAsync()
        {
            var cachedSongsJson = HttpContext.Session.GetString("CachedSongs");
            if (!string.IsNullOrEmpty(cachedSongsJson))
            {
                _songService.CachedSongs = JsonConvert.DeserializeObject<List<SongModel>>(cachedSongsJson);
            }
            _songService.CurrentSongIndex = HttpContext.Session.GetInt32("CurrentSongIndex") ?? -1;

            YouTubeLink = await _songService.GetLastSongAsync();

            if (!string.IsNullOrEmpty(YouTubeLink))
            {
                HttpContext.Session.SetString("CachedSongs", JsonConvert.SerializeObject(_songService.CachedSongs));
                HttpContext.Session.SetInt32("CurrentSongIndex", _songService.CurrentSongIndex);

                if (_songService.CurrentSongIndex >= 0 && _songService.CurrentSongIndex < _songService.CachedSongs.Count)
                {
                    var currentSong = _songService.CachedSongs[_songService.CurrentSongIndex];
                    LikeCount = currentSong.LikeCount;
                    SongName = currentSong.SongName;
                    Artist = currentSong.Artist;
                    IsSongPlaying = true;

                    int? userId = HttpContext.Session.GetInt32("UserId");
                        if (userId.HasValue)
                        {
                            int accountId = userId.Value;
                            Playlists = await _playlistService.GetPlaylistsByUserIdAsync(accountId);
                        } 
                }
                else{
                    _songService.CurrentSongIndex = -1;
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostLikeSongAsync()
        {
            await UpdateLikeCountAsync(_songService.LikeSong);
            IsSongPlaying = true;

            return new JsonResult(new { success = true, likeCount = LikeCount });
        }

        public async Task<IActionResult> OnPostDislikeSongAsync()
        {
            await UpdateLikeCountAsync(_songService.DislikeSong);
            IsSongPlaying = true;

            return new JsonResult(new { success = true, likeCount = LikeCount });
        }

        private async Task UpdateLikeCountAsync(Func<int, Task<int>> updateLikeCountMethod)
        {
            var cachedSongsJson = HttpContext.Session.GetString("CachedSongs");
            if (!string.IsNullOrEmpty(cachedSongsJson))
            {
                _songService.CachedSongs = JsonConvert.DeserializeObject<List<SongModel>>(cachedSongsJson);
            }
            _songService.CurrentSongIndex = HttpContext.Session.GetInt32("CurrentSongIndex") ?? -1;

            if (_songService.CurrentSongIndex >= 0 && _songService.CurrentSongIndex < _songService.CachedSongs.Count)
            {
                var currentSong = _songService.CachedSongs[_songService.CurrentSongIndex];
                int songId = currentSong.Id;
                var updatedLikeCount = await updateLikeCountMethod(songId);
                YouTubeLink = currentSong.YouTubeLink;
                IsSongPlaying = true;


                currentSong.LikeCount = updatedLikeCount;
                HttpContext.Session.SetString("CachedSongs", JsonConvert.SerializeObject(_songService.CachedSongs));

                LikeCount = updatedLikeCount;
            }
        }

        public async Task<IActionResult> OnPostAddSongToPlaylistAsync(int playlistId)
        {
            var cachedSongsJson = HttpContext.Session.GetString("CachedSongs");
            if (!string.IsNullOrEmpty(cachedSongsJson))
            {
                _songService.CachedSongs = JsonConvert.DeserializeObject<List<SongModel>>(cachedSongsJson);
            }
            _songService.CurrentSongIndex = HttpContext.Session.GetInt32("CurrentSongIndex") ?? -1;

            if (_songService.CurrentSongIndex >= 0 && _songService.CurrentSongIndex < _songService.CachedSongs.Count)
            {
                var currentSong = _songService.CachedSongs[_songService.CurrentSongIndex];
                YouTubeLink = currentSong.YouTubeLink;
                SongName = currentSong.SongName;
                Artist = currentSong.Artist;

                int? userId = HttpContext.Session.GetInt32("UserId");
                int accountId = userId ?? -1;

                if (await _playlistService.IsSongInPlaylistAsync(currentSong, playlistId))
                {
                    TempData["ErrorMessage"] = "This song is already in the playlist.";
                    IsSongPlaying = true;
                    if (userId.HasValue)
                    {
                        Playlists = await _playlistService.GetPlaylistsByUserIdAsync(accountId);
                    }
                    return Page();
                }

                await _playlistService.AddSongToPlaylistAsync(playlistId, currentSong.Id);
                TempData["SuccessMessage"] = "Song added to playlist successfully.";
                IsSongPlaying = true;
                YouTubeLink = currentSong.YouTubeLink;
                SongName = currentSong.SongName;
                Artist = currentSong.Artist;
                LikeCount = currentSong.LikeCount;
                if (userId.HasValue)
                {
                    Playlists = await _playlistService.GetPlaylistsByUserIdAsync(accountId);
                }
                return Page();
            }

            TempData["ErrorMessage"] = "Failed to add song to playlist.";
            if (_songService.CurrentSongIndex >= 0 && _songService.CurrentSongIndex < _songService.CachedSongs.Count)
            {
                YouTubeLink = _songService.CachedSongs[_songService.CurrentSongIndex].YouTubeLink;
            }
            return Page();
        }
    }
}
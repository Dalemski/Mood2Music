using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Pages
{
    public class PlaylistSongsPageModel : BasePageModel
    {
        private readonly PlaylistService _playlistService;
        private readonly SongService _songService;

        public PlaylistSongsPageModel(PlaylistService playlistService, SongService songService)
        {
            _playlistService = playlistService;
            _songService = songService;
        }

         public string PlaylistName { get; set; }
         public string PictureUrl { get; set; }
         public int PlaylistId { get; set; }
         public string YouTubeLink { get; set; }

         public string SongName { get; set; }
         public string Artist { get; set; }
         public List<SongModel> Songs { get; set; }

        public async Task OnGetAsync(int playlistId)
        {
            var playlist = await _playlistService.GetPlaylistByIdAsync(playlistId);
            if (playlist != null)
            {
               PlaylistName = playlist.Name;
               PlaylistId = playlist.Id;
               PictureUrl = playlist.PictureUrl;
               Songs = playlist.PlaylistSongs.Select(ps => ps.Song).ToList();
            }
            else
            {
               TempData["ErrorMessage"] = "Playlist is empty.";
            }
        }

        public async Task OnPostRemoveSongAsync(int playlistId, int songId)
        {
            await _playlistService.RemoveSongFromPlaylistAsync(playlistId, songId);
            TempData["SuccessMessage"] = "Song removed from playlist successfully.";
            await OnGetAsync(playlistId);
        }

        public async Task OnPostPlaySongAsync(int songId, int playlistId)
        {
            
         
            var playlist = await _playlistService.GetPlaylistByIdAsync(playlistId);

            var youtubeLink = await _songService.DisplaySongAsync(songId);
            if (!string.IsNullOrEmpty(youtubeLink))
            {
               YouTubeLink = youtubeLink;
               PlaylistName = playlist.Name;
               PlaylistId = playlist.Id;
               PictureUrl = playlist.PictureUrl;
               Songs = playlist.PlaylistSongs.Select(ps => ps.Song).ToList();

                  
               }
            else
            {
               TempData["ErrorMessage"] = "Song not found or YouTube link is missing.";
            }
        }

        public async Task<IActionResult> OnPostCloseIframeAsync()
         {
            YouTubeLink = null;
            return RedirectToPage(); 
         }

         public async Task<IActionResult> OnPostEditPlaylistAsync(int playlistId, string playlistName, string selectedPicture)
         {
            if (string.IsNullOrEmpty(playlistName) || string.IsNullOrEmpty(selectedPicture))
            {
               TempData["ErrorMessage"] = "Playlist name and picture are required.";
               return Page();
            }

            await _playlistService.UpdatePlaylistAsync(playlistId, playlistName, selectedPicture);
            TempData["SuccessMessage"] = "Playlist updated successfully.";
            return RedirectToPage(new { playlistId });
         }

         public async Task<IActionResult> OnPostDeletePlaylistAsync(int playlistId) 
         {
            await _playlistService.DeletePlaylistAsync(playlistId);
            TempData["SuccessMessage"] = "Playlist deleted successfully.";
            return RedirectToPage("/UserScreen");
         }

    }
}
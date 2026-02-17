namespace PresentationLayer.Pages
{
    using BusinessLayer.Services;
    using DataAccessLayer.Models;
   using Microsoft.AspNetCore.Mvc;
   using Microsoft.AspNetCore.Mvc.RazorPages;
   using Microsoft.Identity.Client;
   using System.Collections.Generic;
    using System.Threading.Tasks;

    public class UserScreenPageModel : BasePageModel
    {
        private readonly PlaylistService _playlistService;
        private readonly UserService _userService;
        public string ProfilePictureUrl { get; set; }
        public string PictureUrl { get; set; }
        public UserScreenPageModel(PlaylistService playlistService, UserService userService)
        {
            _userService = userService;
            _playlistService = playlistService;
        }

        public List<PlaylistModel> Playlists { get; set; } = new List<PlaylistModel>();

       
        public async Task OnGetAsync()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                RedirectToPage("/LogIn"); 
                return;
            }
            int accountId = userId.Value;
            ProfilePictureUrl = await _userService.GetProfilePictureUrlAsync(accountId);

            
            Playlists = await _playlistService.GetPlaylistsByUserIdAsync(accountId);
            
        }
        public async Task<IActionResult> OnPostCreatePlaylistAsync(string playlistName, string selectedPicture)
        {
            if (string.IsNullOrEmpty(playlistName))
            {
                TempData["ErrorMessage"] = "Playlist name cannot be empty.";
                return RedirectToPage();
            }
            if (playlistName.Length > 15)
            {
                TempData["ErrorMessage"] = "Playlist name cannot exceed 15 characters.";
                return RedirectToPage();
            }

            int? userId = HttpContext.Session.GetInt32("UserId");            
            int accountId = userId.Value;
            await _playlistService.CreatePlaylistAsync(playlistName, accountId, selectedPicture);


            TempData["SuccessMessage"] = "Playlist created successfully!";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSetProfilePictureAsync(string selectedAvatar)
        {
            if (string.IsNullOrEmpty(selectedAvatar))
            {
                TempData["ErrorMessage"] = "Please select an avatar.";
                return RedirectToPage();
            }

            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/LogIn");
            }

            int accountId = userId.Value;

            var user = await _userService.GetUserByIdAsync(accountId);

            user.ProfilePictureUrl = selectedAvatar;
            await _userService.UpdateUserProfilePictureAsync(accountId, selectedAvatar);

            TempData["SuccessMessage"] = "Profile picture updated successfully!";
            return RedirectToPage();
        }
    }
}
 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BusinessLayer.DTOs;
using BusinessLayer.Services;

namespace PresentationLayer.Pages
{
    
public class StatsPageModel : PageModel
    {
        private readonly ApiService _apiService;
        public List<LastFmTrackDto> TopTracks { get; set; } = new();
        public List<LastFmArtistDto> TopArtists { get; set; } = new();
        private readonly ILogger<StatsPageModel> _logger;

        public StatsPageModel(ILogger<StatsPageModel> logger, ApiService apiService)
        {
            _logger = logger;
            _apiService = apiService;
        }

        public void OnGet()
        {
            TopTracks = _apiService.GetTopTracksFromLastFmAsync().Result;
            if (TopTracks == null || !TopTracks.Any())
            {
                _logger.LogWarning("No top tracks found from Last.fm.");
            }
            else
            {
                _logger.LogInformation($"Retrieved {TopTracks.Count} top tracks from Last.fm.");
            }
            TopArtists = _apiService.GetTopArtistsFromLastFmAsync().Result;
            if (TopArtists == null || !TopArtists.Any())
            {
                _logger.LogWarning("No top artists found from Last.fm.");
            }
            else
            {
                _logger.LogInformation($"Retrieved {TopArtists.Count} top artists from Last.fm.");
            }
        }
    }
}


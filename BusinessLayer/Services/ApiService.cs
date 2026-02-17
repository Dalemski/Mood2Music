using Newtonsoft.Json.Linq; 
using Microsoft.Extensions.Configuration;
using DataAccessLayer.Models;
using BusinessLayer.Interfaces;
using BusinessLayer.DTOs;

namespace BusinessLayer.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _lastFmApiKey;
        private readonly string _youTubeApiKey;


        public ApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _lastFmApiKey = configuration["ApiKeys:LastFmApiKey"];
            _youTubeApiKey = configuration["ApiKeys:YouTubeApiKey"];
        }
        /// <summary>
        /// Fetches songs from Last.fm based on genre and mood.
        /// </summary>
        /// <param name="genre"></param>
        /// <param name="mood"></param>
        /// <returns></returns>
        public async Task<List<SongModel>> FetchSongsFromLastFmAsync(string genre, string mood)
        {
            if (genre == "Surprise Me")
            {
                genre = string.Empty;
            }
            var searchTag = !string.IsNullOrEmpty(mood) ? $"{mood} {genre}" : genre;

            var url = $"https://ws.audioscrobbler.com/2.0/?method=tag.gettoptracks&tag={searchTag}&limit=1000&api_key={_lastFmApiKey}&format=json";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            var tracks = json["tracks"]?["track"]?.ToList();
            var songList = new List<SongModel>();

            if (tracks != null && tracks.Any())
            {
                foreach (var track in tracks)
                {
                    var title = track["name"]?.ToString();
                    var artist = track["artist"]?["name"]?.ToString();

                    if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(artist))
                    {
                        songList.Add(new SongModel
                        {
                            SongName = title,
                            Artist = artist,
                            Genre = genre,
                            Mood = mood,
                            YouTubeLink = null
                        });
                    }
                }
            }

            return songList;
        }

        public async Task<string> FetchSongFromYouTubeAsync(string query)
        {
            var url = $"https://www.googleapis.com/youtube/v3/search?part=snippet&q={query}&key={_youTubeApiKey}";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            var videoId = json["items"]?.FirstOrDefault()?["id"]?["videoId"]?.ToString();
            return videoId;
        }
        /// <summary>
        /// Fetches similar songs from Last.fm based on a given song name and artist.
        /// </summary>
        /// <param name="songName"></param>
        /// <param name="artist"></param>
        /// <returns></returns>
        public async Task<List<SongModel>> GetSimilarSongsAsync(string songName, string artist)
        {
            var url = $"https://ws.audioscrobbler.com/2.0/?method=track.getsimilar&artist={artist}&track={songName}&api_key={_lastFmApiKey}&format=json";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            var similarTracks = json["similartracks"]?["track"]?.ToList();
            var similarSongs = new List<SongModel>();

            if (similarTracks != null && similarTracks.Any())
            {
                foreach (var track in similarTracks)
                {
                    var title = track["name"]?.ToString();
                    var trackArtist = track["artist"]?["name"]?.ToString();

                    if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(trackArtist))
                    {
                        similarSongs.Add(new SongModel
                        {
                            SongName = title,
                            Artist = trackArtist,
                            Genre = null,
                            Mood = null,
                            YouTubeLink = null
                        });
                    }
                }
            }

            return similarSongs;
        }

        public async Task<List<LastFmTrackDto>> GetTopTracksFromLastFmAsync()
        {
            var url = $"https://ws.audioscrobbler.com/2.0/?method=chart.gettoptracks&api_key={_lastFmApiKey}&format=json&limit=10";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            var tracks = json["tracks"]?["track"];
            var result = new List<LastFmTrackDto>();
            if (tracks != null)
            {
                foreach (var track in tracks)
                {
                    result.Add(new LastFmTrackDto
                    {
                        Name = track["name"]?.ToString(),
                        Artist = track["artist"]?["name"]?.ToString(),
                        Album = track["album"]?["title"]?.ToString(), // May be null
                        ImageUrl = track["image"]?.Last?["#text"]?.ToString(),
                        PlayCount = int.TryParse(track["playcount"]?.ToString(), out var pc) ? pc : 0,
                        Listeners = int.TryParse(track["listeners"]?.ToString(), out var ls) ? ls : 0,
                        Url = track["url"]?.ToString()
                    });
                }
            }
            return result;
        }
        
        public async Task<List<LastFmArtistDto>> GetTopArtistsFromLastFmAsync()
        {
            var url = $"https://ws.audioscrobbler.com/2.0/?method=chart.gettopartists&api_key={_lastFmApiKey}&format=json&limit=10";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);

            var artists = json["artists"]?["artist"];
            
            var result = new List<LastFmArtistDto>();
            if (artists != null)
            {
                foreach (var artist in artists)
                {
                    result.Add(new LastFmArtistDto
                    {
                        Name = artist["name"]?.ToString(),
                        Url = artist["url"]?.ToString(),
                        PlayCount = int.TryParse(artist["playcount"]?.ToString(), out var pc) ? pc : 0,
                        Listeners = int.TryParse(artist["listeners"]?.ToString(), out var ls) ? ls : 0,
                        ImageUrl = artist["image"]?.Last?["#text"]?.ToString()
                    });
                }
            }
            return result;
        }
   }
}
using BusinessLayer.Services;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Tests.BusinessLayer.Services
{
    public class SongServiceTests
    {
        private readonly Mock<SongRepository> _mockSongRepository;
        private readonly Mock<ApiService> _mockApiService;
        private readonly SongService _songService;

        public SongServiceTests()
        {
            _mockSongRepository = new Mock<SongRepository>(MockBehavior.Loose);
            _mockApiService = new Mock<ApiService>();
            _songService = new SongService(_mockApiService.Object, _mockSongRepository.Object);
        }

        [Fact]
        public async Task GetSongAsync_ShouldReturnYouTubeLink_WhenSongExistsInDatabase()
        {
            // Arrange
            var genre = "Pop";
            var mood = "Happy";
            var cachedSong = new SongModel { SongName = "Song A", Artist = "Artist A" };
            var dbSong = new SongModel { Id = 1, SongName = "Song A", Artist = "Artist A", YouTubeLink = "https://youtube.com/songA" };

            _mockApiService.Setup(api => api.FetchSongsFromLastFmAsync(genre, mood))
                .ReturnsAsync(new List<SongModel> { cachedSong });

            _mockSongRepository.Setup(repo => repo.GetSongFromDataBase(cachedSong.SongName, cachedSong.Artist))
                .ReturnsAsync(dbSong);

            // Act
            var result = await _songService.GetSongAsync(genre, mood);

            // Assert
            Assert.Equal(dbSong.YouTubeLink, result);
        }

        [Fact]
        public async Task GetSongAsync_ShouldFetchFromYouTube_WhenSongNotInDatabase()
        {
            // Arrange
            var genre = "Pop";
            var mood = "Happy";
            var cachedSong = new SongModel { SongName = "Song A", Artist = "Artist A" };
            var videoId = "12345";

            _mockApiService.Setup(api => api.FetchSongsFromLastFmAsync(genre, mood))
                .ReturnsAsync(new List<SongModel> { cachedSong });

            _mockSongRepository.Setup(repo => repo.GetSongFromDataBase(cachedSong.SongName, cachedSong.Artist))
                .ReturnsAsync((SongModel)null);

            _mockApiService.Setup(api => api.FetchSongFromYouTubeAsync($"{cachedSong.SongName} {cachedSong.Artist}"))
                .ReturnsAsync(videoId);

            // Act
            var result = await _songService.GetSongAsync(genre, mood);

            // Assert
            Assert.Equal($"https://www.youtube.com/embed/{videoId}", result);
        }

        [Fact]
        public async Task LikeSong_ShouldIncrementLikeCount()
        {
            // Arrange
            var songId = 1;
            var song = new SongModel { Id = songId, LikeCount = 5 };

            _mockSongRepository.Setup(repo => repo.GetSongById(songId))
                .ReturnsAsync(song);

            // Act
            var result = await _songService.LikeSong(songId);

            // Assert
            Assert.Equal(6, result);
            _mockSongRepository.Verify(repo => repo.SaveSongAsync(song), Times.Once);
        }

        [Fact]
        public async Task DislikeSong_ShouldDecrementLikeCount()
        {
            // Arrange
            var songId = 1;
            var song = new SongModel { Id = songId, LikeCount = 5 };

            _mockSongRepository.Setup(repo => repo.GetSongById(songId))
                .ReturnsAsync(song);

            // Act
            var result = await _songService.DislikeSong(songId);

            // Assert
            Assert.Equal(4, result);
            _mockSongRepository.Verify(repo => repo.SaveSongAsync(song), Times.Once);
        }

        [Fact]
        public async Task GetNextSongAsync_ShouldReturnNextSongYouTubeLink()
        {
            // Arrange
            var genre = "Pop";
            var mood = "Happy";
            var cachedSongs = new List<SongModel>
            {
                new SongModel { SongName = "Song A", Artist = "Artist A", YouTubeLink = "https://youtube.com/songA" },
                new SongModel { SongName = "Song B", Artist = "Artist B", YouTubeLink = "https://youtube.com/songB" }
            };

            _songService.CachedSongs = cachedSongs;
            _songService.CurrentSongIndex = 0;

            // Act
            var result = await _songService.GetNextSongAsync(genre, mood);

            // Assert
            Assert.Equal(cachedSongs[1].YouTubeLink, result);
        }
    }
}

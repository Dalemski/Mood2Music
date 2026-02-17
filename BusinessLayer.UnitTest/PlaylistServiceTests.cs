using BusinessLayer.Services;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Tests.BusinessLayer.Services
{
    public class PlaylistServiceTests
    {
        private readonly Mock<PlaylistRepository> _mockPlaylistRepository;
        private readonly PlaylistService _playlistService;

        public PlaylistServiceTests()
        {
            _mockPlaylistRepository = new Mock<PlaylistRepository>(MockBehavior.Loose);
            _playlistService = new PlaylistService(_mockPlaylistRepository.Object);
        }

        [Fact]
        public async Task CreatePlaylistAsync_ShouldReturnCreatedPlaylist()
        {
            // Arrange
            var userId = 1;
            var playlistName = "My Playlist";
            var pictureUrl = "https://example.com/playlist.png";
            var expectedPlaylist = new PlaylistModel
            {
                Id = 1,
                Name = playlistName,
                UserId = userId,
                PictureUrl = pictureUrl
            };

            _mockPlaylistRepository
                .Setup(repo => repo.CreatePlaylistAsync(playlistName, userId, pictureUrl))
                .ReturnsAsync(expectedPlaylist);

            // Act
            var result = await _playlistService.CreatePlaylistAsync(playlistName, userId, pictureUrl);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedPlaylist.Id, result.Id);
            Assert.Equal(expectedPlaylist.Name, result.Name);
            Assert.Equal(expectedPlaylist.UserId, result.UserId);
            Assert.Equal(expectedPlaylist.PictureUrl, result.PictureUrl);
        }

        [Fact]
        public async Task GetPlaylistsByUserIdAsync_ShouldReturnPlaylists()
        {
            // Arrange
            var userId = 1;
            var expectedPlaylists = new List<PlaylistModel>
            {
                new PlaylistModel { Id = 1, Name = "Playlist 1", UserId = userId },
                new PlaylistModel { Id = 2, Name = "Playlist 2", UserId = userId }
            };

            _mockPlaylistRepository
                .Setup(repo => repo.GetPlaylistsByUserIdAsync(userId))
                .ReturnsAsync(expectedPlaylists);

            // Act
            var result = await _playlistService.GetPlaylistsByUserIdAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal(expectedPlaylists, result);
        }

        [Fact]
        public async Task DeletePlaylistAsync_ShouldNotThrow_WhenPlaylistDoesNotExist()
        {
            // Arrange
            var playlistId = 999; // Non-existent playlist ID

            _mockPlaylistRepository
                .Setup(repo => repo.DeletePlaylistAsync(playlistId))
                .Returns(Task.CompletedTask);

            // Act
            var exception = await Record.ExceptionAsync(() => _playlistService.DeletePlaylistAsync(playlistId));

            // Assert
            Assert.Null(exception); 
            _mockPlaylistRepository.Verify(repo => repo.DeletePlaylistAsync(playlistId), Times.Once);
        }

        [Fact]
        public async Task AddSongToPlaylistAsync_ShouldCallRepositoryMethod()
        {
            // Arrange
            var playlistId = 1;
            var songId = 101;

            _mockPlaylistRepository
                .Setup(repo => repo.AddSongToPlaylistAsync(playlistId, songId))
                .Returns(Task.CompletedTask);

            // Act
            await _playlistService.AddSongToPlaylistAsync(playlistId, songId);

            // Assert
            _mockPlaylistRepository.Verify(repo => repo.AddSongToPlaylistAsync(playlistId, songId), Times.Once);
        }

        [Fact]
        public async Task IsSongInPlaylistAsync_ShouldReturnTrueIfSongExists()
        {
            // Arrange
            var playlistId = 1;
            var song = new SongModel { Id = 101, SongName = "Song A" };
            var playlist = new PlaylistModel
            {
                Id = playlistId,
                PlaylistSongs = new List<PlaylistSongModel>
                {
                    new PlaylistSongModel { PlaylistId = playlistId, SongId = song.Id, Song = song }
                }
            };

            _mockPlaylistRepository
                .Setup(repo => repo.GetPlaylistByIdAsync(playlistId))
                .ReturnsAsync(playlist);

            // Act
            var result = await _playlistService.IsSongInPlaylistAsync(song, playlistId);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsSongInPlaylistAsync_ShouldReturnFalse_WhenSongDoesNotExist()
        {
            // Arrange
            var playlistId = 1;
            var song = new SongModel { Id = 999, SongName = "Non-Existent Song" }; 
            var playlist = new PlaylistModel
            {
                Id = playlistId,
                PlaylistSongs = new List<PlaylistSongModel>() // No songs in the playlist
            };

            _mockPlaylistRepository
                .Setup(repo => repo.GetPlaylistByIdAsync(playlistId))
                .ReturnsAsync(playlist);

            // Act
            var result = await _playlistService.IsSongInPlaylistAsync(song, playlistId);

            // Assert
            Assert.False(result); 
        }
    }
}
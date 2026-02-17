    using DataAccessLayer.Models;
    using DataAccessLayer.Repositories;
      using BusinessLayer.Interfaces;

namespace BusinessLayer.Services
{
      public class PlaylistService : IPlaylistService
      {
            private readonly PlaylistRepository _playlistRepository;

            public PlaylistService(PlaylistRepository playlistRepository)
            {
                  _playlistRepository = playlistRepository;
            }

            public async Task<PlaylistModel> CreatePlaylistAsync(string name, int userId, string PictureUrl)
            {
                  return await _playlistRepository.CreatePlaylistAsync(name, userId, PictureUrl);
            }

            public async Task<List<PlaylistModel>> GetPlaylistsByUserIdAsync(int userId)
            {
                  var playlists = _playlistRepository.GetPlaylistsByUserIdAsync(userId);
                  if (playlists == null || !playlists.Result.Any())
                  {
                        return await _playlistRepository.GetPlaylistsByUserIdAsync(userId);
                  }
                  return playlists.Result;
            }


            public async Task DeletePlaylistAsync(int playlistId)
            {
                  await _playlistRepository.DeletePlaylistAsync(playlistId);
            }
            public async Task AddSongToPlaylistAsync(int playlistId, int songId)
            {
                  await _playlistRepository.AddSongToPlaylistAsync(playlistId, songId);
            }
            public async Task RemoveSongFromPlaylistAsync(int playlistId, int songId)
            {
                  await _playlistRepository.RemoveSongFromPlaylistAsync(playlistId, songId);
            }

            public async Task<List<PlaylistModel>> GetSongsFromPlaylistAsync(int playlistId)
            {
                  return await _playlistRepository.GetSongsFromPlaylistAsync(playlistId);
            }

            public async Task<PlaylistModel> GetPlaylistByIdAsync(int playlistId)
            {
                  var playlist = await _playlistRepository.GetPlaylistByIdAsync(playlistId);

                  return playlist;
            }

            public async Task<PlaylistModel> UpdatePlaylistAsync(int playlistId, string name, string pictureUrl)
            {
                  var playlist = await _playlistRepository.UpdatePlaylistAsync(playlistId, name, pictureUrl);
                  return playlist;
            }

            public async Task<bool> IsSongInPlaylistAsync(SongModel song, int playlistId)
            {
                  var playlist = await _playlistRepository.GetPlaylistByIdAsync(playlistId);
                  if (playlist != null)
                  {
                        return playlist.PlaylistSongs.Any(ps => ps.SongId == song.Id);
                  }
                  return false;
            }
      }
}
using MusicAPI.Interfaces;
using MusicAPI.Models;

namespace MusicAPI.Services
{
    public class SongService : ISongService
    {
        private readonly ISongRepository _songRepository;

        public SongService(ISongRepository songRepository)
        {
            _songRepository = songRepository;
        }

        public async Task<Song> CreateSongAsync(Song song)
        {
            return await _songRepository.AddSongAsync(song);
        }

        public async Task<IEnumerable<Song>> GetAllSongsAsync()
        {
            return await _songRepository.GetAllSongsAsync();
        }

        public async Task<Song?> GetSongByIdAsync(int songId)
        {
            return await _songRepository.GetSongByIdAsync(songId);
        }

        public async Task<Song> UpdateSongAsync(Song song)
        {
            return await _songRepository.UpdateSongAsync(song);
        }

        public async Task<bool> DeleteSongAsync(int songId)
        {
            return await _songRepository.DeleteSongAsync(songId);
        }
    }
}

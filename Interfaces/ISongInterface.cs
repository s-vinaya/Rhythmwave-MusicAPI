using MusicAPI.Models;

namespace MusicAPI.Interfaces
{
    public interface ISongRepository
    {
        Task<Song> AddSongAsync(Song song);
        Task<IEnumerable<Song>> GetAllSongsAsync();
        Task<Song?> GetSongByIdAsync(int songId);
        Task<Song> UpdateSongAsync(Song song);
        Task<bool> DeleteSongAsync(int songId);
    }

    public interface ISongService
    {
        Task<Song> CreateSongAsync(Song song);
        Task<IEnumerable<Song>> GetAllSongsAsync();
        Task<Song?> GetSongByIdAsync(int songId);
        Task<Song> UpdateSongAsync(Song song);
        Task<bool> DeleteSongAsync(int songId);
    }
}

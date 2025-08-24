using MusicAPI.Models;

namespace MusicAPI.Interfaces
{
    public interface IAlbumRepository
    {
        Task<Album> AddAlbumAsync(Album album);
        Task<IEnumerable<Album>> GetAllAlbumsAsync();
        Task<Album?> GetAlbumByIdAsync(int albumId);
        Task<Album> UpdateAlbumAsync(Album album);
        Task<bool> DeleteAlbumAsync(int albumId);
    }

    public interface IAlbumService
    {
        Task<Album> CreateAlbumAsync(Album album);
        Task<IEnumerable<Album>> GetAllAlbumsAsync();
        Task<Album?> GetAlbumByIdAsync(int albumId);
        Task<Album> UpdateAlbumAsync(Album album);
        Task<bool> DeleteAlbumAsync(int albumId);
    }
}

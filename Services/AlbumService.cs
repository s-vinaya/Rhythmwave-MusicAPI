using MusicAPI.Interfaces;
using MusicAPI.Models;

namespace MusicAPI.Services
{
    public class AlbumService : IAlbumService
    {
        private readonly IAlbumRepository _albumRepository;

        public AlbumService(IAlbumRepository albumRepository)
        {
            _albumRepository = albumRepository;
        }

        public async Task<Album> CreateAlbumAsync(Album album)
        {
            return await _albumRepository.AddAlbumAsync(album);
        }

        public async Task<IEnumerable<Album>> GetAllAlbumsAsync()
        {
            return await _albumRepository.GetAllAlbumsAsync();
        }

        public async Task<Album?> GetAlbumByIdAsync(int albumId)
        {
            return await _albumRepository.GetAlbumByIdAsync(albumId);
        }

        public async Task<Album> UpdateAlbumAsync(Album album)
        {
            return await _albumRepository.UpdateAlbumAsync(album);
        }

        public async Task<bool> DeleteAlbumAsync(int albumId)
        {
            return await _albumRepository.DeleteAlbumAsync(albumId);
        }
    }
}

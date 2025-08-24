using MusicAPI.Interfaces;
using MusicAPI.Models;

namespace MusicAPI.Services
{
    public class ArtistService : IArtistService
    {
        private readonly IArtistRepository _artistRepository;

        public ArtistService(IArtistRepository artistRepository)
        {
            _artistRepository = artistRepository;
        }

        public async Task<Artist> CreateArtistAsync(Artist artist)
        {
            return await _artistRepository.AddArtistAsync(artist);
        }

        public async Task<IEnumerable<Artist>> GetAllArtistsAsync()
        {
            return await _artistRepository.GetAllArtistsAsync();
        }

        public async Task<Artist?> GetArtistByIdAsync(int artistId)
        {
            return await _artistRepository.GetArtistByIdAsync(artistId);
        }

        public async Task<Artist> UpdateArtistAsync(Artist artist)
        {
            return await _artistRepository.UpdateArtistAsync(artist);
        }

        public async Task<bool> DeleteArtistAsync(int artistId)
        {
            return await _artistRepository.DeleteArtistAsync(artistId);
        }
    }
}

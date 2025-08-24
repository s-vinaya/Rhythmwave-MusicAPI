using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicAPI.DTOs;
using MusicAPI.Interfaces;
using MusicAPI.Models;

namespace MusicAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Require authentication for all endpoints
    public class ArtistsController : ControllerBase
    {
        private readonly IArtistService _artistService;

        public ArtistsController(IArtistService artistService)
        {
            _artistService = artistService;
        }

        // Create a new artist (Admin only)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateArtist([FromBody] ArtistDto artistDto)
        {
            var artist = new Artist
            {
                Name = artistDto.Name,
                Genre = artistDto.Genre,
                Country = artistDto.Country
            };

            var newArtist = await _artistService.CreateArtistAsync(artist);
            return Ok(newArtist);
        }

        // Get all artists (Authorized Users)
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAllArtists()
        {
            var artists = await _artistService.GetAllArtistsAsync();
            return Ok(artists);
        }

        // Get artist by ID (Authorized Users)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetArtistById(int id)
        {
            var artist = await _artistService.GetArtistByIdAsync(id);
            if (artist == null) return NotFound();
            return Ok(artist);
        }

        // Update artist (Admin only)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateArtist(int id, [FromBody] ArtistDto artistDto)
        {
            var artist = await _artistService.GetArtistByIdAsync(id);
            if (artist == null) return NotFound();

            artist.Name = artistDto.Name;
            artist.Genre = artistDto.Genre;
            artist.Country = artistDto.Country;

            var updatedArtist = await _artistService.UpdateArtistAsync(artist);
            return Ok(updatedArtist);
        }

        // Delete artist (Admin only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteArtist(int id)
        {
            var deleted = await _artistService.DeleteArtistAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = "Artist deleted successfully" });
        }

        // Extra Features

        [HttpGet("search")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> SearchArtists([FromQuery] string name)
        {
            var artists = await _artistService.GetAllArtistsAsync();
            var result = artists
                .Where(a => a.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!result.Any()) return NotFound(new { message = "No artists found matching the search" });
            return Ok(result);
        }

        [HttpGet("filter")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> FilterArtists([FromQuery] string? genre, [FromQuery] string? country)
        {
            // Validate that at least one filter is provided
            if (string.IsNullOrEmpty(genre) && string.IsNullOrEmpty(country))
                return BadRequest("At least one filter (genre or country) must be provided.");

            // Fetch all artists
            var artists = await _artistService.GetAllArtistsAsync();

            // Apply filters if provided
            if (!string.IsNullOrEmpty(genre))
                artists = artists.Where(a => a.Genre != null && a.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(country))
                artists = artists.Where(a => a.Country != null && a.Country.Equals(country, StringComparison.OrdinalIgnoreCase));

            // Check if any artist matches the filter
            if (!artists.Any())
                return NotFound("No artists found matching the given filter.");

            return Ok(artists);
        }

        [HttpGet("sort")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> SortArtists([FromQuery] string? sortBy, [FromQuery] bool descending = false)
        {
            // Validate sortBy: must not be empty and cannot contain numbers
            if (string.IsNullOrWhiteSpace(sortBy) || sortBy.Any(char.IsDigit))
                return BadRequest("Invalid sort field. Please provide a valid field (name, genre, or country) without numbers.");

            var artists = await _artistService.GetAllArtistsAsync();
            IEnumerable<Artist> sorted;

            // Sort based on valid fields
            switch (sortBy.ToLower())
            {
                case "genre":
                    sorted = descending ? artists.OrderByDescending(a => a.Genre) : artists.OrderBy(a => a.Genre);
                    break;
                case "country":
                    sorted = descending ? artists.OrderByDescending(a => a.Country) : artists.OrderBy(a => a.Country);
                    break;
                case "name":
                    sorted = descending ? artists.OrderByDescending(a => a.Name) : artists.OrderBy(a => a.Name);
                    break;
                default:
                    return BadRequest("Invalid sort field. Allowed values: name, genre, country.");
            }

            // Check if any artist exists
            if (!sorted.Any())
                return NotFound("No artists available to sort.");

            return Ok(sorted);
        }
    }
}

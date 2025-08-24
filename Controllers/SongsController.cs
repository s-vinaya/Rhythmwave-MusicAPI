using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicAPI.DTOs;
using MusicAPI.Interfaces;
using MusicAPI.Models;

namespace MusicAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] //  Requires valid JWT token
    public class SongsController : ControllerBase
    {
        private readonly ISongService _songService;

        public SongsController(ISongService songService)
        {
            _songService = songService;
        }

      
        [HttpPost]
        [Authorize(Roles = "Admin")] //  Only User or Admin can create
        public async Task<IActionResult> CreateSong([FromBody] SongDto songDto)
        {
            var song = new Song
            {
                Title = songDto.Title,
                Duration = songDto.Duration,
                Language = songDto.Language,
                TrackNumber = songDto.TrackNumber,
                AlbumId = songDto.AlbumId
            };

            var newSong = await _songService.CreateSongAsync(song);
            return Ok(newSong);
        }

        [HttpGet]
        [AllowAnonymous] //  Anyone can view songs
        public async Task<IActionResult> GetAllSongs()
        {
            var songs = await _songService.GetAllSongsAsync();
            return Ok(songs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSongById(int id)
        {
            var song = await _songService.GetSongByIdAsync(id);
            if (song == null) return NotFound();
            return Ok(song);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateSong(int id, [FromBody] SongDto songDto)
        {
            var song = await _songService.GetSongByIdAsync(id);
            if (song == null) return NotFound();

            song.Title = songDto.Title;
            song.Duration = songDto.Duration;
            song.Language = songDto.Language;
            song.TrackNumber = songDto.TrackNumber;
            song.AlbumId = songDto.AlbumId;

            var updatedSong = await _songService.UpdateSongAsync(song);
            return Ok(updatedSong);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] //  Only Admin can delete
        public async Task<IActionResult> DeleteSong(int id)
        {
            var deleted = await _songService.DeleteSongAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = "Song deleted successfully" });
        }

        // ---------------- Extra Features ----------------

        //  Search by Title or Language
        [HttpGet("search")]
        public async Task<IActionResult> SearchSongs([FromQuery] string? title, [FromQuery] string? language)
        {
            if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(language))
            {
                return BadRequest("Please provide at least a title or language to search.");
            }

            var songs = await _songService.GetAllSongsAsync();

            if (!string.IsNullOrEmpty(title))
                songs = songs.Where(s => s.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(language))
                songs = songs.Where(s => s.Language.Equals(language, StringComparison.OrdinalIgnoreCase));

            if (!songs.Any())
                return NotFound("No songs found matching the criteria.");

            return Ok(songs);
        }

        //  Count songs (total, by album, by language)
        [HttpGet("count")]
        public async Task<IActionResult> CountSongs([FromQuery] int? albumId, [FromQuery] string? language)
        {
            if (!albumId.HasValue && string.IsNullOrWhiteSpace(language))
            {
                return BadRequest("Please provide albumId or language to count songs.");
            }

            var songs = await _songService.GetAllSongsAsync();

            if (albumId.HasValue)
                songs = songs.Where(s => s.AlbumId == albumId.Value);

            if (!string.IsNullOrEmpty(language))
                songs = songs.Where(s => s.Language.Equals(language, StringComparison.OrdinalIgnoreCase));

            return Ok(new { count = songs.Count() });
        }
        //  Get Top N longest songs
        [HttpGet("top-longest")]
        public async Task<IActionResult> GetTopLongestSongs([FromQuery] int n = 5)
        {
            if (n <= 0)
                return BadRequest("The number of songs must be greater than 0.");

            var songs = await _songService.GetAllSongsAsync();
            var top = songs.OrderByDescending(s => s.Duration).Take(n);

            if (!top.Any())
                return NotFound("No songs available.");

            return Ok(top);
        }

        //  Random song suggestion (Shuffle Play)
        [HttpGet("random")]
        public async Task<IActionResult> GetRandomSong()
        {
            var songs = (await _songService.GetAllSongsAsync()).ToList();
            if (!songs.Any()) return NotFound("No songs available");

            var random = new Random();
            var song = songs[random.Next(songs.Count)];
            return Ok(song);
        }
    }
}

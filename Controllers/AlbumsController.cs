using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicAPI.DTOs;
using MusicAPI.Interfaces;
using MusicAPI.Models;

namespace MusicAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] //  Require JWT for all endpoints
    public class AlbumsController : ControllerBase
    {
        private readonly IAlbumService _albumService;

        public AlbumsController(IAlbumService albumService)
        {
            _albumService = albumService;
        }

        //  Create Album (Only User or Admin can create)
        [HttpPost]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> CreateAlbum([FromBody] AlbumDto albumDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var album = new Album
            {
                Title = albumDto.Title,
                ReleaseDate = albumDto.ReleaseDate,
                Genre = albumDto.Genre, // mapping Label -> Genre
                ArtistId = albumDto.ArtistId
            };

            var newAlbum = await _albumService.CreateAlbumAsync(album);
            return Ok(newAlbum);
        }

        //  Get all albums (Admin only)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllAlbums()
        {
            var albums = await _albumService.GetAllAlbumsAsync();
            return Ok(albums);
        }

        //  Get album by Id (Anyone can view)
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAlbumById(int id)
        {
            var album = await _albumService.GetAlbumByIdAsync(id);
            if (album == null) return NotFound();
            return Ok(album);
        }

        //  Update album (User or Admin can update)
        [HttpPut("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> UpdateAlbum(int id, [FromBody] AlbumDto albumDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var album = await _albumService.GetAlbumByIdAsync(id);
            if (album == null) return NotFound();

            album.Title = albumDto.Title;
            album.ReleaseDate = albumDto.ReleaseDate;
            album.Genre = albumDto.Genre; 
            album.ArtistId = albumDto.ArtistId;

            var updatedAlbum = await _albumService.UpdateAlbumAsync(album);
            return Ok(updatedAlbum);
        }

        //  Delete album (Only Admin)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAlbum(int id)
        {
            var deleted = await _albumService.DeleteAlbumAsync(id);
            if (!deleted) return NotFound();
            return Ok(new { message = "Album deleted successfully" });
        }
    }
}

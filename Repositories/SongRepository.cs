using Microsoft.EntityFrameworkCore;
using MusicAPI.Data;
using MusicAPI.Interfaces;
using MusicAPI.Models;

namespace MusicAPI.Repositories
{
    public class SongRepository : ISongRepository
    {
        private readonly MusicContext _context;

        public SongRepository(MusicContext context)
        {
            _context = context;
        }

        public async Task<Song> AddSongAsync(Song song)
        {
            _context.Songs.Add(song);
            await _context.SaveChangesAsync();
            return song;
        }

        public async Task<IEnumerable<Song>> GetAllSongsAsync()
        {
            return await _context.Songs.Include(s => s.Album).ToListAsync();
        }

        public async Task<Song?> GetSongByIdAsync(int songId)
        {
            return await _context.Songs
                                 .Include(s => s.Album)
                                 .FirstOrDefaultAsync(s => s.SongId == songId);
        }

        public async Task<Song> UpdateSongAsync(Song song)
        {
            _context.Songs.Update(song);
            await _context.SaveChangesAsync();
            return song;
        }

        public async Task<bool> DeleteSongAsync(int songId)
        {
            var song = await _context.Songs.FindAsync(songId);
            if (song != null)
            {
                _context.Songs.Remove(song);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}

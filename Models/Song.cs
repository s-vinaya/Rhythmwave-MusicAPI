using System.ComponentModel.DataAnnotations;

namespace MusicAPI.Models
{
    public class Song
    {
        [Key]
        public int SongId { get; set; }
        public string Title { get; set; }
        public TimeSpan? Duration { get; set; }
        public string Language { get; set; }
        public int TrackNumber { get; set; }

        // Foreign Key
        public int? AlbumId { get; set; }
        public Album ? Album { get; set; }

        // Navigation
        public ICollection<Review>? Reviews { get; set; }
    }

}

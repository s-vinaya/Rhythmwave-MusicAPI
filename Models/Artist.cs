using System.ComponentModel.DataAnnotations;

namespace MusicAPI.Models
{
    public class Artist
    {
        [Key]
        public int ArtistId { get; set; }
        public string Name { get; set; }
        public string Genre { get; set; }
        public string Country { get; set; }

        // Foreign Key
        public int UserId { get; set; }
        public User? User { get; set; }

        // Navigation
        public ICollection<Album>? Albums { get; set; }
    }

}

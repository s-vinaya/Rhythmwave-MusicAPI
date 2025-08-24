using System.ComponentModel.DataAnnotations;

namespace MusicAPI.Models
{
    public class Album
    {
        [Key]
        public int AlbumId { get; set; }
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Genre { get; set; }
   

        // Foreign Key
        public int ArtistId { get; set; }
        public Artist? Artist { get; set; }

        // Navigation
        public ICollection<Song>? Songs { get; set; }
    }

}

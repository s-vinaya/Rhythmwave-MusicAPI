namespace MusicAPI.DTOs
{
    public class AlbumDto
    {
        public string Title { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Genre { get; set; }

        // Foreign key reference
        public int ArtistId { get; set; }
    }
}

namespace MusicAPI.DTOs
{
    public class SongDto
    {
        public string Title { get; set; }
        public TimeSpan Duration { get; set; }
        public string Language { get; set; }
        public int TrackNumber { get; set; }

        // Foreign key reference
        public int AlbumId { get; set; }
    }
}

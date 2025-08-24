namespace MusicAPI.DTOs
{
    public class ReviewDto
    {
        public string Content { get; set; }
        public int Rating { get; set; }

        // Foreign key references
        public int UserId { get; set; }
        public int SongId { get; set; }
    }
}

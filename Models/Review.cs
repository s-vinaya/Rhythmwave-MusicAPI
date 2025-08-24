using System.ComponentModel.DataAnnotations;

namespace MusicAPI.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }
        public int? Rating { get; set; } // 1–5
        public string? Comment { get; set; }
        public DateTime? ReviewDate { get; set; }
        public bool? IsVerified { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public User? User { get; set; }

        public int SongId { get; set; }
        public Song? Song { get; set; }
    }

}

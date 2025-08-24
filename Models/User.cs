using System.ComponentModel.DataAnnotations;

namespace MusicAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime ?JoinDate { get; set; }
        public string Role { get; set; } = "User";


        // Navigation
        public ICollection<Artist> ?Artists { get; set; }
        public ICollection<Review> ?Reviews { get; set; }
    }
}

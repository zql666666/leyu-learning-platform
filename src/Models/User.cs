using System.ComponentModel.DataAnnotations.Schema;

namespace LearnWebsiteHUNNU2024TX.Models
{
    public class User
    {
        public int Id { get; set; }

        [Column("username")]
        public string? Username { get; set; }

        [Column("password")]
        public string? Password { get; set; }

        [Column("avatar_url")]
        public string? AvatarUrl { get; set; }
    }
}

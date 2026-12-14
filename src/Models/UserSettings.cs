using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnWebsiteHUNNU2024TX.Models
{
    [Table("user_settings")]
    public class UserSettings
    {
        [Key]
        public int Id { get; set; }
        [Column("Username")]
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;
        [Column("MusicPath")]
        [Required]
        [MaxLength(255)]
        public string MusicPath { get; set; } = "/music/2.mp3";

        [Column("NightMode")]
        public int NightMode { get; set; } = 0;

        [Column("ReminderSwitch")]
        public int ReminderSwitch { get; set; } = 0;
        [Column("ReminderTime")]
        public TimeSpan ReminderTime { get; set; } = new TimeSpan(22, 0, 0);

        [Column("QuestionOrder")]
        public int QuestionOrder { get; set; } = 1;
        [Column("navBarConfig")]
        public string NavBarConfig { get; set; } = "11111111";
    }
}
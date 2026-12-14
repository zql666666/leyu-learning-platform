using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnWebsiteHUNNU2024TX.Models
{
    [Table("study_daily_temp")]
    public class StudyDailyTemp
    {
        [Column("username")]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Column("date")]
        public DateTime Date { get; set; }

        [Column("study_minutes")]
        public int StudyMinutes { get; set; } = 0;

        [Column("question_count")]
        public int QuestionCount { get; set; } = 0;

        [Column("last_login_time")]
        public DateTime LastLoginTime { get; set; } = DateTime.Now;
        public int UserId { get; set; }
    }
}
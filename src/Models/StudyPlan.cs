using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnWebsiteHUNNU2024TX.Models
{
    [Table("study_plan")]
    public class StudyPlan
    {
        [Key]
        public int Id { get; set; }

        [Column("username")]
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Column("daily_study_minutes")]
        [Required]
        public int DailyStudyMinutes { get; set; } = 60;

        [Column("daily_question_count")]
        [Required]
        public int DailyQuestionCount { get; set; } = 20;

        [Column("create_time")]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        [Column("update_time")]
        public DateTime UpdateTime { get; set; } = DateTime.Now;
        public int UserId { get; set; }
    }
}
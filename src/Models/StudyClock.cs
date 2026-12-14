using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnWebsiteHUNNU2024TX.Models
{
    [Table("study_clock")]
    public class StudyClock
    {
        [Key]
        public int Id { get; set; }

        [Column("username")]
        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Column("clock_date")]
        [Required]
        public DateTime ClockDate { get; set; } = DateTime.Now.Date;

        [Column("actual_study_minutes")]
        public int ActualStudyMinutes { get; set; } = 0;

        [Column("actual_question_count")]
        public int ActualQuestionCount { get; set; } = 0;

        [Column("is_completed")]
        public int IsCompleted { get; set; } = 0;

        [Column("clock_time")]
        public DateTime ClockTime { get; set; } = DateTime.Now;
        public int UserId { get; set; }
    }
}
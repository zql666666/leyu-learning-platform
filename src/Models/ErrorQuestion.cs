using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LearnWebsiteHUNNU2024TX.Models
{
    [Table("question_error")]
    public class ErrorQuestion
    {
        [Key]
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public string Analysis { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string AudioPath { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
        public int UserId { get; set; }
    }
}
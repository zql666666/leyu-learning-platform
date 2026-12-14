using System.ComponentModel.DataAnnotations.Schema;
namespace LearnWebsiteHUNNU2024TX.Models
{
    public class Question
    {
        public int Id { get; set; }
        [Column(TypeName = "longtext")]
        public string Title { get; set; } = string.Empty;
        [Column(TypeName = "longtext")]
        public string Answer { get; set; } = string.Empty;
        [Column(TypeName = "longtext")]
        public string Analysis { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;   
        public string Category { get; set; } = string.Empty;
        public string? ImagePath { get; set; }
        public string? AudioPath { get; set; }
        public string? Username { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations;

namespace LearnWebsiteHUNNU2024TX.Models
{
    public class QuestionStatistic
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Category { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectCount { get; set; }
        public int WrongCount { get; set; }
        public DateTime UpdateTime { get; set; }
        public DateTime Date { get; set; }
    }
}
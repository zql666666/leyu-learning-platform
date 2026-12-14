using System;

namespace LearnWebsiteHUNNU2024TX.Models
{
    public class CommunityPost
    {
        public int Id { get; set; }
        public int Type { get; set; }        
        public string? Title { get; set; }  
        public string Content { get; set; } = "";
        public string Author { get; set; } = "";
        public DateTime PublishTime { get; set; }
        public int LikeCount { get; set; }
    }
}
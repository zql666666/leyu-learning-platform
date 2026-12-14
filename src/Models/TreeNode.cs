using System.Collections.Generic;

namespace LearnWebsiteHUNNU2024TX.Models
{
    public class TreeNode
    {
        public TreeNode()
        {
            Children = new Dictionary<string, TreeNode>();
            Questions = new List<Question>();
            Name = string.Empty;
        }
        public string Name { get; set; } = string.Empty;
        public Dictionary<string, TreeNode> Children { get; set; } = new Dictionary<string, TreeNode>();
        public List<Question> Questions { get; set; } = new List<Question>();
    }
}
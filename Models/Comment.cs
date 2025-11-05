using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public string Text { get; set; }
        //one comment is given by one user only
        public int CreatedBy { get; set; }
        public User User { get; set; }
        //one comment has one task
        public int TaskId { get; set; }
        public TaskItem Task { get; set; }
    }
}
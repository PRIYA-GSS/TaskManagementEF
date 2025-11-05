
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace TaskManagementSystem.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime DueDate { get; set; }

        [Required]
        public string Status { get; set; }
        //one task is given to one user
        public int AssignedTo { get; set; }
        public User User { get; set; }
        //one task has multiple comments
        public ICollection<Comment> Comments { get; set; }
    }
}

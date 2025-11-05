using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace TaskManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
        // one user can have multiple tasks
        public ICollection<TaskItem> Tasks { get; set; }//to fit any data structure interface is used
        public ICollection<Comment> Comments{ get; set; }//one user can give multiple comments

    }
}
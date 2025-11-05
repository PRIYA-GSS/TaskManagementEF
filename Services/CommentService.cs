using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Services
{
    public class CommentService
    {
        private readonly AppDbContext _context;

        public CommentService()
        {
            _context = new AppDbContext();
        }

        // Create
        public void AddComment(string text, int createdBy, int taskId)
        {
            var comment = new Comment
            {
                Text = text,
                CreatedBy = createdBy,
                TaskId = taskId
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();
        }

        // Read
        public List<Comment> GetCommentsForTask(int taskId)
        {
            return _context.Comments
                .Where(c => c.TaskId == taskId)
                .Include(c => c.User)
                .ToList();
        }

        // Update
        public void UpdateCommentText(int commentId, string newText)
        {
            var comment = _context.Comments.Find(commentId);
            if (comment != null)
            {
                comment.Text = newText;
                _context.Entry(comment).State = EntityState.Modified;
                _context.SaveChanges();
            }
        }

        // Delete
        public void DeleteComment(int commentId)
        {
            var comment = _context.Comments.Find(commentId);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                _context.SaveChanges();
            }
        }
    }
}
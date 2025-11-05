
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Services
{
    public class TaskService
    {
        public readonly AppDbContext _context;
        public TaskService()
        {
            _context = new AppDbContext();
        }
        // create
        public void AddTask(string title, string description, DateTime dueDate, string status, int assignedTo)
        {
            var task = new TaskItem
            {
                Title = title,
                Description = description,
                DueDate = dueDate,
                Status = status,
                AssignedTo = assignedTo
            };
            _context.Tasks.Add(task);
            _context.SaveChanges();
        }
        //Read
        public List<TaskItem> GetAllTasks()
        {
            return _context.Tasks.Include(t => t.User).Include(t => t.Comments).ToList();//load related user and comments

        }
        //Update
        public void UpdateTaskStatus(string newStatus, int taskId)
        {
            var task = _context.Tasks.Find(taskId);
            if (task != null)
            {
                task.Status = newStatus;
                _context.Entry(task).State = EntityState.Modified;
                _context.SaveChanges();
            }
        }
        //Delete
        public void DeleteTask(int taskId)
        {
            var task = _context.Tasks.Find(taskId);
            if(task!=null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
            }
        }
    }
}
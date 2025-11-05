
using System;
using System.Collections.Generic;
using System.Linq;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;
using Microsoft.EntityFrameworkCore;


namespace TaskManagementSystem.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        public UserService()
        {
            _context = new AppDbContext();
        }
        //create
        public void AddUser(string name, string email)
        {
            var user = new User { Name = name, Email = email };
            _context.Users.Add(user);
            _context.SaveChanges();
        }
        //Read
        public List<User> GetAllUsers()
        {
            return _context.Users.Include(u => u.Tasks).ToList();
        }
        //Update
        public void UpdateUserEmail(int userId, string newEmail)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.Email = newEmail;
                _context.Entry(user).State = EntityState.Modified;
                _context.SaveChanges();
            }
        }
        //Delete
        public void DeleteUser(int userId)
        {
            var user = _context.Users.Find(userId);
            if(user!=null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
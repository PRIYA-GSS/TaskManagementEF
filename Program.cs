using System;
using System.Linq;
using TaskManagementSystem.Data;
using TaskManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main(string[] args)
    {
        var context = new AppDbContext();
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== Task Management System ===");
            Console.WriteLine("1. Add User");
            Console.WriteLine("2. Add Task to User");
            Console.WriteLine("3. Add Comment to Task");
            Console.WriteLine("4. View All Users");
            Console.WriteLine("5. View All Tasks");
            Console.WriteLine("6. View Comments for a Task");
            Console.WriteLine("7. Update User Email");
            Console.WriteLine("8. Update Task Status");
            Console.WriteLine("9. Update Comment Text");
            Console.WriteLine("10. Delete User");
            Console.WriteLine("11. Delete Task");
            Console.WriteLine("12. Delete Comment");
            Console.WriteLine("13. Search Users by Name or Email");
            Console.WriteLine("14. Filter Tasks by Status");
            Console.WriteLine("15. Serach by Tasks or description");
            Console.WriteLine("16. Exit");
            Console.Write("Choose an option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter name: ");
                    var name = Console.ReadLine();
                    Console.Write("Enter email: ");
                    var email = Console.ReadLine();
                    context.Users.Add(new User { Name = name, Email = email });
                    context.SaveChanges();
                    break;

                case "2":
                    Console.Write("Enter user ID to assign task to: ");
                    var userId = int.Parse(Console.ReadLine());
                    var user = context.Users.Find(userId);
                    if (user != null)
                    {
                        Console.Write("Enter task title: ");
                        var title = Console.ReadLine();
                        Console.Write("Enter description: ");
                        var desc = Console.ReadLine();
                        Console.Write("Enter due date (yyyy-mm-dd): ");
                        var dueDate = DateTime.Parse(Console.ReadLine());
                        Console.Write("Enter status: ");
                        var status = Console.ReadLine();

                        var task = new TaskItem
                        {
                            Title = title,
                            Description = desc,
                            DueDate = dueDate,
                            Status = status,
                            User = user
                        };
                        context.Tasks.Add(task);
                        context.SaveChanges();
                    }
                    break;

                case "3":
                    Console.Write("Enter task ID to comment on: ");
                    var taskId = int.Parse(Console.ReadLine());
                    var taskItem = context.Tasks.Find(taskId);
                    Console.Write("Enter user ID (comment creator): ");
                    var creatorId = int.Parse(Console.ReadLine());
                    var creator = context.Users.Find(creatorId);
                    if (taskItem != null && creator != null)
                    {
                        Console.Write("Enter comment text: ");
                        var text = Console.ReadLine();
                        var comment = new Comment
                        {
                            Text = text,
                            Task = taskItem,
                            User = creator
                        };
                        context.Comments.Add(comment);
                        context.SaveChanges();
                    }
                    break;

                case "4":
                    var users = context.Users.Include(u => u.Tasks).Include(u => u.Comments).ToList();
                    foreach (var u in users)
                        Console.WriteLine($"ID: {u.Id}, Name: {u.Name}, Email: {u.Email}, Tasks: {u.Tasks.Count}, Comments: {u.Comments.Count}");
                    break;

                case "5":
                    var tasks = context.Tasks.Include(t => t.User).Include(t => t.Comments).ToList();
                    foreach (var t in tasks)
                        Console.WriteLine($"ID: {t.Id}, Title: {t.Title}, Status: {t.Status}, Assigned to: {t.User?.Name}, Comments: {t.Comments.Count}");
                    break;

                case "6":
                    Console.Write("Enter task ID: ");
                    var tid = int.Parse(Console.ReadLine());
                    var comments = context.Comments
                        .Where(c => c.TaskId == tid)
                        .Include(c => c.User)
                        .ToList();
                    foreach (var c in comments)
                        Console.WriteLine($"ID: {c.Id}, Text: {c.Text}, By: {c.User?.Name}");
                    break;

                case "7":
                    Console.Write("Enter user ID: ");
                    var uid = int.Parse(Console.ReadLine());
                    var updateUser = context.Users.Find(uid);
                    if (updateUser != null)
                    {
                        Console.Write("Enter new email: ");
                        updateUser.Email = Console.ReadLine();
                        context.Entry(updateUser).State = EntityState.Modified;
                        context.SaveChanges();
                    }
                    break;

                case "8":
                    Console.Write("Enter task ID: ");
                    var updateTid = int.Parse(Console.ReadLine());
                    var updateTask = context.Tasks.Find(updateTid);
                    if (updateTask != null)
                    {
                        Console.Write("Enter new status: ");
                        updateTask.Status = Console.ReadLine();
                        context.Entry(updateTask).State = EntityState.Modified;
                        context.SaveChanges();
                    }
                    break;

                case "9":
                    Console.Write("Enter comment ID: ");
                    var cid = int.Parse(Console.ReadLine());
                    var updateComment = context.Comments.Find(cid);
                    if (updateComment != null)
                    {
                        Console.Write("Enter new text: ");
                        updateComment.Text = Console.ReadLine();
                        context.Entry(updateComment).State = EntityState.Modified;
                        context.SaveChanges();
                    }
                    break;

                case "10":
                    Console.Write("Enter user ID to delete: ");
                    var delUid = int.Parse(Console.ReadLine());
                    var delUser = context.Users.Find(delUid);
                    if (delUser != null)
                    {
                        context.Users.Remove(delUser);
                        context.SaveChanges();
                    }
                    break;

                case "11":
                    Console.Write("Enter task ID to delete: ");
                    var delTid = int.Parse(Console.ReadLine());
                    var delTask = context.Tasks.Find(delTid);
                    if (delTask != null)
                    {
                        context.Tasks.Remove(delTask);
                        context.SaveChanges();
                    }
                    break;

                case "12":
                    Console.Write("Enter comment ID to delete: ");
                    var delCid = int.Parse(Console.ReadLine());
                    var delComment = context.Comments.Find(delCid);
                    if (delComment != null)
                    {
                        context.Comments.Remove(delComment);
                        context.SaveChanges();
                    }
                    break;
                case "13":
                    Console.Write("Enter name or email to search: ");
                    var keyword = Console.ReadLine();
                    var matchedUsers = context.Users
                        .Where(u => u.Name.Contains(keyword) || u.Email.Contains(keyword))
                        .ToList();
                    foreach (var u in matchedUsers)
                        Console.WriteLine($"ID: {u.Id}, Name: {u.Name}, Email: {u.Email}");
                    break;
                case "14":
                    Console.Write("Enter status to filter tasks (e.g., Pending, Completed): ");
                    var statusFilter = Console.ReadLine();
                    var filteredTasks = context.Tasks
                        .Include(t => t.User)
                        .Where(t => t.Status == statusFilter)
                        .ToList();
                    foreach (var t in filteredTasks)
                        Console.WriteLine($"ID: {t.Id}, Title: {t.Title}, Status: {t.Status}, Assigned to: {t.User?.Name}");
                    break;
                case "15":
                    Console.Write("Enter keyword to search in task title or description: ");
                    var taskKeyword = Console.ReadLine();
                    var matchedTasks = context.Tasks
                        .Include(t => t.User)
                        .Where(t => t.Title.Contains(taskKeyword) || t.Description.Contains(taskKeyword))
                        .ToList();
                    foreach (var t in matchedTasks)
                        Console.WriteLine($"ID: {t.Id}, Title: {t.Title}, Description: {t.Description}, Assigned to: {t.User?.Name}");
                    break;

                case "16":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }

        Console.WriteLine("Exiting Task Management System...");
    }
}


// If services need to be used
// using System;
// using TaskManagementSystem.Services;

// class Program
// {
//     static void Main(string[] args)
//     {
//         var userService = new UserService();
//         var taskService = new TaskService();
//         var commentService = new CommentService();

//         bool running = true;

//         while (running)
//         {
//             Console.WriteLine("\n=== Task Management System ===");
//             Console.WriteLine("1. Add User");
//             Console.WriteLine("2. Add Task");
//             Console.WriteLine("3. Add Comment");
//             Console.WriteLine("4. View All Users");
//             Console.WriteLine("5. View All Tasks");
//             Console.WriteLine("6. View Comments for a Task");
//             Console.WriteLine("7. Update User Email");
//             Console.WriteLine("8. Update Task Status");
//             Console.WriteLine("9. Update Comment Text");
//             Console.WriteLine("10. Delete User");
//             Console.WriteLine("11. Delete Task");
//             Console.WriteLine("12. Delete Comment");
//             Console.WriteLine("13. Exit");
//             Console.Write("Choose an option: ");

//             var choice = Console.ReadLine();

//             switch (choice)
//             {
//                 case "1":
//                     Console.Write("Enter name: ");
//                     var name = Console.ReadLine();
//                     Console.Write("Enter email: ");
//                     var email = Console.ReadLine();
//                     userService.AddUser(name, email);
//                     break;

//                 case "2":
//                     Console.Write("Enter title: ");
//                     var title = Console.ReadLine();
//                     Console.Write("Enter description: ");
//                     var desc = Console.ReadLine();
//                     Console.Write("Enter due date (yyyy-mm-dd): ");
//                     var dueDate = DateTime.Parse(Console.ReadLine());
//                     Console.Write("Enter status: ");
//                     var status = Console.ReadLine();
//                     Console.Write("Enter user ID to assign: ");
//                     var assignedTo = int.Parse(Console.ReadLine());
//                     taskService.AddTask(title, desc, dueDate, status, assignedTo);
//                     break;

//                 case "3":
//                     Console.Write("Enter comment text: ");
//                     var text = Console.ReadLine();
//                     Console.Write("Enter user ID (creator): ");
//                     var createdBy = int.Parse(Console.ReadLine());
//                     Console.Write("Enter task ID: ");
//                     var taskId = int.Parse(Console.ReadLine());
//                     commentService.AddComment(text, createdBy, taskId);
//                     break;

//                 case "4":
//                     var users = userService.GetAllUsers();
//                     foreach (var u in users)
//                         Console.WriteLine($"ID: {u.Id}, Name: {u.Name}, Email: {u.Email}");
//                     break;

//                 case "5":
//                     var tasks = taskService.GetAllTasks();
//                     foreach (var t in tasks)
//                         Console.WriteLine($"ID: {t.Id}, Title: {t.Title}, Status: {t.Status}, Assigned to: {t.User?.Name}");
//                     break;

//                 case "6":
//                     Console.Write("Enter task ID: ");
//                     var tid = int.Parse(Console.ReadLine());
//                     var comments = commentService.GetCommentsForTask(tid);
//                     foreach (var c in comments)
//                         Console.WriteLine($"ID: {c.Id}, Text: {c.Text}, By: {c.User?.Name}");
//                     break;

//                 case "7":
//                     Console.Write("Enter user ID: ");
//                     var uid = int.Parse(Console.ReadLine());
//                     Console.Write("Enter new email: ");
//                     var newEmail = Console.ReadLine();
//                     userService.UpdateUserEmail(uid, newEmail);
//                     break;

//                 case "8":
//                     Console.Write("Enter task ID: ");
//                     var updateTid = int.Parse(Console.ReadLine());
//                     Console.Write("Enter new status: ");
//                     var newStatus = Console.ReadLine();
//                     taskService.UpdateTaskStatus(updateTid, newStatus);
//                     break;

//                 case "9":
//                     Console.Write("Enter comment ID: ");
//                     var cid = int.Parse(Console.ReadLine());
//                     Console.Write("Enter new text: ");
//                     var newText = Console.ReadLine();
//                     commentService.UpdateCommentText(cid, newText);
//                     break;

//                 case "10":
//                     Console.Write("Enter user ID to delete: ");
//                     var delUid = int.Parse(Console.ReadLine());
//                     userService.DeleteUser(delUid);
//                     break;

//                 case "11":
//                     Console.Write("Enter task ID to delete: ");
//                     var delTid = int.Parse(Console.ReadLine());
//                     taskService.DeleteTask(delTid);
//                     break;

//                 case "12":
//                     Console.Write("Enter comment ID to delete: ");
//                     var delCid = int.Parse(Console.ReadLine());
//                     commentService.DeleteComment(delCid);
//                     break;

//                 case "13":
//                     running = false;
//                     break;

//                 default:
//                     Console.WriteLine("Invalid option. Try again.");
//                     break;
//             }
//         }

//         Console.WriteLine("Exiting Task Management System...");
//     }
// }
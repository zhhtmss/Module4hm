using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module4hm
{
    namespace TaskManagement
    {
        public enum TaskStatus
        {
            NotStarted,
            InProgress,
            Completed,
            Deferred
        }

        public class Task
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public TaskStatus Status { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime? DueDate { get; set; }

            public Task(string title, string description = "", DateTime? dueDate = null)
            {
                Title = title;
                Description = description;
                Status = TaskStatus.NotStarted;
                CreatedDate = DateTime.Now;
                DueDate = dueDate;
            }

            public void ChangeStatus(TaskStatus newStatus)
            {
                Status = newStatus;
            }

            public override string ToString()
            {
                Dictionary<TaskStatus, string> statusMap = new Dictionary<TaskStatus, string>
            {
                { TaskStatus.NotStarted, "Not Started" },
                { TaskStatus.InProgress, "In Progress" },
                { TaskStatus.Completed, "Completed" },
                { TaskStatus.Deferred, "Deferred" }
            };

                string statusText = statusMap.ContainsKey(Status) ? statusMap[Status] : "Unknown";
                string dueDateText = DueDate.HasValue ? DueDate.Value.ToShortDateString() : "Not set";

                return $"{Title} - {statusText}\n   Description: {Description}\n   Due Date: {dueDateText}";
            }
        }

        public class TaskManager
        {
            private List<Task> tasks = new List<Task>();

            public void AddTask(Task task)
            {
                tasks.Add(task);
            }

            public bool RemoveTask(string title)
            {
                var task = tasks.Find(t => t.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
                if (task != null)
                {
                    tasks.Remove(task);
                    return true;
                }
                return false;
            }

            public bool ChangeTaskStatus(string title, TaskStatus newStatus)
            {
                var task = tasks.Find(t => t.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
                if (task != null)
                {
                    task.ChangeStatus(newStatus);
                    return true;
                }
                return false;
            }

            public List<Task> GetTasksByStatus(TaskStatus status)
            {
                return tasks.Where(t => t.Status == status).ToList();
            }

            public List<Task> GetAllTasks()
            {
                return new List<Task>(tasks);
            }

            public void DisplayTasksByStatus(TaskStatus status)
            {
                var filteredTasks = GetTasksByStatus(status);

                Dictionary<TaskStatus, string> statusNames = new Dictionary<TaskStatus, string>
            {
                { TaskStatus.NotStarted, "Not Started" },
                { TaskStatus.InProgress, "In Progress" },
                { TaskStatus.Completed, "Completed" },
                { TaskStatus.Deferred, "Deferred" }
            };

                string statusName = statusNames.ContainsKey(status) ? statusNames[status] : "Unknown";

                Console.WriteLine($"\n=== {statusName} Tasks ===");

                if (filteredTasks.Count == 0)
                {
                    Console.WriteLine("No tasks found.");
                }
                else
                {
                    foreach (var task in filteredTasks)
                    {
                        Console.WriteLine(task);
                        Console.WriteLine();
                    }
                }
            }
        }

        public class TodoListApp
        {
            private TaskManager taskManager = new TaskManager();
            private Dictionary<string, Action> mainMenuActions;
            private Dictionary<string, TaskStatus> statusChoices;

            public TodoListApp()
            {
                mainMenuActions = new Dictionary<string, Action>
            {
                { "1", AddTask },
                { "2", RemoveTask },
                { "3", ChangeTaskStatus },
                { "4", ShowAllTasks },
                { "5", ShowTasksByStatus },
                { "6", () => Environment.Exit(0) }
            };

                statusChoices = new Dictionary<string, TaskStatus>
            {
                { "1", TaskStatus.NotStarted },
                { "2", TaskStatus.InProgress },
                { "3", TaskStatus.Completed },
                { "4", TaskStatus.Deferred }
            };
            }

            public void Run()
            {
                while (true)
                {
                    Console.WriteLine("\n=== To-Do List Manager ===");
                    Console.WriteLine("1. Add Task");
                    Console.WriteLine("2. Remove Task");
                    Console.WriteLine("3. Change Task Status");
                    Console.WriteLine("4. Show All Tasks");
                    Console.WriteLine("5. Show Tasks by Status");
                    Console.WriteLine("6. Exit");
                    Console.Write("Choose an option: ");

                    string choice = Console.ReadLine();

                    if (mainMenuActions.ContainsKey(choice))
                    {
                        mainMenuActions[choice]();
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice.");
                    }
                }
            }

            private void AddTask()
            {
                Console.Write("Enter task title: ");
                string title = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(title))
                {
                    Console.WriteLine("Task title cannot be empty.");
                    return;
                }

                Console.Write("Enter task description: ");
                string description = Console.ReadLine();

                Console.Write("Enter due date (yyyy-mm-dd) or press Enter to skip: ");
                string dueDateInput = Console.ReadLine();

                DateTime? dueDate = null;
                if (!string.IsNullOrEmpty(dueDateInput) && DateTime.TryParse(dueDateInput, out DateTime parsedDate))
                {
                    dueDate = parsedDate;
                }

                Task task = new Task(title, description, dueDate);
                taskManager.AddTask(task);
                Console.WriteLine("Task added successfully!");
            }

            private void RemoveTask()
            {
                Console.Write("Enter task title to remove: ");
                string title = Console.ReadLine();

                if (taskManager.RemoveTask(title))
                {
                    Console.WriteLine("Task removed successfully!");
                }
                else
                {
                    Console.WriteLine("Task not found.");
                }
            }

            private void ChangeTaskStatus()
            {
                Console.Write("Enter task title: ");
                string title = Console.ReadLine();

                Console.WriteLine("Choose new status:");
                Console.WriteLine("1. Not Started");
                Console.WriteLine("2. In Progress");
                Console.WriteLine("3. Completed");
                Console.WriteLine("4. Deferred");
                Console.Write("Choose an option: ");

                string statusChoice = Console.ReadLine();

                if (statusChoices.ContainsKey(statusChoice))
                {
                    if (taskManager.ChangeTaskStatus(title, statusChoices[statusChoice]))
                    {
                        Console.WriteLine("Task status updated successfully!");
                    }
                    else
                    {
                        Console.WriteLine("Task not found.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid status choice.");
                }
            }

            private void ShowAllTasks()
            {
                var allTasks = taskManager.GetAllTasks();
                Console.WriteLine("\n=== All Tasks ===");

                if (allTasks.Count == 0)
                {
                    Console.WriteLine("No tasks found.");
                }
                else
                {
                    foreach (var task in allTasks)
                    {
                        Console.WriteLine(task);
                        Console.WriteLine();
                    }
                }
            }

            private void ShowTasksByStatus()
            {
                Console.WriteLine("Choose status to display:");
                Console.WriteLine("1. Not Started");
                Console.WriteLine("2. In Progress");
                Console.WriteLine("3. Completed");
                Console.WriteLine("4. Deferred");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                if (statusChoices.ContainsKey(choice))
                {
                    taskManager.DisplayTasksByStatus(statusChoices[choice]);
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }
            }
        }
    }
}

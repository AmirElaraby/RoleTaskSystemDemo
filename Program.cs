using System;
using System.Collections.Generic;
using System.Linq;

namespace RoleTaskSystemDemo
{
    public enum Role { Admin, Member }
    public enum TaskStatus { Pending, InProgress, Completed }

    public record User(int Id, string Name, Role Role);

    public class WorkItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int AssigneeId { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Pending;
    }

    public class TaskBoard
    {
        private readonly List<WorkItem> _tasks = new();
        private int _counter = 1;

        public void CreateTask(User actor, string title, int assigneeId)
        {
            if (actor.Role != Role.Admin)
            {
                Console.WriteLine($"[Access Denied] {actor.Name} (Member) cannot assign new tasks.");
                return;
            }

            var item = new WorkItem { Id = _counter++, Title = title, AssigneeId = assigneeId };
            _tasks.Add(item);
            Console.WriteLine($"[Created] Task #{item.Id}: '{item.Title}' assigned to User #{assigneeId}");
        }

        public void UpdateStatus(User actor, int taskId, TaskStatus newStatus)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null) return;

            if (actor.Role != Role.Admin && task.AssigneeId != actor.Id)
            {
                Console.WriteLine($"[Access Denied] {actor.Name} cannot modify Task #{taskId} owned by User #{task.AssigneeId}.");
                return;
            }

            task.Status = newStatus;
            Console.WriteLine($"[Updated] Task #{task.Id} status -> {task.Status} (by {actor.Name})");
        }

        public void Summary()
        {
            Console.WriteLine("\n=== Board Summary ===");
            foreach (var group in _tasks.GroupBy(t => t.Status))
            {
                Console.WriteLine($"{group.Key}: {group.Count()} task(s)");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var admin = new User(1, "Lead Admin", Role.Admin);
            var dev1 = new User(2, "Backend Dev", Role.Member);
            var dev2 = new User(3, "QA Engineer", Role.Member);

            var board = new TaskBoard();
            board.CreateTask(admin, "Design SQL Schema", dev1.Id);
            board.CreateTask(dev1, "Self-Assign Feature", dev1.Id);
            board.CreateTask(admin, "Write API Tests", dev2.Id);

            board.UpdateStatus(dev2, 1, TaskStatus.InProgress);
            board.UpdateStatus(dev1, 1, TaskStatus.Completed);
            board.UpdateStatus(dev2, 2, TaskStatus.InProgress);

            board.Summary();
        }
    }
}
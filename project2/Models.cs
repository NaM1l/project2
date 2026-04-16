using System;
using System.ComponentModel.DataAnnotations;

namespace project2.Models
{
    public enum TaskStatus 
    { 
        NewTask, 
        InProgress, 
        Completed, 
        Cancelled 
    }

    public enum Priority 
    { 
        Low, 
        Medium, 
        High 
    }

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public TaskStatus Status { get; set; } = TaskStatus.NewTask;
        public Priority Priority { get; set; } = Priority.Medium;
    }
}
/*Name: Gabriela Malaka
Date: 12/05/2026
Assignment: Week 4 Course Project
Description: Concrete task class inheriting from Task. Represents
an individual to-do item with a completion status and formatted
display output.
 */
namespace ToDoListApp
{
    public class ToDoTask : Task
    {
        public bool IsCompleted { get; set; }

        public ToDoTask(int taskId, string description, bool isCompleted = false)
            : base(taskId, description)
        {
            IsCompleted = isCompleted;
        }

        public override string DisplayTask()
        {
            string status = IsCompleted ? "[X]" : "[ ]";
            return $"{TaskID}. {status} {Description}";
        }
    }
}
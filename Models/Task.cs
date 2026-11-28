/*Name: Gabriela Malaka
 Date: November 28, 2026
 Assignment: SDC320 3.8 Course Project: Class Implementation
 Description: Abstract base class representing a generic task in
 the To-Do List application. Defines common task properties and
 enforces a DisplayTask contract on derived classes.
 */
namespace ToDoListApp
{
    public abstract class Task
    {
        public int TaskID { get; set; }
        public string Description { get; set; }
        public Task(int taskId, string description)
        {
            TaskID = taskId;
            Description = description;
        }

        public abstract string DisplayTask();
    }
}
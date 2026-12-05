/*Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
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
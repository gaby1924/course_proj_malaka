/*Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
 Description: Contains the operation to mark a task as done.
 */
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;

namespace ToDoListApp
{
    public class MarkAsDoneOperation
    {
        private readonly IDataManager dataManager;

        public MarkAsDoneOperation(IDataManager dataManager)
        {
            this.dataManager = dataManager;
        }

        public void Execute()
        {
            DisplayTasksOperation displayOp = new DisplayTasksOperation(dataManager);
            displayOp.Execute();

            List<ToDoTask> tasks;
            try
            {
                tasks = dataManager.ReadTasks();
            }
            catch (SQLiteException ex)
            {
                Console.WriteLine($"Database error while reading tasks: {ex.Message}");
                return;
            }

            if (tasks.Count == 0)
            {
                return;
            }

            Console.Write("\nEnter the Task ID to mark as done: ");
            if (!int.TryParse(Console.ReadLine(), out int taskId))
            {
                Console.WriteLine("Error: Please enter a valid numeric Task ID.");
                return;
            }

            ToDoTask? taskToComplete = tasks.FirstOrDefault(t => t.TaskID == taskId);
            if (taskToComplete == null)
            {
                Console.WriteLine($"Error: Task with ID {taskId} was not found.");
                return;
            }

            try
            {
                taskToComplete.IsCompleted = true;
                dataManager.UpdateTask(taskToComplete);
                dataManager.DeleteTask(taskId);
                Console.WriteLine($"Task #{taskId} marked as done and removed from the list.");
            }
            catch (SQLiteException ex)
            {
                Console.WriteLine($"Database error while completing task: {ex.Message}");
            }
        }
    }
}
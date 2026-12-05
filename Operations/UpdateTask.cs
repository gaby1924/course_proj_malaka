/*Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
 Description: Contains the operation to update a task.
 */
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;

namespace ToDoListApp
{
    public class UpdateTaskOperation
    {
        private readonly IDataManager dataManager;

        public UpdateTaskOperation(IDataManager dataManager)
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

            Console.Write("\nEnter the Task ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int taskId))
            {
                Console.WriteLine("Error: Please enter a valid numeric Task ID.");
                return;
            }

            ToDoTask? taskToUpdate = tasks.FirstOrDefault(t => t.TaskID == taskId);
            if (taskToUpdate == null)
            {
                Console.WriteLine($"Error: Task with ID {taskId} was not found.");
                return;
            }

            Console.Write("Enter the new task description: ");
            string? newDescription = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newDescription))
            {
                Console.WriteLine("Error: Task description cannot be empty. Update cancelled.");
                return;
            }

            try
            {
                taskToUpdate.Description = newDescription.Trim();
                dataManager.UpdateTask(taskToUpdate);
                Console.WriteLine("Task updated successfully.");
            }
            catch (SQLiteException ex)
            {
                Console.WriteLine($"Database error while updating task: {ex.Message}");
            }
        }
    }
}
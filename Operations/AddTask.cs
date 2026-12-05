/*Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
 Description: Contains the operation to add a task.
 */
using System;
using System.Data.SQLite;

namespace ToDoListApp
{
    public class AddTask
    {
        private readonly IDataManager dataManager;

        public AddTask(IDataManager dataManager)
        {
            this.dataManager = dataManager;
        }

        public void Execute()
        {
            Console.Write("\nEnter the task description: ");
            string? description = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Task description cannot be empty.");
                return;
            }

            try
            {
                ToDoTask newTask = new ToDoTask(0, description.Trim());
                dataManager.CreateTask(newTask);
                Console.WriteLine("Task added successfully.");
            }
            catch (SQLiteException ex)
            {
                Console.WriteLine($"Error adding task: {ex.Message}");
            }
        }
    }
}
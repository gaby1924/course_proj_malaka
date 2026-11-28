/*Name: Gabriela Malaka
 Date: November 28, 2026
 Assignment: SDC320 3.8 Course Project: Class Implementation
 Description: Manages the in-memory collection of ToDoTask objects
 and coordinates CRUD actions through the IDataManager interface.
 */
using System;
using System.Collections.Generic;
using System.Linq;

namespace ToDoListApp
{
    public class ToDoList
    {
        private List<ToDoTask> tasks;
        private IDataManager dataManager;

        public ToDoList(IDataManager dataManager)
        {
            this.dataManager = dataManager;
            tasks = new List<ToDoTask>();
            LoadTasks();
        }

        public void LoadTasks()
        {
            tasks = dataManager.ReadTasks();
        }

        public void AddTask()
        {
            Console.Write("\nEnter task description: ");
            string? description = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Error: Task description cannot be empty.");
                return;
            }

            ToDoTask newTask = new ToDoTask(0, description.Trim(), false);
            dataManager.CreateTask(newTask);
            LoadTasks();

            Console.WriteLine("Task added successfully.");
        }

        public void DisplayTasks()
        {
            LoadTasks();
            Console.WriteLine("\n--- Current To-Do List ---");

            if (tasks.Count == 0)
            {
                Console.WriteLine("Your to-do list is currently empty.");
                return;
            }

            foreach (ToDoTask task in tasks)
            {
                Console.WriteLine(task.DisplayTask());
            }
        }

        public void UpdateTask()
        {
            DisplayTasks();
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

            taskToUpdate.Description = newDescription.Trim();
            dataManager.UpdateTask(taskToUpdate);
            LoadTasks();

            Console.WriteLine("Task updated successfully.");
        }

        public void DeleteTask()
        {
            DisplayTasks();
            if (tasks.Count == 0)
            {
                return;
            }

            Console.Write("\nEnter the Task ID to mark as done (delete): ");
            if (!int.TryParse(Console.ReadLine(), out int taskId))
            {
                Console.WriteLine("Error: Please enter a valid numeric Task ID.");
                return;
            }

            ToDoTask? taskToDelete = tasks.FirstOrDefault(t => t.TaskID == taskId);
            if (taskToDelete == null)
            {
                Console.WriteLine($"Error: Task with ID {taskId} was not found.");
                return;
            }

            taskToDelete.IsCompleted = true;
            dataManager.MarkAsDone(taskId);
            LoadTasks();

            Console.WriteLine($"Task #{taskId} marked as done and removed from the list.");
        }
    }
}
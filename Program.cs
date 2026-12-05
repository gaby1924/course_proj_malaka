/* Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
 Description: Main program for the ToDoList application
 */
using System;

namespace ToDoListApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IDataManager dataManager = new SQLiteDataManager();
            ToDoList toDoList = new ToDoList(dataManager);
            
            Menu menu = new Menu();

            bool running = true;
            while (running)
            {
                menu.DisplayMenu();
                int choice = menu.GetUserChoice();
                switch (choice)
                {
                    case 1:
                        // Add a new task
                        toDoList.AddTask();
                        break;
                    case 2:
                        // Mark a task as completed
                        toDoList.MarkAsDone();
                        break;
                    case 3:
                        // Update an existing task
                        toDoList.UpdateTask();
                        break;
                    case 4:
                        // Display all tasks
                        toDoList.DisplayAll();
                        break;
                    case 5:
                        running = false;
                        Console.WriteLine("Exiting the application. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}
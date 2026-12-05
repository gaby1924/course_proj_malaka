/*Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
 Description: Contains the operation to display all tasks.
 */
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace ToDoListApp
{
    public class DisplayAll
    {
        private readonly IDataManager dataManager;

        public DisplayAll(IDataManager dataManager)
        {
            this.dataManager = dataManager;
        }

        public void Execute()
        {
            try
            {
                List<ToDoTask> tasks = dataManager.ReadTasks();
                Console.WriteLine("\n---Current To-Do Tasks ---");

                if (tasks.Count == 0)
                {
                    Console.WriteLine("No tasks found.");
                    return;
                }

                foreach (ToDoTask task in tasks)
                {
                    Console.WriteLine(task.DisplayTask());
                }
            }
            catch (SQLiteException ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }
        }
    }
}
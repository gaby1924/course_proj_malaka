/*Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
 Description: Manages the in-memory collection of ToDoTask objects
 and coordinates CRUD actions through the IDataManager interface.
 */
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace ToDoListApp
{
    public class ToDoList
    {
        private List<ToDoTask> tasks;
        private readonly IDataManager dataManager;
        private readonly AddTask addTask;
        private readonly DisplayAll displayAll;
        private readonly UpdateTask updateTask;
        private readonly MarkAsDone markAsDone;

        public ToDoList(IDataManager dataManager)
        {
            this.dataManager = dataManager;
            tasks = new List<ToDoTask>();
            addTask = new AddTask(dataManager);
            displayAll = new DisplayAll(dataManager);
            updateTask = new UpdateTask(dataManager);
            markAsDone = new MarkAsDone(dataManager);
            LoadTasks();
        }

        public void LoadTasks()
        {
            try
            {
                tasks = dataManager.ReadTasks();
            }
            catch (SQLiteException ex)
            {
                Console.WriteLine($"\nDatabase error while loading tasks: {ex.Message}");
                tasks = new List<ToDoTask>();
            }
        }

        public void AddTask()
        {
            addTask.Execute();
            LoadTasks();
        }

        public void DisplayAll()
        {
            displayAll.Execute();
            LoadTasks();
        }

        public void UpdateTask()
        {
            updateTask.Execute();
            LoadTasks();
        }

        public void MarkAsDone()
        {
            markAsDone.Execute();
            LoadTasks();
        }
    }
}
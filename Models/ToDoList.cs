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
        private readonly AddTaskOperation addTaskOperation;
        private readonly DisplayTasksOperation displayTasksOperation;
        private readonly UpdateTaskOperation updateTaskOperation;
        private readonly MarkAsDoneOperation markAsDoneOperation;

        public ToDoList(IDataManager dataManager)
        {
            this.dataManager = dataManager;
            tasks = new List<ToDoTask>();
            addTaskOperation = new AddTaskOperation(dataManager);
            displayTasksOperation = new DisplayTasksOperation(dataManager);
            updateTaskOperation = new UpdateTaskOperation(dataManager);
            markAsDoneOperation = new MarkAsDoneOperation(dataManager);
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
            addTaskOperation.Execute();
            LoadTasks();
        }

        public void DisplayTasks()
        {
            displayTasksOperation.Execute();
            LoadTasks();
        }

        public void UpdateTask()
        {
            updateTaskOperation.Execute();
            LoadTasks();
        }

        public void MarkAsDone()
        {
            markAsDoneOperation.Execute();
            LoadTasks();
        }
    }
}
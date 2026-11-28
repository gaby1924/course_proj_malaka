/*Name: Gabriela Malaka
 Date: November 28, 2026
 Assignment: SDC320 3.8 Course Project: Class Implementation
 Description: Implements IDataManager to manage task persistence.
 Contains placeholders for SQLite database operations to be
 completed in Phase 2 (Week 4).
 */
using System.Collections.Generic;
using System.Linq;

namespace ToDoListApp
{
    public class SQLiteDataManager : IDataManager
    {
        private string connectionString;
        private List<ToDoTask> tempStorage;
        private int nextId;

        public SQLiteDataManager()
        {
            connectionString = "Data Source=ToDoList.db;";
            tempStorage = new List<ToDoTask>();
            nextId = 1;
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            // Week 4: Create SQLite connection and ensure Tasks table exists
        }

        public void CreateTask(ToDoTask task)
        {
            // Week 4: Execute INSERT INTO Tasks (Description, IsCompleted) VALUES (@Description, 0)
            task.TaskID = nextId++;
            tempStorage.Add(task);
        }

        public List<ToDoTask> ReadTasks()
        {
            // Week 4: Execute SELECT * FROM Tasks
            return new List<ToDoTask>(tempStorage);
        }

        public void UpdateTask(ToDoTask task)
        {
            // Week 4: Execute UPDATE Tasks SET Description = @Description, IsCompleted = @IsCompleted WHERE TaskId = @TaskId
            ToDoTask? existing = tempStorage.FirstOrDefault(t => t.TaskID == task.TaskID);
            if (existing != null)
            {
                existing.Description = task.Description;
                existing.IsCompleted = task.IsCompleted;
            }
        }

        public void MarkAsDone(int taskId)
        {
            // Week 4: Execute UPDATE Tasks SET IsCompleted = 1 WHERE TaskId = @TaskId
            ToDoTask? existing = tempStorage.FirstOrDefault(t => t.TaskID == taskId);
            if (existing != null)
            {
                existing.IsCompleted = true;
            }
        }
    }
}
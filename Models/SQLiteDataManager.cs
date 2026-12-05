/*Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
 Description: Implements IDataManager to manage task persistence.
 Contains placeholders for SQLite database operations to be
 completed in Phase 2 (Week 4).
 */
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace ToDoListApp
{
    public class SQLiteDataManager : IDataManager
    {
        private string connectionString;

        public SQLiteDataManager()
        {
            connectionString = "Data Source=ToDoList.db;Version=3;";
            InitializeDatabase();
        }
        private void InitializeDatabase()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Tasks (
                        TaskID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Description TEXT NOT NULL,
                        IsCompleted INTEGER NOT NULL
                    );";

                using (SQLiteCommand cmd = new SQLiteCommand(createTableQuery, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AddTask(ToDoTask task)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string insertQuery = @"
                    INSERT INTO Tasks (Description, IsCompleted)
                    VALUES (@Description, @IsCompleted);";

                using (SQLiteCommand cmd = new SQLiteCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Description", task.Description);
                    cmd.Parameters.AddWithValue("@IsCompleted", task.IsCompleted ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<ToDoTask> ReadTasks()
        {
            List<ToDoTask> tasks = new List<ToDoTask>();

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string selectQuery = "SELECT * FROM Tasks;";

                using (SQLiteCommand cmd = new SQLiteCommand(selectQuery, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int taskId = Convert.ToInt32(reader["TaskID"]);
                        string description = reader["Description"].ToString() ?? string.Empty;
                        bool isCompleted = Convert.ToInt32(reader["IsCompleted"]) == 1;

                        tasks.Add(new ToDoTask(taskId, description, isCompleted));
                    }
                }
            }

            return tasks;
        }

        public void UpdateTask(ToDoTask task)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string updateQuery = @"
                    UPDATE Tasks
                    SET Description = @Description,
                        IsCompleted = @IsCompleted
                    WHERE TaskID = @TaskID;";

                using (SQLiteCommand cmd = new SQLiteCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Description", task.Description);
                    cmd.Parameters.AddWithValue("@IsCompleted", task.IsCompleted ? 1 : 0);
                    cmd.Parameters.AddWithValue("@TaskID", task.TaskID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void MarkAsDone(int taskId)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string updateQuery = @"
                    UPDATE Tasks
                    SET IsCompleted = 1
                    WHERE TaskID = @TaskID;";

                using (SQLiteCommand cmd = new SQLiteCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@TaskID", taskId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

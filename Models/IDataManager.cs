/*Name: Gabriela Malaka
 Date: November 28, 2026
 Assignment: SDC320 3.8 Course Project: Class Implementation
 Description: Interface defining the CRUD contract for data storage
 operations in the To-Do List application.
 */
using System.Collections.Generic;

namespace ToDoListApp
{
    public interface IDataManager
    {
        void CreateTask(ToDoTask task);
        List<ToDoTask> ReadTasks();
        void UpdateTask(ToDoTask task);
        void MarkAsDone(int taskId);
    }
}
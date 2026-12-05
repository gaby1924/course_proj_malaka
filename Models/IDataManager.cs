/*Name: Gabriela Malaka
 Date: 12/05/2026
 Assignment: Week 4 Course Project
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
# To-Do List Console Application

**Course:** SDC320 — Course Project  
**Author:** Gabriela Malaka  
**Current Milestone:** Phase #1 (Class Implementation)  

## Overview
The To-Do List Application is a menu-driven C# console program that functions like a digital Post-It note, allowing users to organize daily responsibilities by adding, viewing, updating, and completing tasks. The application demonstrates object-oriented design principles—including abstraction, inheritance, interfaces, polymorphism, and composition—alongside input validation and error handling.

## Features
* **Add a Task:** Create a new task with a non-empty description.
* **View All Tasks:** Display all current tasks in an organized, numbered list with completion status indicators (`[ ]` or `[X]`).
* **Update a Task:** Modify the description of an existing task by its Task ID.
* **Mark Task as Done:** Mark a task as completed and remove it from the active list.
* **Input Validation:** Prevents empty task descriptions, handles invalid menu selections, and verifies that target Task IDs exist before updating or removing items.

## Class Architecture
* **`Task` (`Task.cs`):** Abstract base class defining common task properties (`TaskID`, `Description`) and enforcing the `DisplayTask()` contract.
* **`ToDoTask` (`ToDoTask.cs`):** Concrete class inheriting from `Task` that adds the `IsCompleted` status and overrides `DisplayTask()`.
* **`IDataManager` (`IDataManager.cs`):** Interface establishing the CRUD contract (`CreateTask`, `ReadTasks`, `UpdateTask`, `DeleteTask`) between the application logic and the persistence layer.
* **`SQLiteDataManager` (`SQLiteDataManager.cs`):** Implements `IDataManager`. Currently uses an in-memory backing collection for Phase #1 and will connect to `ToDoList.db` in Phase #2 (Week 4).
* **`ToDoList` (`ToDoList.cs`):** Manages the active `List<ToDoTask>` collection and coordinates task operations (`AddTask`, `DisplayTasks`, `UpdateTask`, `MarkAsDone`, `LoadTasks`) via `IDataManager`.
* **`Program` (`Program.cs`):** Application entry point containing the main menu loop, user prompts, and input parsing.

## Project Structure
ToDoListApp/
- Program.cs
- Menu.cs
Models/
- Task.cs
- ToDoTask.cs
- IDataManager.cs
- SQLiteDataManager.cs
- ToDoList.cs
Operations/
- AddTask.cs
- UpdateTask.cs
- MarkAsDone.cs
- DisplayAll.cs
└── README.md

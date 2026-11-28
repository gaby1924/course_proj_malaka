/* Name: Gabriela Malaka
 Date: November 28, 2026
 Assignment: SDC320 3.8 Course Project: Class Implementation
 Description: Manages the menu interface for the ToDoList application
 */
public class Menu
{
    public void DisplayMenu()
    {
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("SDC320 COURSE PROJECT - WEEK 3");
        Console.WriteLine("To-Do List Application by Gabriela Malaka");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("\nWelcome to the To-Do List Application");
        Console.WriteLine("Please select an option from the menu:");
        Console.WriteLine("1. Add a new task");
        Console.WriteLine("2. Mark a task as completed");
        Console.WriteLine("3. Update an existing task");
        Console.WriteLine("4. Display all tasks");
        Console.WriteLine("5. Exit");
    }
    public int GetUserChoice()
    {
        Console.Write("Enter your choice: ");
        return Convert.ToInt32((Console.ReadLine()));
    }
}

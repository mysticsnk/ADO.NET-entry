using Task3.Entities;
using DotNetEnv;

Env.Load("../../../");

var todoList = new TodoList();
todoList.AddTask("Wash the dishes");
todoList.AddTask("Clean the room");

todoList.PrintAllUncompletedTasks();

Console.WriteLine("--- After setting task 1 completed ---");
todoList.SetTaskCompleted(1);
todoList.PrintAllUncompletedTasks();

todoList.DeleteAllTasks();
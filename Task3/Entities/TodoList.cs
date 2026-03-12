using System.Data;
using DotNetEnv;
using Microsoft.Data.SqlClient;

namespace Task3.Entities;

public class TodoList
{
    public int AddTask(string name)
    {
        using var connection = new SqlConnection(Environment.GetEnvironmentVariable("CONNECTION"));
        
        connection.Open();

        string sql = "INSERT INTO Tasks (Title) VALUES (@Name) SELECT SCOPE_IDENTITY()";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 255).Value = name;

        var result = Convert.ToInt32(command.ExecuteScalar());
        return result;
    }

    public void PrintAllUncompletedTasks()
    {
        using var connection = new SqlConnection(Environment.GetEnvironmentVariable("CONNECTION"));
        
        connection.Open();

        string sql = "SELECT * FROM Tasks WHERE IsCompleted = 0";

        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        int idOrdinal = reader.GetOrdinal("Id");
        int titleOrdinal = reader.GetOrdinal("Title");
        int isCompletedOrdinal = reader.GetOrdinal("IsCompleted");
        int createdAtOrdinal = reader.GetOrdinal("CreatedAt");
        
        while (reader.Read())
        {
            int id = reader.GetInt32(idOrdinal);
            string title = reader.GetString(titleOrdinal);
            bool isCompleted = reader.GetBoolean(isCompletedOrdinal);
            DateTime createdAt = reader.GetDateTime(createdAtOrdinal);
            
            string completionText = isCompleted ? "completed" : "not completed";
            Console.WriteLine($"Task {id}: {title} - {completionText}. Created at {createdAt}");
        }
    }

    public void SetTaskCompleted(int id)
    {
        using var connection = new SqlConnection(Environment.GetEnvironmentVariable("CONNECTION"));
        
        connection.Open();

        string sql = "UPDATE Tasks SET IsCompleted = 1 WHERE Id = @id";

        var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = id;

        command.ExecuteNonQuery();
    }

    public void DeleteAllTasks()
    {
        using var connection = new SqlConnection(Environment.GetEnvironmentVariable("CONNECTION"));
        
        connection.Open();

        string sql = "TRUNCATE TABLE Tasks";

        var command = new SqlCommand(sql, connection);

        command.ExecuteNonQuery();
    }
    
    
}
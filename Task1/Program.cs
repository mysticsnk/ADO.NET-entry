using System.Data;
using Microsoft.Data.SqlClient;
using DotNetEnv;

Env.Load(@"../../../");
// 1.1
using var connection = new SqlConnection(Environment.GetEnvironmentVariable("CONNECTION"));
try
{
    connection.Open();
}
catch (SqlException)
{
    Console.WriteLine("Server connection failed");
    Environment.Exit(-1);
}

// 1.2
string countUsersSql = "SELECT COUNT(*) FROM USERS";
using var countCommand = new SqlCommand(countUsersSql, connection);

var userCount = countCommand.ExecuteScalar();
Console.WriteLine($"There are {userCount} users in the db");

// 1.3
string productSearchSql = "SELECT * FROM Products WHERE Name = @Name";
var productSearchCommand = new SqlCommand(productSearchSql, connection);

string userProduct = Console.ReadLine();
productSearchCommand.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = userProduct;

using var reader = productSearchCommand.ExecuteReader();

if (!reader.HasRows)
{
    Console.WriteLine("There are no Products with such a name");
    Environment.Exit(-1);
}

int idOrdinal = reader.GetOrdinal("Id");
int nameOrdinal = reader.GetOrdinal("Name");
int priceOrdinal = reader.GetOrdinal("Price");
int isAvailableOrdinal = reader.GetOrdinal("IsAvailable");
int descriptionOrdinal = reader.GetOrdinal("Description");

while (reader.Read())
{
    int id = reader.GetInt32(idOrdinal);
    string name = reader.GetString(nameOrdinal);
    decimal price = reader.GetDecimal(priceOrdinal);
    bool isAvailable = reader.GetBoolean(isAvailableOrdinal);
    string? description = reader.IsDBNull(descriptionOrdinal) ? null : reader.GetString(descriptionOrdinal);

    Console.WriteLine($"{id} - {name}: {price}$");
    Console.WriteLine(description);
    if (isAvailable) Console.WriteLine("Product available");
    else Console.WriteLine("Product unavailable");
}


using Microsoft.Data.SqlClient;
using Task2.Entities;
using Task2.Utils;
using DotNetEnv;

Env.Load("../../../");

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

Console.WriteLine("--- All Products ---");
var products = DbUtils.ReadAllProducts(connection);
foreach (var p in products)
    Console.WriteLine(p);

Console.WriteLine("--- Cheap Products ---");
var cheapProducts = DbUtils.GetProductsByPrice(500);
foreach(var p in cheapProducts)
    Console.WriteLine(p);
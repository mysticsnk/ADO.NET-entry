using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using Task2.Entities;

namespace Task2.Utils;

public static class DbUtils
{
    public static List<Product> ReadAllProducts(SqlConnection connection)
    {
        string sql = "SELECT * FROM Products";
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        if (!reader.HasRows) return new List<Product>();

        var products = new List<Product>();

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

            var product = new Product(id, name, price, isAvailable, description);
            products.Add(product);
        }

        return products;
    }

    // Було би оптимальніше самому connection передавати, як в минулому методі? але добре буду робить як в завданні сказано душніла
    public static List<Product> GetProductsByPrice(decimal maxPrice)
    {
        using var connection =
            new SqlConnection(Environment.GetEnvironmentVariable("CONNECTION"));

        connection.Open();

        string sql = "SELECT * FROM Products WHERE Price < @MaxPrice";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@MaxPrice", SqlDbType.Decimal).Value = maxPrice;

        using var reader = command.ExecuteReader();

        if (!reader.HasRows) return new List<Product>();

        var products = new List<Product>();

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

            var product = new Product(id, name, price, isAvailable, description);
            products.Add(product);
        }

        return products;
    }
}
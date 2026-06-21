using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;

namespace App.Core.Services;

/// <summary>
/// ADO.NET data access for Customer, using raw SqlClient + SqlParameter
/// (no ORM, as required by the project spec).
/// </summary>
public class DbCustomerService : ICustomerService
{
    private readonly string _connectionString;

    public DbCustomerService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<Customer> GetAll()
    {
        var list = new List<Customer>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Customers ORDER BY FullName", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public async Task<List<Customer>> GetAllAsync()
    {
        var list = new List<Customer>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Customers ORDER BY FullName", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    public Customer? GetById(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Customers WHERE CustomerId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public void Add(Customer customer)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO Customers (CustomerId, FullName, Phone, Email, RegisteredAt) " +
            "VALUES (@Id, @FullName, @Phone, @Email, @RegisteredAt)", conn);
        cmd.Parameters.AddWithValue("@Id", customer.CustomerId);
        cmd.Parameters.AddWithValue("@FullName", customer.FullName);
        cmd.Parameters.AddWithValue("@Phone", customer.Phone);
        cmd.Parameters.AddWithValue("@Email", customer.Email);
        cmd.Parameters.AddWithValue("@RegisteredAt", customer.RegisteredAt);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(Customer customer)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "UPDATE Customers SET FullName = @FullName, Phone = @Phone, Email = @Email " +
            "WHERE CustomerId = @Id", conn);
        cmd.Parameters.AddWithValue("@FullName", customer.FullName);
        cmd.Parameters.AddWithValue("@Phone", customer.Phone);
        cmd.Parameters.AddWithValue("@Email", customer.Email);
        cmd.Parameters.AddWithValue("@Id", customer.CustomerId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Customer> Search(string keyword)
    {
        var list = new List<Customer>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT * FROM Customers " +
            "WHERE FullName LIKE @Keyword OR Phone LIKE @Keyword OR Email LIKE @Keyword " +
            "ORDER BY FullName", conn);
        cmd.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    private static Customer Map(SqlDataReader r) => new()
    {
        CustomerId   = r["CustomerId"].ToString()!,
        FullName     = r["FullName"].ToString()!,
        Phone        = r["Phone"].ToString()!,
        Email        = r["Email"].ToString()!,
        RegisteredAt = (DateTime)r["RegisteredAt"]
    };
}

using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;

namespace App.Core.Services;

public class DbPartService : IPartService
{
    private readonly string _connectionString;

    public DbPartService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<SparePart> GetAll()
    {
        var list = new List<SparePart>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM SpareParts ORDER BY PartName", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public async Task<List<SparePart>> GetAllAsync()
    {
        var list = new List<SparePart>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM SpareParts ORDER BY PartName", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    public SparePart? GetById(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM SpareParts WHERE PartId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public void Add(SparePart part)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO SpareParts (PartId, PartName, PartNumber, QuantityInStock, LowStockThreshold, UnitPrice) " +
            "VALUES (@Id, @Name, @Number, @Qty, @Threshold, @Price)", conn);
        cmd.Parameters.AddWithValue("@Id", part.PartId);
        cmd.Parameters.AddWithValue("@Name", part.PartName);
        cmd.Parameters.AddWithValue("@Number", part.PartNumber);
        cmd.Parameters.AddWithValue("@Qty", part.QuantityInStock);
        cmd.Parameters.AddWithValue("@Threshold", part.LowStockThreshold);
        cmd.Parameters.AddWithValue("@Price", part.UnitPrice);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(SparePart part)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "UPDATE SpareParts SET PartName = @Name, PartNumber = @Number, " +
            "LowStockThreshold = @Threshold, UnitPrice = @Price WHERE PartId = @Id", conn);
        cmd.Parameters.AddWithValue("@Name", part.PartName);
        cmd.Parameters.AddWithValue("@Number", part.PartNumber);
        cmd.Parameters.AddWithValue("@Threshold", part.LowStockThreshold);
        cmd.Parameters.AddWithValue("@Price", part.UnitPrice);
        cmd.Parameters.AddWithValue("@Id", part.PartId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM SpareParts WHERE PartId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<SparePart> Search(string keyword)
    {
        var list = new List<SparePart>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT * FROM SpareParts WHERE PartName LIKE @Keyword OR PartNumber LIKE @Keyword " +
            "ORDER BY PartName", conn);
        cmd.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public List<SparePart> GetLowStock()
    {
        var list = new List<SparePart>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT * FROM SpareParts WHERE QuantityInStock <= LowStockThreshold ORDER BY PartName", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public void AdjustStock(string partId, int quantityChange)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "UPDATE SpareParts SET QuantityInStock = QuantityInStock + @Change WHERE PartId = @Id", conn);
        cmd.Parameters.AddWithValue("@Change", quantityChange);
        cmd.Parameters.AddWithValue("@Id", partId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    private static SparePart Map(SqlDataReader r) => new()
    {
        PartId            = r["PartId"].ToString()!,
        PartName          = r["PartName"].ToString()!,
        PartNumber        = r["PartNumber"].ToString()!,
        QuantityInStock   = (int)r["QuantityInStock"],
        LowStockThreshold = (int)r["LowStockThreshold"],
        UnitPrice         = (decimal)r["UnitPrice"]
    };
}

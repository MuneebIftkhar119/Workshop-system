using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;

namespace App.Core.Services;

public class DbTechnicianService : ITechnicianService
{
    private readonly string _connectionString;

    public DbTechnicianService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<Technician> GetAll()
    {
        var list = new List<Technician>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Technicians ORDER BY FullName", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public async Task<List<Technician>> GetAllAsync()
    {
        var list = new List<Technician>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Technicians ORDER BY FullName", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    public Technician? GetById(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("SELECT * FROM Technicians WHERE TechnicianId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public void Add(Technician technician)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO Technicians (TechnicianId, FullName, Specialization, Phone, IsActive) " +
            "VALUES (@Id, @FullName, @Specialization, @Phone, @IsActive)", conn);
        cmd.Parameters.AddWithValue("@Id", technician.TechnicianId);
        cmd.Parameters.AddWithValue("@FullName", technician.FullName);
        cmd.Parameters.AddWithValue("@Specialization", technician.Specialization);
        cmd.Parameters.AddWithValue("@Phone", technician.Phone);
        cmd.Parameters.AddWithValue("@IsActive", technician.IsActive);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(Technician technician)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "UPDATE Technicians SET FullName = @FullName, Specialization = @Specialization, " +
            "Phone = @Phone, IsActive = @IsActive WHERE TechnicianId = @Id", conn);
        cmd.Parameters.AddWithValue("@FullName", technician.FullName);
        cmd.Parameters.AddWithValue("@Specialization", technician.Specialization);
        cmd.Parameters.AddWithValue("@Phone", technician.Phone);
        cmd.Parameters.AddWithValue("@IsActive", technician.IsActive);
        cmd.Parameters.AddWithValue("@Id", technician.TechnicianId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Technicians WHERE TechnicianId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Technician> Search(string keyword)
    {
        var list = new List<Technician>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT * FROM Technicians WHERE FullName LIKE @Keyword OR Specialization LIKE @Keyword " +
            "ORDER BY FullName", conn);
        cmd.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    private static Technician Map(SqlDataReader r) => new()
    {
        TechnicianId   = r["TechnicianId"].ToString()!,
        FullName       = r["FullName"].ToString()!,
        Specialization = r["Specialization"].ToString()!,
        Phone          = r["Phone"].ToString()!,
        IsActive       = (bool)r["IsActive"]
    };
}

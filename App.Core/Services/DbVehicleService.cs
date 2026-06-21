using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;

namespace App.Core.Services;

public class DbVehicleService : IVehicleService
{
    private readonly string _connectionString;

    public DbVehicleService(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Joins to Customers for display purposes only — no FK constraint in DB,
    // the join is purely a SELECT-time convenience.
    private const string SelectWithJoin =
        "SELECT v.*, c.FullName AS CustomerName " +
        "FROM Vehicles v LEFT JOIN Customers c ON v.CustomerId = c.CustomerId ";

    public List<Vehicle> GetAll()
    {
        var list = new List<Vehicle>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(SelectWithJoin + "ORDER BY v.LicensePlate", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public async Task<List<Vehicle>> GetAllAsync()
    {
        var list = new List<Vehicle>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(SelectWithJoin + "ORDER BY v.LicensePlate", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    public Vehicle? GetById(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(SelectWithJoin + "WHERE v.VehicleId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public void Add(Vehicle vehicle)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO Vehicles (VehicleId, CustomerId, Make, Model, Year, LicensePlate, Color) " +
            "VALUES (@Id, @CustomerId, @Make, @Model, @Year, @Plate, @Color)", conn);
        cmd.Parameters.AddWithValue("@Id", vehicle.VehicleId);
        cmd.Parameters.AddWithValue("@CustomerId", vehicle.CustomerId);
        cmd.Parameters.AddWithValue("@Make", vehicle.Make);
        cmd.Parameters.AddWithValue("@Model", vehicle.Model);
        cmd.Parameters.AddWithValue("@Year", vehicle.Year);
        cmd.Parameters.AddWithValue("@Plate", vehicle.LicensePlate);
        cmd.Parameters.AddWithValue("@Color", vehicle.Color);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(Vehicle vehicle)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "UPDATE Vehicles SET CustomerId = @CustomerId, Make = @Make, Model = @Model, " +
            "Year = @Year, LicensePlate = @Plate, Color = @Color WHERE VehicleId = @Id", conn);
        cmd.Parameters.AddWithValue("@CustomerId", vehicle.CustomerId);
        cmd.Parameters.AddWithValue("@Make", vehicle.Make);
        cmd.Parameters.AddWithValue("@Model", vehicle.Model);
        cmd.Parameters.AddWithValue("@Year", vehicle.Year);
        cmd.Parameters.AddWithValue("@Plate", vehicle.LicensePlate);
        cmd.Parameters.AddWithValue("@Color", vehicle.Color);
        cmd.Parameters.AddWithValue("@Id", vehicle.VehicleId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Vehicles WHERE VehicleId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Vehicle> Search(string keyword)
    {
        var list = new List<Vehicle>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            SelectWithJoin +
            "WHERE v.LicensePlate LIKE @Keyword OR v.Make LIKE @Keyword OR v.Model LIKE @Keyword " +
            "ORDER BY v.LicensePlate", conn);
        cmd.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public List<Vehicle> GetByCustomerId(string customerId)
    {
        var list = new List<Vehicle>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(SelectWithJoin + "WHERE v.CustomerId = @CustomerId", conn);
        cmd.Parameters.AddWithValue("@CustomerId", customerId);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    private static Vehicle Map(SqlDataReader r) => new()
    {
        VehicleId    = r["VehicleId"].ToString()!,
        CustomerId   = r["CustomerId"].ToString()!,
        Make         = r["Make"].ToString()!,
        Model        = r["Model"].ToString()!,
        Year         = (int)r["Year"],
        LicensePlate = r["LicensePlate"].ToString()!,
        Color        = r["Color"].ToString()!,
        CustomerName = r["CustomerName"] == DBNull.Value ? "" : r["CustomerName"].ToString()!
    };
}

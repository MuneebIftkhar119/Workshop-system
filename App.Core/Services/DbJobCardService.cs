using App.Core.Enums;
using App.Core.Interfaces;
using App.Core.Models;
using Microsoft.Data.SqlClient;

namespace App.Core.Services;

public class DbJobCardService : IJobCardService
{
    private readonly string _connectionString;

    public DbJobCardService(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Joins to Vehicles and Technicians for display purposes only —
    // no FK constraint in the DB, this join is purely a SELECT-time convenience.
    private const string SelectWithJoin =
        "SELECT j.*, v.LicensePlate AS VehiclePlate, t.FullName AS TechnicianName " +
        "FROM JobCards j " +
        "LEFT JOIN Vehicles v ON j.VehicleId = v.VehicleId " +
        "LEFT JOIN Technicians t ON j.TechnicianId = t.TechnicianId ";

    public List<JobCard> GetAll()
    {
        var list = new List<JobCard>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(SelectWithJoin + "ORDER BY j.ReceivedAt DESC", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public async Task<List<JobCard>> GetAllAsync()
    {
        var list = new List<JobCard>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(SelectWithJoin + "ORDER BY j.ReceivedAt DESC", conn);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    public JobCard? GetById(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(SelectWithJoin + "WHERE j.JobCardId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public void Add(JobCard jobCard)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO JobCards (JobCardId, VehicleId, TechnicianId, Description, Status, " +
            "ReceivedAt, CompletedAt, LabourCost) " +
            "VALUES (@Id, @VehicleId, @TechnicianId, @Description, @Status, @ReceivedAt, @CompletedAt, @Labour)", conn);
        cmd.Parameters.AddWithValue("@Id", jobCard.JobCardId);
        cmd.Parameters.AddWithValue("@VehicleId", jobCard.VehicleId);
        cmd.Parameters.AddWithValue("@TechnicianId",
            string.IsNullOrEmpty(jobCard.TechnicianId) ? (object)DBNull.Value : jobCard.TechnicianId);
        cmd.Parameters.AddWithValue("@Description", jobCard.Description);
        cmd.Parameters.AddWithValue("@Status", jobCard.Status.ToString());
        cmd.Parameters.AddWithValue("@ReceivedAt", jobCard.ReceivedAt);
        cmd.Parameters.AddWithValue("@CompletedAt", (object?)jobCard.CompletedAt ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Labour", jobCard.LabourCost);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(JobCard jobCard)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "UPDATE JobCards SET VehicleId = @VehicleId, TechnicianId = @TechnicianId, " +
            "Description = @Description, Status = @Status, CompletedAt = @CompletedAt, " +
            "LabourCost = @Labour WHERE JobCardId = @Id", conn);
        cmd.Parameters.AddWithValue("@VehicleId", jobCard.VehicleId);
        cmd.Parameters.AddWithValue("@TechnicianId",
            string.IsNullOrEmpty(jobCard.TechnicianId) ? (object)DBNull.Value : jobCard.TechnicianId);
        cmd.Parameters.AddWithValue("@Description", jobCard.Description);
        cmd.Parameters.AddWithValue("@Status", jobCard.Status.ToString());
        cmd.Parameters.AddWithValue("@CompletedAt", (object?)jobCard.CompletedAt ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Labour", jobCard.LabourCost);
        cmd.Parameters.AddWithValue("@Id", jobCard.JobCardId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(string id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM JobCards WHERE JobCardId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<JobCard> Search(string keyword)
    {
        var list = new List<JobCard>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            SelectWithJoin + "WHERE j.Description LIKE @Keyword ORDER BY j.ReceivedAt DESC", conn);
        cmd.Parameters.AddWithValue("@Keyword", $"%{keyword}%");
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    public List<JobCard> GetByStatus(JobStatus status)
    {
        var list = new List<JobCard>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            SelectWithJoin + "WHERE j.Status = @Status ORDER BY j.ReceivedAt DESC", conn);
        cmd.Parameters.AddWithValue("@Status", status.ToString());
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(Map(reader));
        return list;
    }

    // ─── Chart aggregates ────────────────────────────────

    public Dictionary<JobStatus, int> GetStatusCounts()
    {
        var result = new Dictionary<JobStatus, int>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT Status, COUNT(*) AS Cnt FROM JobCards GROUP BY Status", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            if (Enum.TryParse<JobStatus>(reader["Status"].ToString(), out var status))
                result[status] = (int)(int)reader["Cnt"];
        }
        return result;
    }

    public Dictionary<string, decimal> GetMonthlyRevenue()
    {
        // Revenue = labour cost of jobs marked Done or Invoiced, grouped by month
        var result = new Dictionary<string, decimal>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT FORMAT(ReceivedAt, 'yyyy-MM') AS YearMonth, SUM(LabourCost) AS Total " +
            "FROM JobCards WHERE Status IN ('Done', 'Invoiced') " +
            "GROUP BY FORMAT(ReceivedAt, 'yyyy-MM') ORDER BY YearMonth", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var key = reader["YearMonth"].ToString()!;
            var total = reader["Total"] == DBNull.Value ? 0m : (decimal)reader["Total"];
            result[key] = total;
        }
        return result;
    }

    private static JobCard Map(SqlDataReader r) => new()
    {
        JobCardId      = r["JobCardId"].ToString()!,
        VehicleId      = r["VehicleId"].ToString()!,
        TechnicianId   = r["TechnicianId"] == DBNull.Value ? "" : r["TechnicianId"].ToString()!,
        Description    = r["Description"].ToString()!,
        Status         = Enum.Parse<JobStatus>(r["Status"].ToString()!),
        ReceivedAt     = (DateTime)r["ReceivedAt"],
        CompletedAt    = r["CompletedAt"] == DBNull.Value ? null : (DateTime?)r["CompletedAt"],
        LabourCost     = (decimal)r["LabourCost"],
        VehiclePlate   = r["VehiclePlate"] == DBNull.Value ? "" : r["VehiclePlate"].ToString()!,
        TechnicianName = r["TechnicianName"] == DBNull.Value ? "Unassigned" : r["TechnicianName"].ToString()!
    };
}

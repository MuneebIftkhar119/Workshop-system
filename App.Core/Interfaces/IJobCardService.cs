using App.Core.Enums;
using App.Core.Models;

namespace App.Core.Interfaces;

public interface IJobCardService
{
    List<JobCard> GetAll();
    Task<List<JobCard>> GetAllAsync();
    JobCard? GetById(string id);
    void Add(JobCard jobCard);
    void Update(JobCard jobCard);
    void Delete(string id);
    List<JobCard> Search(string keyword);
    List<JobCard> GetByStatus(JobStatus status);

    // Chart-support aggregate queries
    Dictionary<JobStatus, int> GetStatusCounts();
    Dictionary<string, decimal> GetMonthlyRevenue();
}

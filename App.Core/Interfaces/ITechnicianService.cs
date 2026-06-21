using App.Core.Models;

namespace App.Core.Interfaces;

public interface ITechnicianService
{
    List<Technician> GetAll();
    Task<List<Technician>> GetAllAsync();
    Technician? GetById(string id);
    void Add(Technician technician);
    void Update(Technician technician);
    void Delete(string id);
    List<Technician> Search(string keyword);
}

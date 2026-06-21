using App.Core.Models;

namespace App.Core.Interfaces;

public interface IVehicleService
{
    List<Vehicle> GetAll();
    Task<List<Vehicle>> GetAllAsync();
    Vehicle? GetById(string id);
    void Add(Vehicle vehicle);
    void Update(Vehicle vehicle);
    void Delete(string id);
    List<Vehicle> Search(string keyword);
    List<Vehicle> GetByCustomerId(string customerId);
}

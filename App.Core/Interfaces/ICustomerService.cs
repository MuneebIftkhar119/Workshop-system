using App.Core.Models;

namespace App.Core.Interfaces;

public interface ICustomerService
{
    List<Customer> GetAll();
    Task<List<Customer>> GetAllAsync();
    Customer? GetById(string id);
    void Add(Customer customer);
    void Update(Customer customer);
    void Delete(string id);
    List<Customer> Search(string keyword);
}

using App.Core.Models;

namespace App.Core.Interfaces;

public interface IPartService
{
    List<SparePart> GetAll();
    Task<List<SparePart>> GetAllAsync();
    SparePart? GetById(string id);
    void Add(SparePart part);
    void Update(SparePart part);
    void Delete(string id);
    List<SparePart> Search(string keyword);
    List<SparePart> GetLowStock();
    void AdjustStock(string partId, int quantityChange);
}

using HomeWork.Task_3.Models;

namespace HomeWork.Task_3.Repository;

public interface IBookCatalogRepository
{
    Task<List<CatalogBook>> GetAll();
    Task<CatalogBook?> GetById(int id);
    Task<CatalogBook> Add(CatalogBookInput input);
    Task<CatalogBook?> Update(int id, CatalogBookInput input);
    Task<bool> Delete(int id);
}

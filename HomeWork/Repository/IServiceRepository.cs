using HomeWork.Models;

namespace HomeWork.Repository;

public interface IServiceRepository
{
    Task<List<BDBook>> GetAllAsync();
    Task<BDBook?> GetByIdAsync(int id);
    Task<BDBook> AddAsync(CreateBDbook dto);
    Task<bool> DeleteAsync(int id);
}
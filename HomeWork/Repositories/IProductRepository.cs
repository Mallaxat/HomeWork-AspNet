using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

public interface IProductRepository
{
    List<Product> FindAll();
    
    Product? FindById(int id);

    bool ExistsById(int id);

    Product Save(Product product);
}
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.Repositories;

// получение логгера с категорией текущего класса через конструктор от DI-контейнера
public class InMemoryProductRepository(ILogger<InMemoryProductRepository> logger) : IProductRepository 
{
    private readonly Dictionary<int, Product> _products = new();
    
    public List<Product> FindAll()
    {
        // трассировочный лог о вызове данного метода (дальше все такие же)
        logger.LogTrace("Called FindAll");

        return [.. _products.Values];
    }

    public Product? FindById(int id)
    {
        logger.LogTrace("Called FindById with id: {Id}", id);

        return _products.GetValueOrDefault(id);
    }

    public bool ExistsById(int id)
    {
        logger.LogTrace("Called ExistsById with id: {Id}", id);
        
        return  _products.ContainsKey(id);
    }

    public Product Save(Product product)
    {
        if (product.Id == 0)
        {
            logger.LogTrace("Creating new product: {Product}", product);

            product = product with
            {
                Id = FindAll().Max(p => p.Id) + 1
            };
        }
        else
        {
            logger.LogTrace("Updating existing product: {Product}", product);
        }
        
        _products[product.Id] = product;

        return product;
    }
}
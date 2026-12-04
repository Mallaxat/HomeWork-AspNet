using asp_lesson_introduction.Models;
using asp_lesson_introduction.Repositories;

namespace asp_lesson_introduction.Services;

public class ProductService(ILogger<ProductService> logger, IProductRepository repository)
{
    public List<Product> ListProducts() => repository.FindAll();
    
    public Product UpdateProduct(Product product)
    {
        if (repository.ExistsById(product.Id))
        {
            return repository.Save(product);
        }
        
        logger.LogWarning("Product with id {ProductId} does not found", product.Id);

        throw new KeyNotFoundException();
    }
}
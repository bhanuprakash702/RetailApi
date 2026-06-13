using WebAPI.Models.DTOs;
using WebAPI.Models.Entities;

namespace WebAPI.Repositories.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<Product> AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<List<Product>> GetProductsAsync(ProductQueryParameters query);
}
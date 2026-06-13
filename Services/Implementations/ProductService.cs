using AutoMapper;
using WebAPI.Models.DTOs;
using WebAPI.Models.Entities;
using WebAPI.Repositories.Interfaces;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IProductRepository repository,
        IMapper mapper,
        ILogger<ProductService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        _logger.LogInformation("Getting all products");

        var products = await _repository.GetAllAsync();

        return _mapper.Map<List<ProductResponseDto>>(products);
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation(
            "Getting product with Id {Id}",
            id);

        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return null;

        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> CreateAsync(
        CreateProductDto dto)
    {
        _logger.LogInformation(
            "Creating product {ProductName}",
            dto.Name);

        var product = _mapper.Map<Product>(dto);

        product.IsActive = true;
        product.CreatedDate = DateTime.UtcNow;

        var result = await _repository.AddAsync(product);

        return _mapper.Map<ProductResponseDto>(result);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;
        product.IsActive = dto.IsActive;

        await _repository.UpdateAsync(product);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return false;

        await _repository.DeleteAsync(product);

        return true;
    }

    public async Task<List<ProductResponseDto>> GetProductsAsync(ProductQueryParameters query)
    {
        var products = await _repository.GetProductsAsync(query);

        return _mapper.Map<List<ProductResponseDto>>(products);
    }
}
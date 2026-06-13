using AutoMapper;
using WebAPI.Models.DTOs.Category;
using WebAPI.Models.Entities;
using WebAPI.Repositories.Interfaces;
using WebAPI.Services.Interfaces;

namespace WebAPI.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ICategoryRepository repository, IMapper mapper, ILogger<CategoryService> logger)
        {
            _repository = repository;
            _mapper = mapper;   
            _logger = logger;
        }

        public async Task<List<CategoryResponseDto>> GetAllAsync()
        {
            _logger.LogInformation("Getting all categories");
            var categories = await _repository.GetAllAsync();

            //return categories.Select(x => new CategoryResponseDto
            //{
            //    Id = x.Id,
            //    Name = x.Name,
            //    Description = x.Description,
            //    IsActive = x.IsActive,
            //    CreatedDate = x.CreatedDate
            //}).ToList();

            return _mapper.Map<List<CategoryResponseDto>>(categories);
        }

        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Getting category with Id {Id}", id);
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return null;

            //return new CategoryResponseDto
            //{
            //    Id = category.Id,
            //    Name = category.Name,
            //    Description = category.Description,
            //    IsActive = category.IsActive,
            //    CreatedDate = category.CreatedDate
            //};

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
        {
            //var category = new Category
            //{
            //    Name = dto.Name,
            //    Description = dto.Description,
            //    IsActive = true,
            //    CreatedDate = DateTime.UtcNow
            //};
            _logger.LogInformation("Creating category {CategoryName}", dto.Name);
            var category = _mapper.Map<Category>(dto);

            var result = await _repository.AddAsync(category);

            //return new CategoryResponseDto
            //{
            //    Id = result.Id,
            //    Name = result.Name,
            //    Description = result.Description,
            //    IsActive = result.IsActive,
            //    CreatedDate = result.CreatedDate
            //};

            return _mapper.Map<CategoryResponseDto>(result);
        }

        public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
        {
            _logger.LogInformation( "Updating category {Id}",   id);
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return false;

            category.Name = dto.Name;
            category.Description = dto.Description;
            category.IsActive = dto.IsActive;

            await _repository.UpdateAsync(category);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting category {Id}",    id);
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
                return false;

            await _repository.DeleteAsync(category);

            return true;
        }
    }
}

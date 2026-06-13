using AutoMapper;
using WebAPI.Models.DTOs.Category;
using WebAPI.Models.Entities;

namespace WebAPI.Mapping
{
    public class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            CreateMap<Category, CategoryResponseDto>();
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

        }
    }
}

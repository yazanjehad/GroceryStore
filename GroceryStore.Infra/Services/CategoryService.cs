using FluentValidation;
using GalaxyTraining.Core.DTOs.Category;
using GalaxyTraining.Core.Models;
using GalaxyTraining.Core.Repository;
using GalaxyTraining.Core.Services;
using System.Collections.Generic;
using System.Linq;

namespace GalaxyTraining.Infra.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository categoryRepository;

        private readonly IValidator<CreateCategoryDto> createValidator;

        private readonly IValidator<UpdateCategoryDto> updateValidator;

        public CategoryService(
            ICategoryRepository _categoryRepository,
            IValidator<CreateCategoryDto> _createValidator,
            IValidator<UpdateCategoryDto> _updateValidator)
        {
            categoryRepository = _categoryRepository;
            createValidator = _createValidator;
            updateValidator = _updateValidator;
        }

        // GET ALL CATEGORIES
        public List<CategoryDto> GetAllCategories()
        {
            var categories = categoryRepository.GetAllCategories();

            return categories.Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Description = c.Description
            }).ToList();
        }

        // CREATE CATEGORY
        public int CreateCategory(CreateCategoryDto dto)
        {
            createValidator.ValidateAndThrow(dto);

            var category = new Category
            {
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim()
            };

            return categoryRepository.CreateCategory(category);
        }

        // UPDATE CATEGORY
        public int UpdateCategory(UpdateCategoryDto dto)
        {
            updateValidator.ValidateAndThrow(dto);

            var category = new Category
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim()
            };

            return categoryRepository.UpdateCategory(category);
        }

        // DELETE CATEGORY
        public int DeleteCategory(int categoryId)
        {
            if (categoryId <= 0)
                throw new ValidationException("Invalid Category ID");

            return categoryRepository.DeleteCategory(categoryId);
        }
    }
}
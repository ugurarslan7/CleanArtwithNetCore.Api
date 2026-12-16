using Application.Contracts.Persistence;
using Application.Features.Categories.Create;
using Application.Features.Categories.Dto;
using AutoMapper;
using Domain.Entities;
using Application.Features.Categories.Update;
using System.Net;

namespace Application.Features.Categories
{
    public class CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, IMapper mapper) : ICategoryService
    {

        public async Task<ServiceResult<CategoryWithProductsDto>> GetCategoryWithProductsAsync(int categoryId, CancellationToken cancellationToken)
        {
            var category = await categoryRepository.GetCategoryWithProductAsync(categoryId, cancellationToken);

            if (category is null)
            {
                return ServiceResult<CategoryWithProductsDto>.Fail("kategori bulunamadı.", HttpStatusCode.NotFound);
            }

            var categoryAsDto = mapper.Map<CategoryWithProductsDto>(category);

            return ServiceResult<CategoryWithProductsDto>.Success(categoryAsDto);
        }

        public async Task<ServiceResult<List<CategoryWithProductsDto>>> GetCategoryWithProductsAsync(CancellationToken cancellationToken)
        {
            var category = await categoryRepository.GetCategoryWithProductAsync(cancellationToken);

            var categoryAsDto = mapper.Map<List<CategoryWithProductsDto>>(category);

            return ServiceResult<List<CategoryWithProductsDto>>.Success(categoryAsDto);
        }

        public async Task<ServiceResult<List<CategoryDto>>> GetAllListAsync(CancellationToken cancellationToken)
        {
            var categories = await categoryRepository.GetAllAsync(cancellationToken);

            var categoryAsDto = mapper.Map<List<CategoryDto>>(categories);

            return ServiceResult<List<CategoryDto>>.Success(categoryAsDto);
        }

        public async Task<ServiceResult<CategoryDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var category = await categoryRepository.GetByIdAsync(id, cancellationToken);

            if (category is null)
            {
                return ServiceResult<CategoryDto>.Fail("Category not found", HttpStatusCode.NotFound);
            }

            var categoryAsDto = mapper.Map<CategoryDto>(category);

            return ServiceResult<CategoryDto>.Success(categoryAsDto);
        }

        public async Task<ServiceResult<int>> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
        {
            // İsimler küçük harfe çevrilerek kaydediliyor (CategoryProfileMapping), kontrol de aynı şekilde yapılmalı.
            var normalizedName = request.Name.ToLowerInvariant();

            var anyCategory = await categoryRepository.AnyAsync(p => p.Name == normalizedName, cancellationToken);
            if (anyCategory)
            {
                return ServiceResult<int>.Fail("kategori ismi veritabanında bulunmaktadır.", HttpStatusCode.Conflict);
            }

            var newCategory = mapper.Map<Category>(request);
            await categoryRepository.AddAsync(newCategory, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return ServiceResult<int>.SuccessAsCreated(newCategory.Id, $"/api/categories/{newCategory.Id}");
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken)
        {
            var normalizedName = request.Name.ToLowerInvariant();

            var isCategoryNameExist =
               await categoryRepository.AnyAsync(x => x.Name == normalizedName && x.Id != id, cancellationToken);

            if (isCategoryNameExist)
            {
                return ServiceResult.Fail("kategori ismi veritabanında bulunmaktadır.",
                    HttpStatusCode.Conflict);
            }

            var category = mapper.Map<Category>(request);
            category.Id = id;

            categoryRepository.Update(category);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var category = await categoryRepository.GetByIdAsync(id, cancellationToken);

            if (category is null)
            {
                return ServiceResult.Fail("Category not found", HttpStatusCode.NotFound);
            }

            categoryRepository.Delete(category);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

    }
}

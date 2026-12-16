using Application.Features.Categories.Create;
using Application.Features.Categories.Dto;
using Application.Features.Categories.Update;

namespace Application.Features.Categories
{
    public interface ICategoryService
    {
        Task<ServiceResult<CategoryWithProductsDto>> GetCategoryWithProductsAsync(int categoryId, CancellationToken cancellationToken = default);
        Task<ServiceResult<List<CategoryWithProductsDto>>> GetCategoryWithProductsAsync(CancellationToken cancellationToken = default);
        Task<ServiceResult<List<CategoryDto>>> GetAllListAsync(CancellationToken cancellationToken = default);
        Task<ServiceResult<CategoryDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<int>> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
using Application;
using Application.Features.Products.Create;
using Application.Features.Products.Dto;
using Application.Features.Products.Update;

namespace Application.Features.Products
{
    public interface IProductService
    {
        Task<ServiceResult<List<ProductDto>>> GetTopPriceProductAsync(int count, CancellationToken cancellationToken = default);
        Task<ServiceResult<List<ProductDto>>> GetAllListAsync(CancellationToken cancellationToken = default);
        Task<ServiceResult<List<ProductDto>>> GetPagedAllListAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task<ServiceResult<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult<CreateProductResponse>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default);
        Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResult> UpdateStockAsync(int id, int quantity, CancellationToken cancellationToken = default);
    }
}

using Application;
using Application.Contracts.Persistence;
using Application.Features.Products.Create;
using Application.Features.Products.Dto;
using Application.Features.Products.Update;
using Application.ServiceBus;
using AutoMapper;
using Domain.Entities;
using Domain.Events;
using System.Net;

namespace Application.Features.Products
{
    public class ProductService(IProductRepository repository, ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, IMapper mapper, IServiceBus serviceBus) : IProductService
    {

        public async Task<ServiceResult<List<ProductDto>>> GetAllListAsync(CancellationToken cancellationToken)
        {
            var products = await repository.GetAllAsync(cancellationToken);

            var productAsDto = mapper.Map<List<ProductDto>>(products);

            return ServiceResult<List<ProductDto>>.Success(productAsDto);
        }

        public const int MaxPageSize = 100;

        public async Task<ServiceResult<List<ProductDto>>> GetPagedAllListAsync(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            if (pageNumber < 1 || pageSize < 1 || pageSize > MaxPageSize)
            {
                return ServiceResult<List<ProductDto>>.Fail(
                    $"Sayfa numarası 1 veya daha büyük, sayfa boyutu 1 ile {MaxPageSize} arasında olmalıdır.",
                    HttpStatusCode.BadRequest);
            }

            var products = await repository.GetAllPagedAsync(pageNumber, pageSize, cancellationToken);

            var productAsDto = mapper.Map<List<ProductDto>>(products);

            return ServiceResult<List<ProductDto>>.Success(productAsDto);
        }

        public async Task<ServiceResult<List<ProductDto>>> GetTopPriceProductAsync(int count, CancellationToken cancellationToken)
        {
            var products = await repository.GetTopPriceProductAsync(count, cancellationToken);

            var productAsDto = mapper.Map<List<ProductDto>>(products);

            return ServiceResult<List<ProductDto>>.Success(productAsDto);
        }

        public async Task<ServiceResult<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var product = await repository.GetByIdAsync(id, cancellationToken);

            if (product is null)
            {
                return ServiceResult<ProductDto>.Fail("Product not found", HttpStatusCode.NotFound);

            }

            var productAsDto = mapper.Map<ProductDto>(product);

            return ServiceResult<ProductDto>.Success(productAsDto);
        }

        public async Task<ServiceResult<CreateProductResponse>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
        {
            // İsimler küçük harfe çevrilerek kaydediliyor (ProductMappingProfile), kontrol de aynı şekilde yapılmalı.
            var normalizedName = request.Name.ToLowerInvariant();

            var anyProduct = await repository.AnyAsync(p => p.Name == normalizedName, cancellationToken);
            if (anyProduct)
            {
                return ServiceResult<CreateProductResponse>.Fail("ürün ismi veritabanında bulunmaktadır.", HttpStatusCode.Conflict);
            }

            if (!await categoryRepository.AnyAsync(request.CategoryId, cancellationToken))
            {
                return ServiceResult<CreateProductResponse>.Fail("Kategori bulunamadı.", HttpStatusCode.BadRequest);
            }


            var product = mapper.Map<Product>(request);

            await repository.AddAsync(product, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await serviceBus.PublishAsync(new ProductAddedEvent(product.Id, product.Name, product.Price), cancellationToken);

            return ServiceResult<CreateProductResponse>.SuccessAsCreated(new CreateProductResponse(product.Id), $"/api/products/{product.Id}");
        }

        public async Task<ServiceResult> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken)
        {
            //fast fail
            //guard clauses 

            var normalizedName = request.Name.ToLowerInvariant();

            var isProductNameExist = await repository.AnyAsync(p => p.Name == normalizedName && p.Id != id, cancellationToken);
            if (isProductNameExist)
            {
                return ServiceResult.Fail("ürün ismi veritabanında bulunmaktadır.", HttpStatusCode.Conflict);
            }

            if (!await categoryRepository.AnyAsync(request.CategoryId, cancellationToken))
            {
                return ServiceResult.Fail("Kategori bulunamadı.", HttpStatusCode.BadRequest);
            }

            var product = mapper.Map<Product>(request);
            product.Id = id;

            repository.Update(product);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> UpdateStockAsync(int id, int quantity, CancellationToken cancellationToken)
        {
            if (quantity < 0)
            {
                return ServiceResult.Fail("Stok miktarı 0 veya daha büyük olmalıdır.", HttpStatusCode.BadRequest);
            }

            var product = await repository.GetByIdAsync(id, cancellationToken);

            if (product is null)
            {
                return ServiceResult.Fail("Product not found", HttpStatusCode.NotFound);

            }

            product.Stock = quantity;

            repository.Update(product);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var product = await repository.GetByIdAsync(id, cancellationToken);

            if (product is null)
            {
                return ServiceResult.Fail("Product not found", HttpStatusCode.NotFound);
            }

            repository.Delete(product);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }


    }


}

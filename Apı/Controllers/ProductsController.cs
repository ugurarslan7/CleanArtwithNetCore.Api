using Apı.Filters;
using Application.Features.Products;
using Application.Features.Products.Create;
using Application.Features.Products.Update;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Apı.Controllers
{
    public class ProductsController(IProductService productService) : CustomBaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            return CreateActionResult(await productService.GetAllListAsync(cancellationToken));
        }

        [HttpGet("{pageNumber:int}/{pageSize:int}")]
        public async Task<IActionResult> GetPagedAll(int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            return CreateActionResult(await productService.GetPagedAllListAsync(pageNumber,pageSize, cancellationToken));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            return CreateActionResult(await productService.GetByIdAsync(id, cancellationToken));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest createProductRequest, CancellationToken cancellationToken)
        {
            return CreateActionResult(await productService.CreateAsync(createProductRequest, cancellationToken));
        }

        [Authorize]
        [ServiceFilter(typeof(NotFoundFilter<Product, int>))]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductRequest updateProductRequest, CancellationToken cancellationToken) =>
            CreateActionResult(await productService.UpdateAsync(id, updateProductRequest, cancellationToken));

        [Authorize]
        [HttpPatch("stock")]
        public async Task<IActionResult> UpdateStock(int id, int quantity, CancellationToken cancellationToken) =>
            CreateActionResult(await productService.UpdateStockAsync(id,quantity, cancellationToken));

        [Authorize]
        [ServiceFilter(typeof(NotFoundFilter<Product,int>))]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
            CreateActionResult(await productService.DeleteAsync(id, cancellationToken));
    }
}

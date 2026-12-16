using Apı.Filters;
using Application.Features.Categories;
using Application.Features.Categories.Create;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Categories.Update;

namespace Apı.Controllers
{
    public class CategoriesController(ICategoryService categoryService) : CustomBaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
        {
            return CreateActionResult(await categoryService.GetAllListAsync(cancellationToken));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategories(int id, CancellationToken cancellationToken)
        {
            return CreateActionResult(await categoryService.GetByIdAsync(id, cancellationToken));
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetCategoryWithProducts(CancellationToken cancellationToken)
        {
            return CreateActionResult(await categoryService.GetCategoryWithProductsAsync(cancellationToken));
        }

        [HttpGet("{id}/products")]
        public async Task<IActionResult> GetCategoryWithProducts(int id, CancellationToken cancellationToken)
        {
            return CreateActionResult(await categoryService.GetCategoryWithProductsAsync(id, cancellationToken));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest createCategoryRequest, CancellationToken cancellationToken)
        {
            return CreateActionResult(await categoryService.CreateAsync(createCategoryRequest, cancellationToken));
        }

        [Authorize]
        [ServiceFilter(typeof(NotFoundFilter<Category, int>))]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCategoryRequest updateCategoryRequest, CancellationToken cancellationToken) =>
      CreateActionResult(await categoryService.UpdateAsync(id, updateCategoryRequest, cancellationToken));

        [Authorize]
        [ServiceFilter(typeof(NotFoundFilter<Category, int>))]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
            CreateActionResult(await categoryService.DeleteAsync(id, cancellationToken));
    }
}

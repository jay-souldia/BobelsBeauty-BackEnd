using AutoMapper;
using BobelsBeauty.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BobelsBeauty.WebApi.Controllers.Public;

[ApiController]
[Route("api/product-categories")]
public class ProductCategoriesController : ControllerBase
{
    private readonly IProductCategoryRepository _repository;

    public ProductCategoriesController(IProductCategoryRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _repository.GetActiveAsync();
        return Ok(categories.Select(c => new
        {
            c.Id,
            c.Name,
            c.Description,
            c.ImageUrl,
            c.DisplayOrder,
            c.IsActive
        }));
    }
}

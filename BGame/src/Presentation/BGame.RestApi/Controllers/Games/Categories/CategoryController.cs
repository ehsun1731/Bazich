using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Games.Categories.Contacts;
using BGame.Services.Games.Categories.Contacts.DTOs.Response;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Games.Categories;

public class CategoryController (
    CategoryService service) 
    : BaseApiController
{
    [HttpPost]
    public async Task Add([FromBody] AddCategoryDto dto)
        => await service.Add(dto);
}
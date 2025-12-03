using BGame.Entities.Games.Categories;
using BGame.Services.Games.Categories;
using BGame.Services.Games.Categories.Contacts;
using BGame.Services.Games.Categories.Contacts.DTOs.Response;
using BGame.Services.Games.Categories.Exceptions;
using BGame.TestTools.Games.Categories;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace BGame.Service.Integration.Test.Games.Categories;

public class CategoryServiceTests : BusinessIntegrationTest
{
    private readonly CategoryService _sut;

    public CategoryServiceTests()
    {
        _sut = CategoryServiceFactory.Generate(SetupContext);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task Add_create_and_add_new_Category_properly(string? description)
    {
        var dto = new AddCategoryDto()
        {
            Title = "deep-hole",
            Description =  description,
        };

        await _sut.Add(dto);

        var expected = await ReadContext.Set<Category>().SingleAsync();
        expected.Description.Should().Be(dto.Description);
        expected.Title.Should().Be(dto.Title);
    }
    
    [Theory]
    [InlineData("deep-hole")]
    public async Task Add_throw_CategoryTitleAlreadyExistsException_when_title_is_already_exists(string sameTitle)
    {
        var category = new CategoryBuilder()
            .WithTitle(sameTitle)
            .Build();
        Save(category);
        var dto = new AddCategoryDto()
        {
            Title = sameTitle,
            Description =  "deep  hole bro , deeeeeeeep hoooooole",
        };

        var actual = async () => await _sut.Add(dto);

        await actual.Should()
            .ThrowExactlyAsync<CategoryTitleAlreadyExistsException>();
    }
}
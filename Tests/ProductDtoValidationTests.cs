using AdminPanel.Services.DTOs;
using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Tests;

public class ProductDtoValidationTests
{
    [Fact]
    public void Invalid_DTO_Returns_ValidationErrors()
    {
        var dto = new ProductDto { Name = "A", Price = -10 };
        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(dto, context, results, true);

        Assert.False(isValid);
        Assert.Equal(2, results.Count); // Name слишком короткое + Price отрицательная
    }

    [Fact]
    public void Valid_DTO_PassesValidation()
    {
        var dto = new ProductDto { Name = "iPhone", Price = 100 };
        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(dto, context, results, true);

        Assert.True(isValid);
        Assert.Empty(results);
    }
}
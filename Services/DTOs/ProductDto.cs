using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Services.DTOs;

public class ProductDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    public string? ImagePath { get; set; } // Сюда сохраним путь к файлу
}
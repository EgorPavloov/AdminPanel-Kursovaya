using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Data;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    // Поле для пути к загруженному файлу (изображению)
    public string? ImagePath { get; set; }
}
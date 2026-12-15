using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class ProductDto
{
    public int Id { get; set; }

    [Required, StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = null!;

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}

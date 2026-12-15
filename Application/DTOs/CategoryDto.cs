using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CategoryDto
{
    public int Id { get; set; }

    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = null!;
}

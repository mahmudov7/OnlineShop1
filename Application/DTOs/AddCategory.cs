using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class AddCategory
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = null!;
}

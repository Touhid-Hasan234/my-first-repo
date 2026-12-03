using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartRestaurentManagementSystem.Models;

public class MenuItem
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    [Required, Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;

    [Required]
    public int FoodCategoryId { get; set; }
    public FoodCategory? FoodCategory { get; set; }
}
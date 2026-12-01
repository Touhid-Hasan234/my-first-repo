using System.ComponentModel.DataAnnotations;

namespace SmartRestaurentManagementSystem.Models;

public class Company
{
    public int Id { get; set; }
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(200)]
    public string? Address { get; set; }
    [MaxLength(20)]
    public string? Phone { get; set; }
    [EmailAddress, MaxLength(100)]
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
}
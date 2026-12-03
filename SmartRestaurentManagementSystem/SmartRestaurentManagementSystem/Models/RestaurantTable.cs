using System.ComponentModel.DataAnnotations;

namespace SmartRestaurentManagementSystem.Models;

public class RestaurantTable
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string TableNumber { get; set; } = string.Empty; // e.g., Table-01, VIP-01

    [Required, Range(1, 30)]
    public int Capacity { get; set; } = 4; // Number of seats

    [MaxLength(100)]
    public string? Zone { get; set; } // e.g., Main Hall, Family Zone, Rooftop

    public bool IsOccupied { get; set; } = false; // false = Available, true = Occupied
}
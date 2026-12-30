using System.ComponentModel.DataAnnotations;

namespace LibraryERP.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN is required.")]
    [StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    // A book can be available for rental, sale, or both.
    public bool CanBeRented { get; set; }

    public bool CanBeSold { get; set; }

    [Range(0, 100000, ErrorMessage = "Total quantity must be zero or more.")]
    public int TotalQuantity { get; set; }

    // Copies currently rented out.
    public int RentedQuantity { get; set; }

    // Copies permanently sold.
    public int SoldQuantity { get; set; }

    // Available = total - rented - sold (never negative).
    public int AvailableQuantity => Math.Max(0, TotalQuantity - RentedQuantity - SoldQuantity);

    public bool IsAvailable => AvailableQuantity > 0;

    public List<Transaction> Transactions { get; set; } = new();
}
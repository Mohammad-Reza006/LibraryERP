using System.ComponentModel.DataAnnotations;

namespace LibraryERP.Application.Dtos;

public class UpdateBookDto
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

    public bool CanBeRented { get; set; }

    public bool CanBeSold { get; set; }

    [Range(0, 100000, ErrorMessage = "Total quantity must be zero or more.")]
    public int TotalQuantity { get; set; }
}
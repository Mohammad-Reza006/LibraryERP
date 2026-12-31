using System.ComponentModel.DataAnnotations;
using LibraryERP.Application.Resources;

namespace LibraryERP.Application.Dtos;

public class UpdateBookDto
{
    public int Id { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "TitleRequired")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "AuthorRequired")]
    [StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "IsbnRequired")]
    [StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "CategoryRequired")]
    [StringLength(80)]
    public string Category { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool CanBeRented { get; set; }

    public bool CanBeSold { get; set; }

    [Range(0, 100000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "TotalQuantityRange")]
    public int TotalQuantity { get; set; }
}
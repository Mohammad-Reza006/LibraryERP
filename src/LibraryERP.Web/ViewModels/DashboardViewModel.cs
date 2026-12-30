using LibraryERP.Application.Dtos;

namespace LibraryERP.Web.ViewModels;

public class DashboardViewModel
{
    public List<BookDto> Books { get; set; } = new();
    public DashboardStatisticsDto Stats { get; set; } = new();
    public string? Search { get; set; }
}
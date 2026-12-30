using LibraryERP.Application.Abstractions;
using LibraryERP.Application.Dtos;
using LibraryERP.Domain.Enums;

namespace LibraryERP.Application.Dashboard;

public class DashboardService
{
    private readonly IBookRepository _books;

    public DashboardService(IBookRepository books)
    {
        _books = books;
    }

    public async Task<DashboardStatisticsDto> GetStatisticsAsync(CancellationToken cancellationToken = default)
    {
        var editions = await _books.GetAllAsync(cancellationToken);

        var copies = editions.SelectMany(e => e.Copies).ToList();

        return new DashboardStatisticsDto
        {
            TotalTitles = editions.Count,
            TotalCopies = copies.Count,
            AvailableCopies = copies.Count(c => c.Status == CopyStatus.Available),
            RentedCopies = copies.Count(c => c.Status == CopyStatus.Rented),
            SoldCopies = copies.Count(c => c.Status == CopyStatus.Sold)
        };
    }
}
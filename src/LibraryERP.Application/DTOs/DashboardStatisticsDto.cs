namespace LibraryERP.Application.Dtos;

public class DashboardStatisticsDto
{
    public int TotalTitles { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int RentedCopies { get; set; }
    public int SoldCopies { get; set; }
}
using LibraryERP.Domain.Enums;

namespace LibraryERP.Application.Dtos;

public class TransactionDto
{
    public int Id { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public TransactionType Type { get; set; }
    public int Quantity { get; set; }
    public DateTime Date { get; set; }
}
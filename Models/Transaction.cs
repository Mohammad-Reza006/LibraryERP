using System.ComponentModel.DataAnnotations;

namespace LibraryERP.Models;

public class Transaction
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }

    public TransactionType Type { get; set; }

    [Range(1, 100000, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;
}
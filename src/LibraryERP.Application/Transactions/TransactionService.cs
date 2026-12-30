using LibraryERP.Application.Abstractions;
using LibraryERP.Application.Dtos;
using LibraryERP.Domain.Entities.Catalog;
using LibraryERP.Domain.Entities.Circulation;
using LibraryERP.Domain.Enums;
using LibraryERP.Domain.Exceptions;

namespace LibraryERP.Application.Transactions;

public class TransactionService
{
    private readonly IBookRepository _books;
    private readonly ILoanRepository _loans;
    private readonly IUnitOfWork _unitOfWork;

    public TransactionService(IBookRepository books, ILoanRepository loans, IUnitOfWork unitOfWork)
    {
        _books = books;
        _loans = loans;
        _unitOfWork = unitOfWork;
    }

    public async Task<BookEdition> RentAsync(int editionId, int quantity, CancellationToken cancellationToken = default)
    {
        var edition = await _books.GetByIdAsync(editionId, cancellationToken)
            ?? throw new NotFoundException($"Book with id {editionId} was not found.");

        if (!edition.CanBeRented)
        {
            throw new DomainException($"\"{edition.Work?.Title}\" is not available for rental.");
        }

        if (quantity < 1)
        {
            throw new DomainException("Rental quantity must be at least 1.");
        }

        var available = edition.Copies.Where(c => c.Status == CopyStatus.Available).Take(quantity).ToList();
        if (available.Count < quantity)
        {
            throw new DomainException($"Cannot rent {quantity} copies of \"{edition.Work?.Title}\". Only {available.Count} available.");
        }

        var member = await _loans.GetDefaultMemberAsync(cancellationToken);
        var rule = await _loans.GetDefaultRuleAsync(cancellationToken);
        var now = DateTime.UtcNow;

        foreach (var copy in available)
        {
            copy.Status = CopyStatus.Rented;
            await _loans.AddAsync(new Loan
            {
                CopyId = copy.Id,
                MemberId = member.Id,
                BorrowedAtUtc = now,
                DueAtUtc = now.AddDays(rule.LoanPeriodDays),
                Status = LoanStatus.Active
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return edition;
    }

    public async Task<BookEdition> ReturnAsync(int editionId, int quantity, CancellationToken cancellationToken = default)
    {
        var edition = await _books.GetByIdAsync(editionId, cancellationToken)
            ?? throw new NotFoundException($"Book with id {editionId} was not found.");

        if (quantity < 1)
        {
            throw new DomainException("Return quantity must be at least 1.");
        }

        var activeLoans = await _loans.GetActiveLoansForEditionAsync(editionId, cancellationToken);
        if (activeLoans.Count < quantity)
        {
            throw new DomainException($"Cannot return {quantity} copies of \"{edition.Work?.Title}\". Only {activeLoans.Count} rented.");
        }

        foreach (var loan in activeLoans.Take(quantity))
        {
            loan.Status = LoanStatus.Returned;
            loan.ReturnedAtUtc = DateTime.UtcNow;
            if (loan.Copy is not null)
            {
                loan.Copy.Status = CopyStatus.Available;
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return edition;
    }

    public async Task<BookEdition> SellAsync(int editionId, int quantity, CancellationToken cancellationToken = default)
    {
        var edition = await _books.GetByIdAsync(editionId, cancellationToken)
            ?? throw new NotFoundException($"Book with id {editionId} was not found.");

        if (!edition.CanBeSold)
        {
            throw new DomainException($"\"{edition.Work?.Title}\" is not available for sale.");
        }

        if (quantity < 1)
        {
            throw new DomainException("Sale quantity must be at least 1.");
        }

        var available = edition.Copies.Where(c => c.Status == CopyStatus.Available).Take(quantity).ToList();
        if (available.Count < quantity)
        {
            throw new DomainException($"Cannot sell {quantity} copies of \"{edition.Work?.Title}\". Only {available.Count} available.");
        }

        foreach (var copy in available)
        {
            copy.Status = CopyStatus.Sold;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return edition;
    }

    public async Task<List<TransactionDto>> GetHistoryAsync(CancellationToken cancellationToken = default)
    {
        var loans = await _loans.GetAllAsync(cancellationToken);
        return loans.Select(loan => new TransactionDto
        {
            Id = loan.Id,
            BookTitle = loan.Copy?.Edition?.Work?.Title ?? "(deleted book)",
            Type = loan.Status == LoanStatus.Returned ? TransactionType.Return : TransactionType.Rental,
            Quantity = 1,
            Date = loan.BorrowedAtUtc
        }).ToList();
    }
}
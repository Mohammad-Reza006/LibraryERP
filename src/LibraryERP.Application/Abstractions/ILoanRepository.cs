using LibraryERP.Domain.Entities.Circulation;

namespace LibraryERP.Application.Abstractions;

public interface ILoanRepository
{
    Task AddAsync(Loan loan, CancellationToken cancellationToken = default);
    Task<List<Loan>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<Loan>> GetActiveLoansForEditionAsync(int editionId, CancellationToken cancellationToken = default);
    Task<Member> GetDefaultMemberAsync(CancellationToken cancellationToken = default);
    Task<BorrowingRule> GetDefaultRuleAsync(CancellationToken cancellationToken = default);
}
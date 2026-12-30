using LibraryERP.Application.Abstractions;
using LibraryERP.Domain.Entities.Circulation;
using LibraryERP.Domain.Enums;
using LibraryERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryERP.Infrastructure.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _db;

    public LoanRepository(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        await _db.Loans.AddAsync(loan, cancellationToken);
    }

    public async Task<List<Loan>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Loans
            .Include(l => l.Copy).ThenInclude(c => c!.Edition).ThenInclude(e => e!.Work)
            .AsNoTracking()
            .OrderByDescending(l => l.BorrowedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Loan>> GetActiveLoansForEditionAsync(int editionId, CancellationToken cancellationToken = default)
    {
        return await _db.Loans
            .Include(l => l.Copy)
            .Where(l => l.Status == LoanStatus.Active && l.Copy!.EditionId == editionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Member> GetDefaultMemberAsync(CancellationToken cancellationToken = default)
    {
        var member = await _db.Members.FirstOrDefaultAsync(cancellationToken);
        if (member is null)
        {
            member = new Member
            {
                FullName = "Walk-in Member",
                Email = "walkin@library.local",
                MembershipNumber = "WALKIN-0001",
                IsActive = true,
                JoinedAtUtc = DateTime.UtcNow
            };
            await _db.Members.AddAsync(member, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return member;
    }

    public async Task<BorrowingRule> GetDefaultRuleAsync(CancellationToken cancellationToken = default)
    {
        var rule = await _db.BorrowingRules.FirstOrDefaultAsync(r => r.IsActive, cancellationToken);
        if (rule is null)
        {
            rule = new BorrowingRule
            {
                Name = "Default",
                MaxActiveLoans = 5,
                LoanPeriodDays = 14,
                MaxRenewals = 2,
                DailyFineRate = 0.25m,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _db.BorrowingRules.AddAsync(rule, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return rule;
    }
}
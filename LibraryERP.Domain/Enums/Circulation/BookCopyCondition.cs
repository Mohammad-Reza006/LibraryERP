namespace LibraryERP.Domain.Enums.Circulation;

/// <summary>Byte-backed code mapping for circulation.BookCopies.ConditionStatus in LibraryERP v0.4.</summary>
public enum BookCopyCondition : byte
{
    New = 1,
    Good = 2,
    Fair = 3,
    Poor = 4,
    Damaged = 5,
}

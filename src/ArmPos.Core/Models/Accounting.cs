namespace ArmPos.Core.Models;

public enum AccountType { Asset, Liability, Equity, Income, Expense }
public enum CashFlowClass { None, Operating, Investing, Financing }

public class Account
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public int? ParentId { get; set; }
    public bool IsCash { get; set; }
    public CashFlowClass CashFlowClass { get; set; } = CashFlowClass.None;
}

public class Journal
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string RefType { get; set; } = string.Empty;
    public int RefId { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class JournalLine
{
    public int Id { get; set; }
    public int JournalId { get; set; }
    public int AccountId { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Memo { get; set; } = string.Empty;
}
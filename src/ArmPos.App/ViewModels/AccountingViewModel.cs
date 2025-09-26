using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using ArmPos.Core.Data;
using ArmPos.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;

namespace ArmPos.App.ViewModels
{
    public class JournalLineVM
    {
        public string AccountName { get; set; } = string.Empty;
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string Memo { get; set; } = string.Empty;
    }

    public class NewJournalLine
    {
        public int AccountId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? Memo { get; set; }
    }

    public partial class AccountingViewModel : ObservableObject
    {
        readonly AppDbContext _db = new();
        [ObservableProperty] ObservableCollection<Account> accounts = new();
        [ObservableProperty] string? coaSearch;
        [ObservableProperty] ObservableCollection<Journal> journals = new();
        [ObservableProperty] ObservableCollection<JournalLineVM> journalLines = new();
        [ObservableProperty] DateTime from = DateTime.Now.Date.AddMonths(-1);
        [ObservableProperty] DateTime to = DateTime.Now.Date;

        public AccountType[] AccountTypes { get; } = (AccountType[])System.Enum.GetValues(typeof(AccountType));
        public CashFlowClass[] CashFlowClasses { get; } = (CashFlowClass[])System.Enum.GetValues(typeof(CashFlowClass));

        // New journal fields
        [ObservableProperty] DateTime newJournalDate = DateTime.Now.Date;
        [ObservableProperty] string newJournalRefType = string.Empty;
        [ObservableProperty] int newJournalRefId;
        [ObservableProperty] string newJournalDescription = string.Empty;
        public ObservableCollection<NewJournalLine> NewJournalLines { get; } = new();

        public async Task InitAsync(){ await LoadAccountsAsync(); }

        async Task LoadAccountsAsync()
        {
            var q = _db.Accounts.AsQueryable();
            if (!string.IsNullOrWhiteSpace(CoaSearch)) q = q.Where(a=> a.Name.Contains(CoaSearch) || a.Code.Contains(CoaSearch));
            Accounts = new ObservableCollection<Account>(await q.OrderBy(a=>a.Code).ToListAsync());
        }

        public async Task ReloadJournalsAsync()
        {
            var list = await _db.Journals.Where(j=> j.Date>=From && j.Date<=To).OrderByDescending(j=>j.Date).ThenByDescending(j=>j.Id).ToListAsync();
            Journals = new ObservableCollection<Journal>(list);
            JournalLines.Clear();
        }

        public async Task LoadLinesAsync(Journal? j)
        {
            JournalLines.Clear(); if (j==null) return;
            var lines = await _db.JournalLines.Where(l=> l.JournalId==j.Id).ToListAsync();
            var accts = await _db.Accounts.Where(a=> lines.Select(l=>l.AccountId).Contains(a.Id)).ToDictionaryAsync(a=>a.Id);
            foreach (var l in lines)
            {
                var nm = accts.TryGetValue(l.AccountId, out var a)? a.Name : l.AccountId.ToString();
                JournalLines.Add(new JournalLineVM{ AccountName = nm, Debit = l.Debit, Credit = l.Credit, Memo = l.Memo });
            }
        }

        public void AddAccount()
        {
            Accounts.Add(new Account{ Code = "", Name = "New Account", Type = AccountType.Asset });
        }

        public async Task SaveAccountsAsync()
        {
            foreach (var a in Accounts)
            {
                if (a.Id==0) _db.Accounts.Add(a); else _db.Accounts.Update(a);
            }
            await _db.SaveChangesAsync();
            await LoadAccountsAsync();
        }

        public async Task ReloadAccountsAsync() { await LoadAccountsAsync(); }

        public void AddNewLine()
        {
            NewJournalLines.Add(new NewJournalLine());
        }

        public async Task SaveNewJournalAsync()
        {
            var totalDr = NewJournalLines.Sum(l=> l.Debit);
            var totalCr = NewJournalLines.Sum(l=> l.Credit);
            if (totalDr<=0 || totalCr<=0 || totalDr!=totalCr)
                throw new System.InvalidOperationException("Debits and credits must be non-zero and equal.");
            var j = new Journal{ Date = NewJournalDate, RefType = NewJournalRefType, RefId = NewJournalRefId, Description = NewJournalDescription };
            _db.Journals.Add(j);
            await _db.SaveChangesAsync();
            foreach (var l in NewJournalLines)
            {
                if (l.AccountId<=0) continue;
                _db.JournalLines.Add(new JournalLine{ JournalId = j.Id, AccountId = l.AccountId, Debit = l.Debit, Credit = l.Credit, Memo = l.Memo ?? string.Empty });
            }
            await _db.SaveChangesAsync();
            NewJournalLines.Clear();
            NewJournalDescription = string.Empty; NewJournalRefId = 0; NewJournalRefType = string.Empty; NewJournalDate = System.DateTime.Now.Date;
            await ReloadJournalsAsync();
        }
    }
}
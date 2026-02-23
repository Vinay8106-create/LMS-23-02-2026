using Galaxy.Domain.Models;
using Galaxy.Dto;

namespace LMS.Dto
{
    public class DepositBookDto
    {
        public long Id { get; set; }
        public string DepositBookNo { get; set; }
        public long CashCounterId { get; set; }
        public long CashCounterAssignedCashierId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime? OpenTime { get; set; }
        public DateTime? CloseTime { get; set; }
        public int StatusId { get; set; }
        public string StatusValue { get; set; }
        public string? StatusDescription { get; set; }
        public string? ReconciledBy { get; set; }
        public string? ReconciledByUserFullName { get; set; }
        public DateTime? ReconciledDate { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();
        public string BranchName { get; set; }
        public string BranchValue { get; set; }
        public string CashCounterName { get; set; }
        public string CashCounterNo { get; set; }
        public string CashierName { get; set; }
        public DDL branchDDL { get; set; }
        public string assignedUser { get; set; }
        public bool isShowNotesBtn { get; set; } = false;
    }


    public class CashCounterDepositBookDto
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string DepositBookNo { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal TotalTransactionAmount { get; set; }
        public int TotalReceiptCount { get; set; }
        public string StatusValue { get; set; }
        public string? Status { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();

    }


    public class cashCounterDepositBookDto
    {
        public List<CashCounterDepositBookDto> Items { get; set; } = new List<CashCounterDepositBookDto>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }

    public class CashCounterDepositBook
    {
        public long Id { get; set; }
        public long CashCounterId { get; set; }
        public string DepositBookNo { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal TotalTransactionAmount { get; set; }
        public int TotalReceiptCount { get; set; }
        public string StatusValue { get; set; }
        public string? Status { get; set; }
        public int Version { get; set; }
        public AppMessage Msg { get; set; } = new AppMessage();

    }

    public class CashCounterDepositBookSectionDto
    {
        public List<CashCounterDepositBook> Items { get; set; } = new List<CashCounterDepositBook>();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
}

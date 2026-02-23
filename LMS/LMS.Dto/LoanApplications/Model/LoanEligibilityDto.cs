using Galaxy.Dto;

namespace LMS.Dto {
    public class LoanEligibilityCustomerDto {
        public long Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailId { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
    }
    public class LoanEligibilityCheckDto {
        public long Id { get; set; }
        public long LoanEligibilityCustomerId { get; set; }
        public long LoanMasterId { get; set; }
        public decimal LoanAmount { get; set; }
        public int LoanTenure { get; set; }
        public decimal PrimaryIncome { get; set; }
        public decimal SecondaryIncome { get; set; }
        public decimal OtherIncome { get; set; }
        public decimal Groceries { get; set; }
        public decimal Rent { get; set; }
        public decimal Electricity { get; set; }
        public decimal Telephone { get; set; }
        public decimal Water { get; set; }
        public decimal HouseKeeping { get; set; }
        public decimal SchoolFees { get; set; }
        public decimal Travelling { get; set; }
        public decimal Entertainment { get; set; }
        public decimal Internet { get; set; }
        public decimal Donation { get; set; }
        public decimal ForCourts { get; set; }
        public decimal CarpenterFinance { get; set; }
        public decimal OtherHirePurchases { get; set; }
        public decimal LifeInsurance { get; set; }
        public decimal VehicleInsurance { get; set; }
        public decimal PropertyInsurance { get; set; }
        public decimal CreditCard { get; set; }
        public decimal OtherLoan { get; set; }
        public decimal SurplusAmount { get; set; }
        public decimal MonthlyEMI { get; set; }
        public char IsEligible { get; set; } = '_';
        public char IsApplied { get; set; } = '_';

    }
    public class LoanEligibilityDto {
        public LoanEligibilityCustomerDto LoanEligibilityCustomer { get; set; } = new();
        public LoanEligibilityCheckDto LoanEligibilityCheck { get; set; } = new();
        public AppMessage Msg { get; set; } = new AppMessage();
    }
    public class LoanEligibilityDetailDto {
        public long LoanMasterId { get; set; }
        public string LoanCode { get; set; }
        public decimal MinInterestRate { get; set; }
        public decimal MaxInterestRate { get; set; }
        public decimal FixedInterestRate { get; set; }
        public decimal MinLoanAmount { get; set; }
        public decimal MaxLoanAmount { get; set; }
        public decimal FixedLoanAmount { get; set; }
    }
}


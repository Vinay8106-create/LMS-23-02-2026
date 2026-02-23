using AutoMapper;
using Galaxy.Domain.Exceptions;
using Galaxy.Domain.Models;
using LMS.Dto;
using LoanMasterModule.Domain;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace LoanMasterModule.Application
{
    public class LoanApplicationsService : ILoanApplicationsService
    {
        private readonly ILoanMasterDraftUow _iLoanMasterDraftUow;
        private readonly IMapper _mapper;
        private readonly BaseRequestProfile _userProfile;
        public LoanApplicationsService(IMapper mapper, BaseRequestProfile baseRequestProfile, ILoanMasterDraftUow loanMasterDraftUow)
        {
            _iLoanMasterDraftUow = loanMasterDraftUow;
            _mapper = mapper;
            _userProfile = baseRequestProfile;
        }

        public virtual async Task<LoanEligibilityDto> CreateLoanEligibility()
        {
            var response = new LoanEligibilityDto
            {
                LoanEligibilityCustomer = new LoanEligibilityCustomerDto(),
                LoanEligibilityCheck = new LoanEligibilityCheckDto
                {
                    LoanTenure = 0,
                    LoanAmount = 0,
                    IsEligible = '_',
                    IsApplied = '_',
                },
            };
            
            return response;
        }

        public virtual async Task<LoanEligibilityDto> SaveLoanEligibility(LoanEligibilityDto loanEligibilityDto)
        {
            try
            {
                var loanMaster = await _iLoanMasterDraftUow.LoanMasterRepo.GetLoanMasterById(loanEligibilityDto.LoanEligibilityCheck.LoanMasterId);
                if (loanMaster is null)
                    throw new BusinessException("Invalid Loan Master.");                   
                var loanMasterDetail = loanMaster.LoanMasterDetails?.FirstOrDefault();
                if (loanMasterDetail is null)
                    throw new BusinessException("Loan configuration not found.");
                var loanAmount = loanEligibilityDto.LoanEligibilityCheck.LoanAmount;
                if (loanAmount > 0 && loanAmount < loanMasterDetail.MinLoanAmount ||
                    loanAmount > loanMasterDetail.MaxLoanAmount)
                {
                    throw new BusinessException(
                        $"Loan Amount must be between {loanMasterDetail.MinLoanAmount} and {loanMasterDetail.MaxLoanAmount}."
                    );
                }
                var customer = _mapper.Map<LoanEligibilityCustomer>(loanEligibilityDto.LoanEligibilityCustomer);
                var check = _mapper.Map<LoanEligibilityCheck>(loanEligibilityDto.LoanEligibilityCheck);
                await _iLoanMasterDraftUow.LoanEligibilityCustomerRepo.AddAsync(customer);
                await _iLoanMasterDraftUow.SaveChangesAsync();
                check.SurplusAmount = GetSurplusAmount(check);
                check.LoanEligibilityCustomerId = customer.Id;
                check.IsEligible = IsEligible(loanMasterDetail, check, loanMaster);
                if(loanMaster is not null) check.IsApplied = 'Y';
                else check.IsApplied = 'N';
                await _iLoanMasterDraftUow.LoanEligibilityCheckRepo.AddAsync(check);
                await _iLoanMasterDraftUow.SaveChangesAsync();
                return new LoanEligibilityDto
                {
                    LoanEligibilityCustomer = _mapper.Map<LoanEligibilityCustomerDto>(customer),
                    LoanEligibilityCheck = _mapper.Map<LoanEligibilityCheckDto>(check),
                };
            }
            catch(Exception ex)
            {
                throw new BusinessException(ex.Message, System.Net.HttpStatusCode.BadRequest);
            }
        }

        public char IsEligible(LoanMasterDetail loanMasterDetail, LoanEligibilityCheck loanEligibilityCheck, LoanMaster loanMaster)
        {
            var InterestRate = 0.0M;
            if (loanMasterDetail.MinInterestRate != 0.0M)
            {
                InterestRate = loanMasterDetail.MinInterestRate;
            }
            else
            {
                InterestRate = loanMasterDetail.FixedInterestRate;
            }
            decimal TotalRepaymentAmount = ((loanEligibilityCheck.LoanAmount * InterestRate * loanEligibilityCheck.LoanTenure) / 1200) + loanEligibilityCheck.LoanAmount;
            loanEligibilityCheck.MonthlyEMI = Decimal.Round((TotalRepaymentAmount / loanEligibilityCheck.LoanTenure), 2); 
            var remainingSurplusAmount = loanEligibilityCheck.SurplusAmount - loanEligibilityCheck.MonthlyEMI;
            if (remainingSurplusAmount > 0) return 'Y'; 
            else return 'N';
        }

        private decimal GetSurplusAmount(LoanEligibilityCheck check)
        {
            var incomes = new[]
            {
                check.PrimaryIncome,
                check.SecondaryIncome,
                check.OtherIncome
            };
            if (incomes.All(x => x.GetValueOrDefault() <= 0))
            {
                throw new BusinessException("All income values cannot be zero.");
            }
            var expenses = new[]
            {
                check.Groceries,
                check.Rent,
                check.Electricity,
                check.Telephone,
                check.Water,
                check.HouseKeeping,
                check.SchoolFees,
                check.Travelling,
                check.Entertainment,
                check.Internet,
                check.Donation,
                check.ForCourts,
                check.CarpenterFinance,
                check.OtherHirePurchases,
                check.LifeInsurance,
                check.VehicleInsurance,
                check.PropertyInsurance,
                check.CreditCard,
                check.OtherLoan
            };
            if (expenses.All(x => x.GetValueOrDefault() <= 0))
            {
                throw new BusinessException("All expense values cannot be zero.");
            }
            var totalIncome = incomes.Sum(x => x.GetValueOrDefault());
            var totalExpense = expenses.Sum(x => x.GetValueOrDefault());

            var surplusAmount = totalIncome - totalExpense;

            if (surplusAmount <= 0)
                throw new BusinessException("Surplus Amount is not eligible."); 

            return surplusAmount;
        }
        public async Task<LoanEligibilityDto> OpenLoanEligibility(long loanEligibilityCustomerId)
        {
            var customer = await _iLoanMasterDraftUow.LoanEligibilityCustomerRepo
                .GetCustomerWithEligibilityCheck(loanEligibilityCustomerId);
            if (customer is null)
                throw new BusinessException("Loan eligibility customer not found.");
            var eligibilityCheck = customer.LoanEligibilityChecks?.FirstOrDefault();
            if (eligibilityCheck is null)
                throw new BusinessException("Loan eligibility check not found.");
            return new LoanEligibilityDto
            {
                LoanEligibilityCustomer = _mapper.Map<LoanEligibilityCustomerDto>(customer),
                LoanEligibilityCheck = _mapper.Map<LoanEligibilityCheckDto>(eligibilityCheck)
            };
        }
    }
}




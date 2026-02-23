using AutoMapper;

namespace LoanMasterModule.Application
{
    public class LoanAccountService : ILoanAccountService
    {
        private readonly IMapper _mapper;
        private readonly ILoanApplicationUow _loanApplicationUow;
        public LoanAccountService(IMapper mapper, ILoanApplicationUow loanApplicationUow)
        {
            _mapper = mapper;
            _loanApplicationUow = loanApplicationUow;
        }

        //public async Task<DDLData> GetLoanAccountInitialData()
        //{
        //    Dictionary<int, string> _keyValueMapping = new Dictionary<int, string>
        //    {
        //    { LoanApplicationConstants.LoanAccount.Status.Id, "DDLLoanAccountStatus" },
        //    { LoanMasterConstants.LoanMasterDraft.LoanMasterStatusId, "DDLStatus" },
        //    { LoanApplicationConstants.LoanApplicationConst.PaymentModeId, "DDLPaymentMode" },
        //    { LoanMasterConstants.LoanMasterDraft.LoanTypeId, "DDLLoanType" },
        //    // { LoanApplicationConstants.LedgerTransactionConfiguration.TransactionConfigId, "DDLTransactionsType" },  /* unComment this after finishing Ledger */ 
        //    { FinanceConstants.Remittance.RemittanceCode.Id, "DDLRemittanceType" } };


        //    var ddlData = new DDLData
        //    {
        //        data = await _loanApplicationUow.ConfigValueRepo.LoadConfigDDLs(_keyValueMapping)
        //    };

        //    // Handle the special case for AssignedTo DDL
        //    var assignedToDDL = await GetAssignedToDDLForLoanInReviewAndRecovery();
        //    ddlData.data.Add(assignedToDDL);

        //    return ddlData;
        //}

        //private async Task<DDL> GetAssignedToDDLForLoanInReviewAndRecovery()
        //{
        //    var userInfo = CommonUtility.GetUserInfoBasedOnJWTToken();

        //    var user = await _loanApplicationUow.UserRepo
        //        .GetAll()
        //        .Where(u => u.LoginId == userInfo.user_login_id && u.IsActive)
        //        .Select(u => new {
        //            u.LoginId,
        //            FullName = string.IsNullOrWhiteSpace(u.MiddleName)
        //                ? $"{u.FirstName} {u.LastName}".Trim()
        //                : $"{u.FirstName} {u.MiddleName} {u.LastName}".Trim()
        //        })
        //        .FirstOrDefaultAsync();

        //    return new DDL
        //    {
        //        name = "DDLAssignedToForLoanInReviewAndRecovery",
        //        data = new List<DDLItem>
        //            {
        //                new DDLItem
        //                {
        //                    key = user?.LoginId ?? userInfo.user_login_id,
        //                    value = user?.FullName ?? userInfo.user_login_id
        //                }
        //            }
        //    };
        //}
    }
}

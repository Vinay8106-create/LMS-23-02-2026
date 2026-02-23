using Galaxy.Domain.Models;
using Master.Domain;
using System.Collections.ObjectModel;

namespace LoanMasterModule.Domain
{
    public class LoanApplicant : BaseEntity
    {
        public long Id { get; set; }
        public long LoanApplicationId { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string? BirthRegNo { get; set; }
        public string? Tin { get; set; }
        public string? NationalIdNo { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? GenderId { get; set; }
        public string? GenderValue { get; set; }
        public virtual ConfigValue? Gender { get; set; }
        public int? MaritalStatusId { get; set; }
        public string? MaritalStatusValue { get; set; }
        public virtual ConfigValue? MaritalStatus { get; set; }
        public string? ContactNo { get; set; } = string.Empty;
        public string? AlternateContactNo { get; set; }
        public string? EmailId { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? SpouseName { get; set; }
        public int? NoOfChildren { get; set; }
        public int? NoOfDependent { get; set; }
        public int? CurrentResidenceId { get; set; }
        public string? CurrentResidenceValue { get; set; }
        public virtual ConfigValue? CurrentResidence { get; set; }
        public int? NoOfYearsAtCurrentResidence { get; set; }
        public long? ResidentialAddressId { get; set; }
        public long? PermanentAddressId { get; set; }
        public string? CustomerRefNo { get; set; }    ///////////////////////////
        public char IsPrimaryApplicant { get; set; }
        public decimal RequestedAmount { get; set; }
        public decimal RecommendedAmount { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal DisbursedAmount { get; set; }
        public char? ApplicantAdd { get; set; }
        public char? ApplicantRemove { get; set; }
        public char? OldOrNew { get; set; }
        public char? IsSecureLoan { get; set; }

        public virtual LoanApplication? LoanApplication { get; set; }
        public virtual Address? PermanentAddress { get; set; }
        public virtual Collection<LoanApplicantEducation>? LoanApplicantEducations { get; set; }
        public virtual Collection<LoanApplicantEmployment>? LoanApplicantEmployments { get; set; }
        public virtual Collection<LoanApplicationCheckList>? LoanApplicationCheckLists { get; set; }
        public virtual Collection<LoanApplicationDisbursementBank>? LoanApplicationDisbursementBanks { get; set; }
        public virtual Collection<LoanApplicationDocuments>? LoanApplicationDocuments { get; set; }
        public virtual Collection<LoanApplicationProgressivePayment>? LoanApplicationProgressivePayments { get; set; }

        public void ValidateMandatoryFields()
        {
            errorMsgList = new List<uMessage>();
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "First Name is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(LastName))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Last Name is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(ContactNo))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Contact No is mandatory." });
            }

            if (RequestedAmount <= 0)
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Requested Amount must be greater than zero." });
            }

            if (RecommendedAmount <= 0)
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Recommended Amount must be greater than zero." });
            }

            if (ApprovedAmount <= 0)
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Approved Amount must be greater than zero." });
            }
        }
    }
}

using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using System.Collections.ObjectModel;

namespace Master.Domain
{
    public class Customer : BaseEntity
    {
        public long Id { get; set; }
        public string? CustomerRefNo { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string ContactNo { get; set; }
        public string? AlternativeContactNo { get; set; }
        public string? EmailId { get; set; }
        public string? DateOfBirth { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? SpouseName { get; set; }
        public string? BirthRegNo { get; set; }
        public string? NationalIdNo { get; set; }
        public string? PassportNo { get; set; }
        public string? TinNumber { get; set; }
        public int StatusId { get; set; } = CommonConstants.Status.Id;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }
        public int GenderId { get; set; } = CommonConstants.Gender.Id;
        public string GenderValue { get; set; }
        public virtual ConfigValue? Gender { get; set; }
        public int MaritalStatusId { get; set; } = MasterConstants.Customer.MaritalStatusId;
        public string MaritalStatusValue { get; set; }
        public virtual ConfigValue? MaritalStatus { get; set; }
        public long? ResidentialAddressId { get; set; }
        public long? PermanentAddressId { get; set; }

        public virtual Address? ResidentialAddress { get; set; }
        public virtual Address? PermanentAddress { get; set; }
        public virtual Collection<CustomerBankDetail>? CustomerBankDetail { get; set; }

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

            if (string.IsNullOrWhiteSpace(StatusValue))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Status Value is mandatory." });
            }
        }
    }
}
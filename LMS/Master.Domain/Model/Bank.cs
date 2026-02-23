using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;

namespace Master.Domain
{
    public class Bank : BaseEntity
    {
        public long Id { get; set; }
        public long? BankAddressId { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string? SwiftCode { get; set; }
        public int StatusId { get; set; } = CommonConstants.Status.Id;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }

        public virtual CustomerBankDetail? CustomerBankDetail { get; set; }
        public virtual VendorBankDetail? VendorBankDetail { get; set; }

        public void ValidateMandatoryFields()
        {
            errorMsgList = new List<uMessage>();

            if (string.IsNullOrWhiteSpace(BankName))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Bank Name is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(BankCode))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Bank Code is mandatory." });
            }
        }
    }
}

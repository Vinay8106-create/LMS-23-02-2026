using Galaxy.Domain.Models;
using LMS.Constants;

namespace Master.Domain
{
    public class VendorBankDetail : BaseEntity
    {
        public long Id { get; set; }
        public long VendorId { get; set; }
        public long BankId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string AccountNo { get; set; }
        public int AccountTypeId { get; set; } = MasterConstants.VendorBankDetail.AccountTypeId;
        public string AccountTypeValue { get; set; }
        public virtual ConfigValue? Account { get; set; }

        public virtual Vendor? Vendor { get; set; }
        public virtual Bank? Bank { get; set; }

        public void ValidateMandatoryFields()
        {
            errorMsgList = new List<uMessage>();

            if (string.IsNullOrWhiteSpace(AccountTypeValue))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Account Type Value is mandatory." });
            }
        }
    }
}

using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using LMS.Constants;

namespace Master.Domain
{
    public class VendorContact : BaseEntity
    {
        public long Id { get; set; }
        public long VendorId { get; set; }
        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string ContactNo { get; set; }
        public string? EmailId { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int DesignationId { get; set; } = MasterConstants.VendorContact.DesignationId;
        public string DesignationValue { get; set; }
        public virtual ConfigValue? Designation { get; set; }
        public int StatusId { get; set; } = CommonConstants.Status.Id;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }

        public virtual Vendor? Vendor { get; set; }

        public void ValidateMandatoryFields()
        {
            errorMsgList = new List<uMessage>();

            if (string.IsNullOrWhiteSpace(FirstName))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Vendor Name is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(LastName))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Vendor Type Value is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(ContactNo))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Contact No is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(EmailId))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Email Id is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(DesignationValue))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Designation Value is mandatory." });
            }
        }
    }
}

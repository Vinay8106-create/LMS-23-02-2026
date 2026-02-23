using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using LMS.Constants;
using System.Collections.ObjectModel;
using static LMS.Constants.MasterConstants;

namespace Master.Domain
{
    public class Vendor : BaseEntity
    {
        public long Id { get; set; }
        public long AddressId { get; set; }
        public string? VendorRefNo { get; set; }
        public string VendorName { get; set; }
        public string ContactNo { get; set; }
        public string? AlternativeContactNo { get; set; }
        public string? EmailId { get; set; }
        public string? Website { get; set; }
        public string TinNumber { get; set; }
        public int VendorTypeId { get; set; } = MasterConstants.Vendor.VendorTypeId;
        public string VendorTypeValue { get; set; }
        public virtual ConfigValue? VendorType { get; set; }
        public int VendorSubTypeId { get; set; } = MasterConstants.Vendor.VendorSubTypeId;
        public string VendorSubTypeValue { get; set; }
        public virtual ConfigValue? VendorSubType { get; set; }
        public int StatusId { get; set; } = CommonConstants.Status.Id;
        public string StatusValue { get; set; }
        public virtual ConfigValue? Status { get; set; }

        public virtual Address? Address { get; set; }
        public virtual Collection<VendorBankDetail>? VendorBankDetail { get; set; }

        public void ValidateMandatoryFields()
        {
            errorMsgList = new List<uMessage>();

            if (string.IsNullOrWhiteSpace(VendorName))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Vendor Name is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(ContactNo))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Contact No is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(VendorTypeValue))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Vendor Type Value is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(VendorSubTypeValue))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Vendor SubType Value is mandatory." });
            }

            if (string.IsNullOrWhiteSpace(TinNumber))
            {
                errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Tin Number is mandatory." });
            }
        }
    }
}

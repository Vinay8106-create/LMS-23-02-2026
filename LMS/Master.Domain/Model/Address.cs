using Galaxy.Domain.Models;
using LMS.Constants;

namespace Master.Domain

{
    public class Address : BaseEntity
    {
        public long Id { get; set; }
        public string Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? Line3 { get; set; }
        public int ProvinceId { get; set; } = MasterConstants.Address.ProvinceId;
        public string? ProvinceValue { get; set; }
        public virtual ConfigValue? Province { get; set; }
        public int IsLandId { get; set; } = MasterConstants.Address.IsLandId;
        public string? IsLandValue { get; set; }
        public virtual ConfigValue? IsLand { get; set; }
        public int VillageId { get; set; } = MasterConstants.Address.VillageId;
        public string? VillageValue { get; set; }
        public virtual ConfigValue? Village { get; set; }
        public int LocationId { get; set; } = MasterConstants.Address.LocationId;
        public string? LocationValue { get; set; }
        public virtual ConfigValue? Location { get; set; }
        public int AreaId { get; set; } = MasterConstants.Address.AreaId;
        public string? AreaValue { get; set; }
        public virtual ConfigValue? Area { get; set; }
        public string? PostBoxNo { get; set; }

        public void ValidateMandatoryFields(bool baseValidation = false, bool HigherLevelValidation = false)
        {
            if (baseValidation)
            {
                if (string.IsNullOrEmpty(Line1))
                    errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Line 1 is mandatory." });
                
                if (string.IsNullOrEmpty(Line2))
                    errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Line 2 is mandatory." });
                
            }
            if (HigherLevelValidation)
            {
                if (string.IsNullOrEmpty(AreaValue))
                    errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Area is mandatory." });
                
                if (string.IsNullOrEmpty(LocationValue))
                    errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Location is mandatory." });
                
                if (string.IsNullOrEmpty(VillageValue))
                    errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Village is mandatory." });

                if (string.IsNullOrEmpty(IsLandValue))
                    errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "IsLand is mandatory." });

                if (string.IsNullOrEmpty(ProvinceValue))
                    errorMsgList.Add(new uMessage() { MsgType = messageType.Error, Msg = "Province is mandatory." });
            }
        }
    }
}

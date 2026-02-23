using Galaxy.Domain.Models;
using ITGAdmin.Constant.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance.Domain
{
    public class RemittanceAllocationBatchMessage:BaseEntity
    {
        public long Id { get; set; }
        public long RemittanceAllocationBatchId { get; set; }
        public int MessageTypeId { get; set; } = ConfigurationConstant.Message.MessageType.Id;
        public string? MessageTypeValue { get; set; }
        //public virtual ConfigValue? MessageType { get; set; }
        public int MessageCode { get; set; }
        public string? Message { get; set; }
        public virtual RemittanceAllocationBatch? RemittanceAllocationBatch { get; set; }

    }
}

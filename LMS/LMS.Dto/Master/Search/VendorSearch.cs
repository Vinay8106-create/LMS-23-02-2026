using Galaxy.Dto;

namespace LMS.Dto
{
    public class VendorSearch : BaseSearch
    {
        [FilterMapping("VendorViewModel.VendorRefNo", Operation = FilterOperation.Contains)]
        public string? VendorRefNo { get; set; }

        [FilterMapping("VendorViewModel.VendorName", Operation = FilterOperation.Contains)]
        public string? VendorName { get; set; }

        [FilterMapping("VendorViewModel.ContactNo", Operation = FilterOperation.Contains)]
        public string? ContactNo { get; set; }

        [FilterMapping("VendorViewModel.EmailId", Operation = FilterOperation.Contains)]
        public string? EmailId { get; set; }

        [FilterMapping("VendorViewModel.TinNumber", Operation = FilterOperation.Contains)]
        public string? TinNumber { get; set; }

        [FilterMapping("VendorViewModel.WebSite", Operation = FilterOperation.Contains)]
        public string? WebSite { get; set; }

        [FilterMapping("VendorViewModel.Status", Operation = FilterOperation.Contains)]
        public string? Status { get; set; }

        [FilterMapping("VendorViewModel.VendorType", Operation = FilterOperation.Contains)]
        public string? VendorType { get; set; }

        [FilterMapping("VendorViewModel.VendorSubType", Operation = FilterOperation.Contains)]
        public string? VendorSubType { get; set; }

    }
    public class VendorSearchResults
    {
        [SortableField("VendorViewModel.VendorId", IsDefaultSort = true)]
        public long VendorId { get; set; }

        [SortableField("VendorViewModel.VendorRefNo")]
        public string? VendorRefNo { get; set; }

        [SortableField("VendorViewModel.VendorName")]
        public string? VendorName { get; set; }

        [SortableField("VendorViewModel.ContactNo")]
        public string? ContactNo { get; set; }

        [SortableField("VendorViewModel.EmailId")]
        public string? EmailId { get; set; }

        [SortableField("VendorViewModel.TinNumber")]
        public string? TinNumber { get; set; }

        [SortableField("VendorViewModel.WebSite")]
        public string? WebSite { get; set; }

        [SortableField("VendorViewModel.Status")]
        public string? Status { get; set; }

        [SortableField("VendorViewModel.VendorType")]
        public string? VendorType { get; set; }

        [SortableField("VendorViewModel.VendorSubType")]
        public string? VendorSubType { get; set; }
    }
}
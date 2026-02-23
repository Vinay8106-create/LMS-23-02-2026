using Galaxy.Dto;

namespace LMS.Dto
{
    public class CustomerSearch : BaseSearch
    {
        [FilterMapping("CustomerViewModel.CustomerRefNo", Operation = FilterOperation.Contains)]
        public string? CustomerRefNo { get; set; }

        [FilterMapping("CustomerViewModel.CustomerName", Operation = FilterOperation.Contains)]
        public string? CustomerName { get; set; }

        [FilterMapping("CustomerViewModel.ContactNo", Operation = FilterOperation.Contains)]
        public string? ContactNo { get; set; }

        [FilterMapping("CustomerViewModel.EmailId", Operation = FilterOperation.Contains)]
        public string? EmailId { get; set; }

        [FilterMapping("CustomerViewModel.Status", Operation = FilterOperation.Contains)]
        public string? Status { get; set; }

    }
    public class CustomerSearchResults
    {
        [SortableField("CustomerViewModel.CustomerId", IsDefaultSort = true)]
        public long CustomerId { get; set; }

        [SortableField("CustomerViewModel.CustomerRefNo")]
        public string? CustomerRefNo { get; set; }

        [SortableField("CustomerViewModel.CustomerName")]
        public string? CustomerName { get; set; }

        [SortableField("CustomerViewModel.ContactNo")]
        public string? ContactNo { get; set; }

        [SortableField("CustomerViewModel.EmailId")]
        public string? EmailId { get; set; }

        [SortableField("CustomerViewModel.Status")]
        public string? Status { get; set; }
    }
}


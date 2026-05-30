using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Validation;

namespace LibraryManagementSystem.Models
{
    public class DeleteBorrowingRecords
    {
        [ValidateNever]
        public IEnumerable<BorrowingRecord> Records { get; set; }
        public int RecordId { get; set; }
    }
}

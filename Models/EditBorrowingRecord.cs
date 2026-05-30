using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LibraryManagementSystem.Models
{
    public class EditBorrowingRecord
    {
        [ValidateNever]
        public DateTime ReturnedDate { get; set; }
        public bool IsReturned { get; set; }
    }
}

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LibraryManagementSystem.Models
{
    public class BorrowingRecord
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        [ValidateNever]
        public Book Book { get; set; }
        public string MemberId { get; set; }

        [ValidateNever]
        public Member Member { get; set; }

        public DateTime BorrowedDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public bool IsReturned { get; set; }
    }

}

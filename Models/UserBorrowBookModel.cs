using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Validation;

namespace LibraryManagementSystem.Models
{
    public class UserBorrowBookModel
    {
        [ValidateNever]
        public IEnumerable<Book> Books { get; set; }

        public int BookId { get; set; }
        public string MemberId { get; set; }
    }
}

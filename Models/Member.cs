using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace LibraryManagementSystem.Models
{
    public class Member: IdentityUser 
    {
        public string FullName { get; set; }

        public DateTime MemberSince { get; set; }

        [ValidateNever]
        public ICollection<BorrowingRecord> BorrowingRecords { get; set; }
    }
}

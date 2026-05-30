using Microsoft.Identity.Client;

namespace LibraryManagementSystem.Models
{
    public class EditMemberViewModel
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }

        public string PhoneNumber { get; set; }
    }
}

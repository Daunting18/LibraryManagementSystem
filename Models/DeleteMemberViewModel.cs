namespace LibraryManagementSystem.Models
{
    public class DeleteMemberViewModel
    {
        public IEnumerable <Member> Members { get; set; }
        public string SelectedMemberId { get; set; }
    }
}

namespace LibraryManagementSystem.Models
{
    public class DeleteBookViewModel
    {
        public IEnumerable<Book> Books { get; set; }
        public int SelectedBookId { get; set; }
    }
}

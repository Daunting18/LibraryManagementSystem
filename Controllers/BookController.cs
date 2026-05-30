using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.EntityFrameworkCore;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;
using AspNetCoreGeneratedDocument;
namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles ="Admin")]
    public class BookController : Controller
    {

        private readonly ApplicationDbContext _db;
        private readonly UserManager<Member> _userManager;

        public BookController(ApplicationDbContext db, UserManager<Member> userManager)
        {
            _db = db;
            _userManager = userManager;

        }

        [HttpGet]
        public IActionResult InsertBook()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> InsertBook(Book book)
        {
            if (!ModelState.IsValid)
                return View(book);

            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");

        }

        [HttpGet]
        [AllowAnonymous]
        public async Task <IActionResult> ViewBook()
        {

            var turn_existing_books_to_list = await _db.Books.ToListAsync();
            var user = await _userManager.GetUserAsync(User);
            var borrow_user = new UserBorrowBookModel
            {
                Books = turn_existing_books_to_list,
                MemberId = user.Id
            };


            if (User.IsInRole("Admin"))
            {
                return View(borrow_user);
            }
            
            return View(borrow_user);
        }

        [HttpGet]

        public IActionResult EditBook(int id)
        {
            var book = _db.Books.Find(id);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task <IActionResult> EditBook(Book book)
        {
            if (!ModelState.IsValid)
                return View(book);

            _db.Books.Update(book);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");

        }

        [HttpGet]
        
        public IActionResult DeleteBook(int id)
        {
            var model = new DeleteBookViewModel
            {
                Books = _db.Books.Where(x => x.Id == id).ToList(),
                SelectedBookId = id
            };
            return View(model);

        }

        [HttpPost]
        [ActionName("DeleteBook")]
        [ValidateAntiForgeryToken]
        
        public async Task <IActionResult> DeleteBook2(int id)
        {
            var delete_book = await _db.Books.FindAsync(id);

            _db.Books.Remove(delete_book);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> BorrowBook(int id, string member_id)
        {
            var user = await _userManager.FindByIdAsync(member_id);
            var borrow_book = new UserBorrowBookModel
            {
                MemberId = member_id,
                Books = await _db.Books.Where(x => x.Id == id).ToListAsync(),
                BookId = id
            };
            return View(borrow_book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> BorrowBook(UserBorrowBookModel record)
        {
            var new_record = new BorrowingRecord
            {
                MemberId = record.MemberId,
                BookId = record.BookId,
                BorrowedDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                IsReturned = false
            };

            var find_book = await _db.Books.Where(x => x.Id == record.BookId).FirstOrDefaultAsync();

            if (find_book.AvailableCopies <= 0)
            {
                ModelState.AddModelError(string.Empty, "NO MORE COPIES LEFT");
                return View(record);
            }
            find_book.AvailableCopies--;

            _db.BorrowingRecords.Add(new_record);
            _db.Books.Update(find_book);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
            
        }
    }
}

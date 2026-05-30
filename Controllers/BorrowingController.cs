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
using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Headers;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowingController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<Member> _userManager;

        public BorrowingController(ApplicationDbContext db, UserManager<Member> userManager)
        {
            _db = db;
            _userManager = userManager;

        }

        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task <IActionResult> BorrowingRecords()
        {
            var records = await _db.BorrowingRecords.ToListAsync();
            return View(records);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Edit(int id)
        {
            var boolOptions = new List<SelectListItem>
            {
                new SelectListItem {Text = "True", Value ="true"},
                new SelectListItem {Text = "False", Value ="false" }
            };
            ViewBag.IsReturned = boolOptions;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Edit")]

        public async Task<IActionResult> Edit2(EditBorrowingRecord edit,int id)
        {
            if (!ModelState.IsValid)
            {
                return View(edit);
            }

            var find = await _db.BorrowingRecords.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (!edit.IsReturned)
            {
                return RedirectToAction("Index", "Home");
            }

            find.IsReturned = edit.IsReturned;
            find.ReturnedDate = DateTime.Now;

            _db.BorrowingRecords.Update(find);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]

        public async Task<IActionResult> Delete(int id)
        {
            var chosen = await _db.BorrowingRecords.Where(x => x.Id == id).ToListAsync();

            var list = new DeleteBorrowingRecords
            {
                Records = chosen,
                RecordId = id
            };

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]

        public async Task<IActionResult> Delete2(int id)
        {
            var find = await _db.BorrowingRecords.Where(x => x.Id == id).FirstOrDefaultAsync();
            var find_book = await _db.BorrowingRecords.Include(b => b.Book).FirstOrDefaultAsync(b => b.Id == id);

            find_book.Book.AvailableCopies++;
            _db.BorrowingRecords.Remove(find);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]

        public async Task<IActionResult> UserRecords()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var userDeets = new UserRecordsViewModel
            {
                BorrowingRecords = await _db.BorrowingRecords.Where(x => x.MemberId == user.Id).Include(x=> x.Book).ToListAsync()
            };
            return View(userDeets);
        }

    }
}

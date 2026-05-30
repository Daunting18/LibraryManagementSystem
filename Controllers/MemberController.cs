using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.ComponentModel.Design;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles ="Admin")]
    public class MemberController : Controller
    {
        private readonly UserManager<Member> _userManager;
        private readonly ApplicationDbContext _db;
        public MemberController(UserManager <Member> userManager, ApplicationDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }
        public async Task <IActionResult> ListOfMembers()
        {
            var list_of_members = await _userManager.GetUsersInRoleAsync("User");
            return View(list_of_members);
        }

        [HttpGet] 
        public async Task<IActionResult> EditMember(string member_id)
        {
            var find_memberid = await _userManager.FindByIdAsync(member_id);

            var edit_model = new EditMemberViewModel
            {
                Id = member_id,
                FullName = find_memberid.FullName,
                PhoneNumber = find_memberid.PhoneNumber,
                UserName = find_memberid.UserName
            };
            return View(edit_model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task <IActionResult> EditMember(EditMemberViewModel member)
        {
            if (!ModelState.IsValid)
                return View(member);

            var find_user = await _userManager.FindByIdAsync(member.Id);

            if (find_user == null)
            {
                return View(member);
            }
            find_user.UserName = member.UserName;
            find_user.FullName = member.FullName;

            await _userManager.SetPhoneNumberAsync(find_user, member.PhoneNumber);

            var result = await _userManager.UpdateAsync(find_user);

            if (!result.Succeeded)
            {
                foreach (var errors in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, errors.Description);
                    return View(member);
                }
            }
    
            return RedirectToAction("Index", "Home");
     
        }


        [HttpGet]
        public async Task <IActionResult> DeleteMember(string member_id)
        {
            var selected_member = new DeleteMemberViewModel
            {
                Members = _userManager.Users.Where(mem => mem.Id == member_id).ToList(),
                SelectedMemberId = member_id
            };
            return View(selected_member);
        }

        [HttpPost]
        [ActionName("DeleteMember")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteMember2(string member_id)
        {
            var find_user = await _userManager.FindByIdAsync(member_id);

            if (find_user == null)
            {
                return RedirectToAction("Privacy", "Home");
            }

            var result = await _userManager.DeleteAsync(find_user);

            if (!result.Succeeded)
                return RedirectToAction("ListOfMembers", "Member");

            return RedirectToAction("Index", "Home");

        }
    }
}
  
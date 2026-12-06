using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class BroadCastController : Controller
    {
        private readonly IBroadCastRepository _broadCastRepository;

        public BroadCastController(IBroadCastRepository broadCastRepository)
        {
            _broadCastRepository = broadCastRepository; 
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? pageNo = 1, int? id = null, string? search = null)
        {
            ViewBag.SelectedMenu = "BroadCast";
            ViewBag.SearchTerm = search?.Trim();
            int page = pageNo ?? id ?? 1;
            var list = await GetBroadCastsPageAsync(page, search);
            return View(list);
        }

        [HttpGet]
        public async Task<PartialViewResult> Search(string? search = null, int pageNo = 1)
        {
            var list = await GetBroadCastsPageAsync(pageNo, search);
            return PartialView("~/Views/BroadCast/_BroadCastTable.cshtml", list);
        }

        private async Task<PagedResult<BroadCast>> GetBroadCastsPageAsync(int pageNo, string? search)
        {
            if (pageNo < 1) pageNo = 1;
            var trimmedSearch = search?.Trim();
            return string.IsNullOrWhiteSpace(trimmedSearch)
                ? await _broadCastRepository.GetBroadCastListAsync(pageNo, ConstantHelper.PageSize)
                : await _broadCastRepository.GetBroadCastListAsync(pageNo, ConstantHelper.PageSize, trimmedSearch);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            ViewBag.SelectedMenu = "BroadCast";
            if (id.HasValue && id.Value > 0)
            {
                var broadCast = await _broadCastRepository.GetBroadByIdAsync(id.Value) ?? new BroadCast();
                if (broadCast.StartDate == default) broadCast.StartDate = DateTime.Today;
                if (broadCast.EndDate == default) broadCast.EndDate = DateTime.Today;
                return View(broadCast);
            }

            return View(new BroadCast
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BroadCast bc)
        {
            if (bc.StartDate != default && bc.StartDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(nameof(bc.StartDate), "Start Date cannot be in the past.");
            }

            if (bc.EndDate != default && bc.EndDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(nameof(bc.EndDate), "End Date cannot be in the past.");
            }

            if (bc.StartDate != default && bc.EndDate != default && bc.EndDate.Date < bc.StartDate.Date)
            {
                ModelState.AddModelError(nameof(bc.EndDate), "End Date cannot be earlier than Start Date.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.SelectedMenu = "BroadCast";
                return View(bc);
            }

            await _broadCastRepository.InsertUpdateBroadCastAsync(bc);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = bc.BroadCastId > 0 ? "Broadcast updated successfully." : "Broadcast created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id.HasValue && id.Value > 0)
            {
                await _broadCastRepository.DeleteBroadCastAsync(id.Value);
                TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                TempData["Messages"] = "Broadcast deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _broadCastRepository.DeleteBroadCastAsync(id);
            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = "Broadcast deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}

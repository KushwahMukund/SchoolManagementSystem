using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.BroadCastNotification;

namespace SchoolManagementSystem2.Controllers
{
    [Authorize]
    public class BroadCastController : Controller
    {
        private readonly IBroadCastRepository _broadCastRepository;
        private readonly IBroadCastNotificationService? _notificationService;
        private readonly ILogger<BroadCastController>? _logger;

        public BroadCastController(
            IBroadCastRepository broadCastRepository,
            IBroadCastNotificationService? notificationService = null,
            ILogger<BroadCastController>? logger = null)
        {
            _broadCastRepository = broadCastRepository;
            _notificationService = notificationService;
            _logger = logger;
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

            bool isNewBroadCast = bc.BroadCastId == 0;
            int savedId = await _broadCastRepository.InsertUpdateBroadCastAsync(bc);
            if (isNewBroadCast && bc.BroadCastId == 0 && savedId > 0)
            {
                bc.BroadCastId = savedId;
            }

            if (isNewBroadCast && _notificationService != null)
            {
                try
                {
                    var notifyResult = await _notificationService.NotifyBroadCastAsync(bc);
                    if (notifyResult.EmailRecipientCount > 0 && notifyResult.EmailSent)
                    {
                        TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
                        TempData["Messages"] = $"Broadcast created successfully. Live notification and email sent to {notifyResult.EmailRecipientCount} recipient(s).";
                        return RedirectToAction(nameof(Index));
                    }

                    if (notifyResult.EmailRecipientCount > 0 && !notifyResult.EmailSent && !string.IsNullOrWhiteSpace(notifyResult.EmailError))
                    {
                        TempData["MessageCode"] = MessageCodeEnum.Warning.GetHashCode();
                        TempData["Messages"] = $"Broadcast created and live notification sent, but email delivery failed: {notifyResult.EmailError}";
                        return RedirectToAction(nameof(Index));
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "Broadcast saved, but notification dispatch failed.");
                }
            }

            TempData["MessageCode"] = MessageCodeEnum.Success.GetHashCode();
            TempData["Messages"] = isNewBroadCast ? "Broadcast created successfully." : "Broadcast updated successfully.";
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

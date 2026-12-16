using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.BroadCastNotification;

namespace SchoolManagementSystem2.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class BroadCastsController : ControllerBase
    {
        private readonly IBroadCastRepository _broadCastRepository;
        private readonly IBroadCastNotificationService? _notificationService;

        public BroadCastsController(
            IBroadCastRepository broadCastRepository,
            IBroadCastNotificationService? notificationService = null)
        {
            _broadCastRepository = broadCastRepository;
            _notificationService = notificationService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<BroadCast>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBroadCasts(
            [FromQuery] int pageNo = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null)
        {
            if (pageNo < 1) pageNo = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var trimmed = search?.Trim();
            var result = string.IsNullOrWhiteSpace(trimmed)
                ? await _broadCastRepository.GetBroadCastListAsync(pageNo, pageSize)
                : await _broadCastRepository.GetBroadCastListAsync(pageNo, pageSize, trimmed);

            return Ok(result);
        }

        [HttpGet("active")]
        [ProducesResponseType(typeof(List<BroadCast>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveBroadCasts()
        {
            var messages = await _broadCastRepository.GetBroadCastMessageAsync() ?? new List<BroadCast>();
            return Ok(messages);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(BroadCast), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBroadCastById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "BroadCast ID must be greater than zero." });
            }

            var broadCast = await _broadCastRepository.GetBroadByIdAsync(id);
            if (broadCast == null || broadCast.BroadCastId == 0)
            {
                return NotFound(new { Message = $"Broadcast with ID {id} was not found." });
            }

            return Ok(broadCast);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateBroadCast([FromBody] BroadCast broadCast)
        {
            ValidateBroadCastDates(broadCast);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            broadCast.BroadCastId = 0;
            int savedId = await _broadCastRepository.InsertUpdateBroadCastAsync(broadCast);
            if (savedId > 0)
            {
                broadCast.BroadCastId = savedId;
            }

            BroadCastNotificationResult? notificationResult = null;
            if (_notificationService != null)
            {
                notificationResult = await _notificationService.NotifyBroadCastAsync(broadCast);
            }

            return CreatedAtAction(nameof(GetBroadCastById), new { id = broadCast.BroadCastId }, new
            {
                BroadCast = broadCast,
                Notification = notificationResult
            });
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(BroadCast), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateBroadCast(int id, [FromBody] BroadCast broadCast)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "BroadCast ID must be greater than zero." });
            }

            broadCast.BroadCastId = id;
            ValidateBroadCastDates(broadCast);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _broadCastRepository.InsertUpdateBroadCastAsync(broadCast);
            return Ok(broadCast);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteBroadCast(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { Message = "BroadCast ID must be greater than zero." });
            }

            int rowsAffected = await _broadCastRepository.DeleteBroadCastAsync(id);
            if (rowsAffected == 0)
            {
                return NotFound(new { Message = $"Broadcast with ID {id} was not found." });
            }

            return NoContent();
        }

        private void ValidateBroadCastDates(BroadCast bc)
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
        }
    }
}

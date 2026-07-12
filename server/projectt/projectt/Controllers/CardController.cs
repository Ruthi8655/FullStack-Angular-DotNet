using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using projectt.BLL.Interfaces;
using projectt.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace projectt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardController : ControllerBase
    {
        private readonly ICardService _cardService;
        public CardController(ICardService cardService) => _cardService = cardService;

        [Authorize]
        [HttpPost("bulk")]
        public async Task<IActionResult> AddCardsRange([FromBody] List<CardDTO> cards)
        {
            if (cards == null || cards.Count == 0) return BadRequest("No cards provided");
            await _cardService.AddCardsRange(cards);
            return Ok();
        }

        [Authorize]
        [HttpPost("confirm/{userId}")]
        public async Task<IActionResult> ConfirmPurchase(int userId)
        {
            await _cardService.ConfirmPurchase(userId);
            return Ok(new { message = "Purchase confirmed successfully" });
        }

        [Authorize]
        [HttpGet("drafts/{userId}")]
        public async Task<IActionResult> GetUserDrafts(int userId)
        {
            var drafts = await _cardService.GetUserDrafts(userId);
            return Ok(drafts);
        }

        // הפונקציה החדשה למחיקה!
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _cardService.DeleteCard(id); // וודאי שיש לך פונקציה כזו ב-Service
            if (result) return Ok();
            return NotFound();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _cardService.Get());
    }
}
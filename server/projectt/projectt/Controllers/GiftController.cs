using Microsoft.AspNetCore.Mvc;
using projectt.BLL.Interfaces;
using projectt.DTO;
using projectt.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace projectt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GiftController : ControllerBase
    {
        private readonly IGiftService _giftService;
        public GiftController(IGiftService giftService) => _giftService = giftService;

        [HttpGet]
        public async Task<ActionResult<List<GiftDTO>>> Get([FromQuery] string? name, [FromQuery] string? donorName, [FromQuery] int? minPurchasers)
        {
            var gifts = await _giftService.Get(name, donorName, minPurchasers);
            return Ok(gifts);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Gift>> GetId(int id) => Ok(await _giftService.GetById(id));

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] GiftDTO gift)
        {
            await _giftService.Add(gift);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] GiftDTO gift)
        {
            gift.Id = id;
            await _giftService.Update(gift);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _giftService.Delete(id);
            return Ok();
        }

        [HttpPost("draw/{id}")]
        public async Task<ActionResult<User>> DrawWinner(int id)
        {
            try { return Ok(await _giftService.RunDraw(id)); }
            catch (System.Exception ex) { return BadRequest(new { message = ex.Message }); }
        }
    }
}
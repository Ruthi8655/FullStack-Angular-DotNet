using Microsoft.AspNetCore.Mvc;
using projectt.BLL.Interfaces;
using projectt.DTO;
using projectt.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace projectt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        //Ctor
        public UserController(IUserService userService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        //Get
        [HttpGet]
        public async Task<ActionResult<List<User>>> Get()
        {
            var list = await _userService.Get();
            return Ok(list);
        }

        //GetById
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            var b = await _userService.GetById(id);
            if (b == null)
                return NotFound();
            return Ok(b);
        }

        //Delete
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _userService.Delete(id);
            return NoContent();
        }

        //Update
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> Update(int id, [FromBody] User user)
        {
            if (id != user.Id)
                return BadRequest();

            var updated = await _userService.Update(id, user);
            return Ok(updated);
        }
    }
}
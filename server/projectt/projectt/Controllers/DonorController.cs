using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using projectt.BLL.Interfaces;
using projectt.Models;
using projectt.DTO;
using Microsoft.AspNetCore.Mvc;

namespace projectt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonorController : ControllerBase
    {
        private readonly IDonorService _donorService;

        public DonorController(IDonorService donorService)
        {
            _donorService = donorService ?? throw new ArgumentNullException(nameof(donorService));
        }

        [HttpGet]
        public async Task<ActionResult<List<DonorDTO>>> Get()
        {
            var list = await _donorService.Get();
            var dtoList = list.Select(d => new DonorDTO
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Email = d.Email,
                Phone = d.Phone,
                LogoURL = d.LogoURL // <--- השורה החסרה שצריך להוסיף
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DonorDTO>> GetById(int id)
        {
            var d = await _donorService.GetById(id);
            if (d == null) return NotFound();

            var dto = new DonorDTO
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                Email = d.Email,
                Phone = d.Phone
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult> Add([FromBody] DonorDTO donorDto)
        {
            var donor = new Donor
            {
                FirstName = donorDto.FirstName,
                LastName = donorDto.LastName,
                Email = donorDto.Email,
                Phone = donorDto.Phone,
                LogoURL = donorDto.LogoURL // <--- השורה החסרה שצריך להוסיף
            };

            await _donorService.Add(donor);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _donorService.Delete(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] DonorDTO donorDto)
        {
            if (id != donorDto.Id) return BadRequest();

            var donor = new Donor
            {
                Id = donorDto.Id,
                FirstName = donorDto.FirstName,
                LastName = donorDto.LastName,
                Email = donorDto.Email,
                Phone = donorDto.Phone,
                LogoURL = donorDto.LogoURL 
            };

            await _donorService.Update(donor);
            return Ok();
        }
    }
}
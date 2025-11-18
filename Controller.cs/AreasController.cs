using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RafineryQualityManamentSystemAPI.Data;
using RafineryQualityManamentSystemAPI.Models;
using RafineryQualityManamentSystemAPI.Models.DTOs;

namespace RafineryQualityManamentSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AreasController : ControllerBase
    {
        private readonly RafineryContext _context;

        public AreasController(RafineryContext context)
        {
            _context = context;
        }

        // ✅ GET: api/areas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AreaDto>>> GetAreas()
        {
            try
            {
                var areas = await _context.Areas
                    .Select(a => new AreaDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Description = a.Description
                    })
                    .ToListAsync();

                return Ok(areas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server xətası baş verdi: {ex.Message}");
            }
        }

        // ✅ GET: api/areas/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AreaDto>> GetArea(int id)
        {
            try
            {
                var area = await _context.Areas
                    .Select(a => new AreaDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Description = a.Description
                    })
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (area == null)
                    return NotFound($"ID-si {id} olan ərazi tapılmadı.");

                return Ok(area);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server xətası baş verdi: {ex.Message}");
            }
        }

        // ✅ POST: api/areas
        [HttpPost]
        public async Task<ActionResult<AreaDto>> CreateArea([FromBody] AreaCreateDto dto)
        {
            if (dto == null)
                return BadRequest("Məlumat boşdur.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Ərazi adı boş ola bilməz.");

            try
            {
                var newArea = new Area
                {
                    Name = dto.Name.Trim(),
                    Description = dto.Description
                };

                _context.Areas.Add(newArea);
                await _context.SaveChangesAsync();

                var result = new AreaDto
                {
                    Id = newArea.Id,
                    Name = newArea.Name,
                    Description = newArea.Description
                };

                return CreatedAtAction(nameof(GetArea), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server xətası baş verdi: {ex.Message}");
            }
        }

        // ✅ PUT: api/areas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArea(int id, [FromBody] AreaUpdateDto dto)
        {
            if (dto == null)
                return BadRequest("Məlumat boşdur.");

            if (id != dto.Id)
                return BadRequest("ID uyğun gəlmir.");

            try
            {
                var area = await _context.Areas.FindAsync(id);
                if (area == null)
                    return NotFound($"ID-si {id} olan ərazi tapılmadı.");

                area.Name = dto.Name.Trim();
                area.Description = dto.Description;

                await _context.SaveChangesAsync();

                return Ok(new AreaDto
                {
                    Id = area.Id,
                    Name = area.Name,
                    Description = area.Description
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server xətası baş verdi: {ex.Message}");
            }
        }

        // ✅ DELETE: api/areas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArea(int id)
        {
            try
            {
                var area = await _context.Areas.FindAsync(id);
                if (area == null)
                    return NotFound($"ID-si {id} olan ərazi tapılmadı.");

                _context.Areas.Remove(area);
                await _context.SaveChangesAsync();

                return Ok($"ID-si {id} olan ərazi uğurla silindi.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server xətası baş verdi: {ex.Message}");
            }
        }
    }
}

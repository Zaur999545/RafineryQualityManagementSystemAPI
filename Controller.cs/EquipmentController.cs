using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using RafineryQualityManamentSystemAPI.Data;
using RafineryQualityManamentSystemAPI.Models;
using RafineryQualityManamentSystemAPI.Models.DTOs;

namespace RafineryQualityManamentSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentsController : ControllerBase
    {
        private readonly RafineryContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<EquipmentsController> _logger;

        public EquipmentsController(RafineryContext context, IMapper mapper, ILogger<EquipmentsController> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        // ✅ GET: api/equipments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EquipmentDto>>> GetEquipments()
        {
            try
            {
                var equipments = await _context.Equipments
                    .Include(e => e.Area)
                    .ToListAsync();

                var dtoList = equipments.Select(e => new EquipmentDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    AreaId = e.AreaId,
                    AreaName = e.Area?.Name
                }).ToList();

                return Ok(dtoList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Avadanlıqlar siyahısı alınarkən xəta baş verdi.");
                return StatusCode(500, "Server xətası baş verdi.");
            }
        }

        // ✅ GET: api/equipments/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentDto>> GetEquipment(int id)
        {
            try
            {
                var equipment = await _context.Equipments
                    .Include(e => e.Area)
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (equipment == null)
                    return NotFound($"ID-si {id} olan avadanlıq tapılmadı.");

                var dto = _mapper.Map<EquipmentDto>(equipment);
                dto.AreaName = equipment.Area?.Name;

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID-si {id} olan avadanlıq alınarkən xəta baş verdi.");
                return StatusCode(500, "Server xətası baş verdi.");
            }
        }

        // ✅ POST: api/equipments
        [HttpPost]
        public async Task<ActionResult<EquipmentDto>> CreateEquipment([FromBody] EquipmentDto equipmentDto)
        {
            if (equipmentDto == null)
                return BadRequest("Avadanlıq məlumatı boş ola bilməz.");

            try
            {
                var area = await _context.Areas.FindAsync(equipmentDto.AreaId);
                if (area == null)
                    return BadRequest($"ID-si {equipmentDto.AreaId} olan sahə mövcud deyil.");

                var equipment = _mapper.Map<Equipment>(equipmentDto);
                _context.Equipments.Add(equipment);
                await _context.SaveChangesAsync();

                var createdDto = _mapper.Map<EquipmentDto>(equipment);
                createdDto.AreaName = area.Name;

                return CreatedAtAction(nameof(GetEquipment), new { id = createdDto.Id }, createdDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Avadanlıq yaradılarkən xəta baş verdi.");
                return StatusCode(500, "Server xətası baş verdi.");
            }
        }

        // ✅ PUT: api/equipments/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEquipment(int id, [FromBody] EquipmentDto equipmentDto)
        {
            if (id != equipmentDto.Id)
                return BadRequest("ID uyğun gəlmir.");

            try
            {
                var existing = await _context.Equipments.FindAsync(id);
                if (existing == null)
                    return NotFound($"ID-si {id} olan avadanlıq tapılmadı.");

                _mapper.Map(equipmentDto, existing);
                await _context.SaveChangesAsync();

                var updatedDto = _mapper.Map<EquipmentDto>(existing);
                updatedDto.AreaName = (await _context.Areas.FindAsync(existing.AreaId))?.Name;

                return Ok(updatedDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Avadanlıq yenilənərkən xəta baş verdi.");
                return StatusCode(500, "Server xətası baş verdi.");
            }
        }

        // ✅ DELETE: api/equipments/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEquipment(int id)
        {
            try
            {
                var equipment = await _context.Equipments.FindAsync(id);
                if (equipment == null)
                    return NotFound($"ID-si {id} olan avadanlıq tapılmadı.");

                _context.Equipments.Remove(equipment);
                await _context.SaveChangesAsync();

                return Ok($"ID-si {id} olan avadanlıq uğurla silindi.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Avadanlıq silinərkən xəta baş verdi.");
                return StatusCode(500, "Server xətası baş verdi.");
            }
        }
    }
}

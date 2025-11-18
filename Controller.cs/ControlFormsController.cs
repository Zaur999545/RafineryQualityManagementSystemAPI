using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RafineryQualityManamentSystemAPI.Data;
using RafineryQualityManamentSystemAPI.Models;
using RafineryQualityManamentSystemAPI.Models.DTOs;

namespace RafineryQualityManamentSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ControlFormsController : ControllerBase
    {
        private readonly RafineryContext _context;

        public ControlFormsController(RafineryContext context)
        {
            _context = context;
        }

        // ✅ GET: api/ControlForms
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ControlFormDto>>> GetControlForms()
        {
            var forms = await _context.ControlForms
                .Include(f => f.Equipments)  // Equipment collection ilə many-to-many
                .Select(f => new ControlFormDto
                {
                    Id = f.Id,
                    FormName = f.FormName,   // Title → FormName
                    EquipmentIds = f.Equipments != null ? f.Equipments.Select(e => e.Id).ToList() : new List<int>(),
                    EquipmentNames = f.Equipments != null ? f.Equipments.Select(e => e.Name).ToList() : new List<string>()
                })
                .ToListAsync();

            return Ok(forms);
        }

        // ✅ GET: api/ControlForms/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ControlFormDto>> GetControlForm(int id)
        {
            var form = await _context.ControlForms
                .Include(f => f.Equipments)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (form == null)
                return NotFound($"ID-si {id} olan ControlForm tapılmadı.");

            return Ok(new ControlFormDto
            {
                Id = form.Id,
                FormName = form.FormName,
                EquipmentIds = form.Equipments != null ? form.Equipments.Select(e => e.Id).ToList() : new List<int>(),
                EquipmentNames = form.Equipments != null ? form.Equipments.Select(e => e.Name).ToList() : new List<string>()
            });
        }

        // ✅ POST: api/ControlForms
        [HttpPost]
        public async Task<ActionResult<ControlFormDto>> CreateControlForm([FromBody] ControlFormCreateDto dto)
        {
            var equipments = await _context.Equipments
     .Where(e => dto.EquipmentIds.Contains(e.Id))  // EquipmentIds plural
     .ToListAsync();
            var newForm = new ControlForm
            {
                FormName = dto.FormName,
                Equipments = equipments
            };

            _context.ControlForms.Add(newForm);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetControlForm), new { id = newForm.Id }, new ControlFormDto
            {
                Id = newForm.Id,
                FormName = newForm.FormName,
                EquipmentIds = equipments.Select(e => e.Id).ToList(),
                EquipmentNames = equipments.Select(e => e.Name).ToList()
            });
        }

        // ✅ PUT: api/ControlForms/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateControlForm(int id, [FromBody] ControlFormUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID uyğun gəlmir.");

            var existing = await _context.ControlForms
                .Include(f => f.Equipments)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (existing == null)
                return NotFound($"ID-si {id} olan ControlForm tapılmadı.");

            // Yeni FormName təyin et
            existing.FormName = dto.FormName;

            // Equipments many-to-many update
            var equipments = await _context.Equipments
                .Where(e => dto.EquipmentIds.Contains(e.Id))
                .ToListAsync();
            existing.Equipments = equipments;

            await _context.SaveChangesAsync();

            return Ok(new ControlFormDto
            {
                Id = existing.Id,
                FormName = existing.FormName,
                EquipmentIds = equipments.Select(e => e.Id).ToList(),
                EquipmentNames = equipments.Select(e => e.Name).ToList()
            });
        }

        // ✅ DELETE: api/ControlForms/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteControlForm(int id)
        {
            var form = await _context.ControlForms.FindAsync(id);
            if (form == null)
                return NotFound($"ID-si {id} olan ControlForm tapılmadı.");

            _context.ControlForms.Remove(form);
            await _context.SaveChangesAsync();

            return Ok($"ControlForm ID={id} uğurla silindi.");
        }
    }
}

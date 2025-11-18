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
    public class QualityReportsController : ControllerBase
    {
        private readonly RafineryContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<QualityReportsController> _logger;

        public QualityReportsController(RafineryContext context, IMapper mapper, ILogger<QualityReportsController> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        // ✅ GET: api/QualityReports
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QualityReportDto>>> GetQualityReports()
        {
            try
            {
                var reports = await _context.QualityReports
                    .Include(q => q.Area)
                    .Include(q => q.Equipment)
                    .ToListAsync();

                var reportDtos = reports.Select(r => new QualityReportDto
                {
                    Id = r.Id,
                    ReportTitle = r.ReportName!,
                    Status = r.Status,
                    AreaId = r.AreaId,
                    AreaName = r.Area?.Name,
                    EquipmentId = r.EquipmentId,
                    EquipmentName = r.Equipment?.Name
                }).ToList();

                return Ok(reportDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "QualityReports siyahısı alınarkən xəta baş verdi.");
                return StatusCode(500, "Serverdə xəta baş verdi.");
            }
        }

        // ✅ GET: api/QualityReports/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<QualityReportDto>> GetQualityReport(int id)
        {
            try
            {
                var report = await _context.QualityReports
                    .Include(q => q.Area)
                    .Include(q => q.Equipment)
                    .FirstOrDefaultAsync(q => q.Id == id);

                if (report == null)
                    return NotFound(new { Message = $"ID-si {id} olan hesabat tapılmadı." });

                var dto = _mapper.Map<QualityReportDto>(report);
                dto.AreaName = report.Area?.Name;
                dto.EquipmentName = report.Equipment?.Name;

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"ID-si {id} olan QualityReport alınarkən xəta baş verdi.");
                return StatusCode(500, "Serverdə xəta baş verdi.");
            }
        }

        // ✅ POST: api/QualityReports
        [HttpPost]
        public async Task<IActionResult> CreateQualityReport([FromBody] QualityReportDto dto)
        {
            if (dto == null)
                return BadRequest(new { Message = "Məlumat boş ola bilməz." });

            try
            {
                var area = await _context.Areas.FindAsync(dto.AreaId);
                if (area == null)
                    return BadRequest(new { Message = $"ID-si {dto.AreaId} olan sahə tapılmadı." });

                var equipment = await _context.Equipments.FindAsync(dto.EquipmentId);
                if (equipment == null)
                    return BadRequest(new { Message = $"ID-si {dto.EquipmentId} olan avadanlıq tapılmadı." });

                var report = new QualityReport
                {
                    ReportName = dto.ReportTitle,
                    Status = dto.Status,
                    AreaId = dto.AreaId,
                    EquipmentId = dto.EquipmentId,
                    CreatedAt = DateTime.Now
                };

                _context.QualityReports.Add(report);
                await _context.SaveChangesAsync();

                var createdDto = _mapper.Map<QualityReportDto>(report);
                createdDto.AreaName = area.Name;
                createdDto.EquipmentName = equipment.Name;

                return CreatedAtAction(nameof(GetQualityReport), new { id = report.Id }, createdDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "QualityReport yaradılarkən xəta baş verdi.");
                return StatusCode(500, "Serverdə xəta baş verdi.");
            }
        }

        // ✅ PUT: api/QualityReports/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQualityReport(int id, [FromBody] QualityReportDto dto)
        {
            if (id != dto.Id)
                return BadRequest(new { Message = "ID uyğun gəlmir." });

            try
            {
                var existing = await _context.QualityReports.FindAsync(id);
                if (existing == null)
                    return NotFound(new { Message = $"ID-si {id} olan hesabat tapılmadı." });

                var area = await _context.Areas.FindAsync(dto.AreaId);
                if (area == null)
                    return BadRequest(new { Message = $"ID-si {dto.AreaId} olan sahə tapılmadı." });

                var equipment = await _context.Equipments.FindAsync(dto.EquipmentId);
                if (equipment == null)
                    return BadRequest(new { Message = $"ID-si {dto.EquipmentId} olan avadanlıq tapılmadı." });

                existing.ReportName = dto.ReportTitle;
                existing.Status = dto.Status;
                existing.AreaId = dto.AreaId;
                existing.EquipmentId = dto.EquipmentId;

                await _context.SaveChangesAsync();

                var updatedDto = _mapper.Map<QualityReportDto>(existing);
                updatedDto.AreaName = area.Name;
                updatedDto.EquipmentName = equipment.Name;

                return Ok(updatedDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "QualityReport yenilənərkən xəta baş verdi.");
                return StatusCode(500, "Serverdə xəta baş verdi.");
            }
        }

        // ✅ DELETE: api/QualityReports/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQualityReport(int id)
        {
            try
            {
                var report = await _context.QualityReports.FindAsync(id);
                if (report == null)
                    return NotFound(new { Message = $"ID-si {id} olan hesabat tapılmadı." });

                _context.QualityReports.Remove(report);
                await _context.SaveChangesAsync();

                return Ok(new { Message = $"ID-si {id} olan hesabat uğurla silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "QualityReport silinərkən xəta baş verdi.");
                return StatusCode(500, "Serverdə xəta baş verdi.");
            }
        }
    }
}


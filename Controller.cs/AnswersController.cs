using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RafineryQualityManamentSystemAPI.Data;
using RafineryQualityManamentSystemAPI.Models;
using RafineryQualityManamentSystemAPI.Models.Dtos;


namespace RafineryQualityManamentSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnswersController : ControllerBase
    {
        private readonly RafineryContext _context;

        public AnswersController(RafineryContext context)
        {
            _context = context;
        }

        // GET: api/answers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnswerDto>>> GetAnswers()
        {
            var answers = await _context.Answers
                .Include(a => a.Question)
                    .ThenInclude(q => q!.ControlForm)
                .ToListAsync();

            var dto = answers.Select(a => new AnswerDto
            {
                Id = a.Id,
                Text = a.Text,
                IsCorrect = a.IsCorrect,
                QuestionId = a.QuestionId,
                QuestionText = a.Question?.Text ?? "",
                ControlFormId = a.Question?.ControlFormId ?? 0,
                ControlFormTitle = a.Question?.ControlForm?.FormName ?? ""
            }).ToList();

            return Ok(dto);
        }

        // GET by ID: api/answers/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AnswerDto>> GetAnswerById(int id)
        {
            var answer = await _context.Answers
                .Include(a => a.Question)
                    .ThenInclude(q => q!.ControlForm)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (answer == null)
                return NotFound($"ID-si {id} olan cavab tapılmadı.");

            var dto = new AnswerDto
            {
                Id = answer.Id,
                Text = answer.Text,
                IsCorrect = answer.IsCorrect,
                QuestionId = answer.QuestionId,
                QuestionText = answer.Question?.Text ?? "",
                ControlFormId = answer.Question?.ControlFormId ?? 0,
                ControlFormTitle = answer.Question?.ControlForm?.FormName ?? ""
            };

            return Ok(dto);
        }

        // POST: api/answers
        [HttpPost]
        public async Task<ActionResult<AnswerDto>> CreateAnswer([FromBody] AnswerCreateDto dto)
        {
            // Sualı yoxlayırıq
            var question = await _context.Questions
                .Include(q => q.ControlForm)
                .FirstOrDefaultAsync(q => q.Id == dto.QuestionId);

            if (question == null)
                return BadRequest("Bu ID-li sual mövcud deyil.");

            // Yeni cavab əlavə edirik
            var answer = new Answer
            {
                Text = dto.Text,
                QuestionId = dto.QuestionId,
                IsCorrect = dto.IsCorrect
            };

            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();

            var answerDto = new AnswerDto
            {
                Id = answer.Id,
                Text = answer.Text,
                IsCorrect = answer.IsCorrect,
                QuestionId = question.Id,
                QuestionText = question.Text,
                ControlFormId = question.ControlFormId,
                ControlFormTitle = question.ControlForm?.FormName ?? ""
            };

            return CreatedAtAction(nameof(GetAnswerById), new { id = answer.Id }, answerDto);
        }

        // PUT: api/answers/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<AnswerDto>> UpdateAnswer(int id, [FromBody] AnswerCreateDto dto)
        {
            var existing = await _context.Answers
                .Include(a => a.Question)
                    .ThenInclude(q => q!.ControlForm)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (existing == null)
                return NotFound($"ID-si {id} olan cavab tapılmadı.");

            var question = await _context.Questions
                .Include(q => q.ControlForm)
                .FirstOrDefaultAsync(q => q.Id == dto.QuestionId);

            if (question == null)
                return BadRequest("Bu ID-li sual mövcud deyil.");

            existing.Text = dto.Text;
            existing.IsCorrect = dto.IsCorrect;
            existing.QuestionId = dto.QuestionId;

            await _context.SaveChangesAsync();

            var answerDto = new AnswerDto
            {
                Id = existing.Id,
                Text = existing.Text,
                IsCorrect = existing.IsCorrect,
                QuestionId = question.Id,
                QuestionText = question.Text,
                ControlFormId = question.ControlFormId,
                ControlFormTitle = question.ControlForm?.FormName ?? ""
            };

            return Ok(answerDto);
        }

        // DELETE: api/answers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnswer(int id)
        {
            var existing = await _context.Answers.FindAsync(id);
            if (existing == null)
                return NotFound($"ID-si {id} olan cavab tapılmadı.");

            _context.Answers.Remove(existing);
            await _context.SaveChangesAsync();

            return Ok($"Cavab ID={id} uğurla silindi.");
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RafineryQualityManamentSystemAPI.Data;
using RafineryQualityManamentSystemAPI.Models;
using RafineryQualityManamentSystemAPI.DTOs;

namespace RafineryQualityManamentSystemAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionsController : ControllerBase
    {
        private readonly RafineryContext _context;

        public QuestionsController(RafineryContext context)
        {
            _context = context;
        }

        // GET: api/Questions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuestionDTO>>> GetQuestions()
        {
            var questions = await _context.Questions
                .Include(q => q.ControlForm)
                .Select(q => new QuestionDTO
                {
                    Id = q.Id,
                    Text = q.Text,
                    ControlFormId = q.ControlFormId,
                    ControlFormName = q.ControlForm != null ? q.ControlForm.FormName : null
                })
                .ToListAsync();

            return questions;
        }

        // GET: api/Questions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<QuestionDTO>> GetQuestion(int id)
        {
            var question = await _context.Questions
                .Include(q => q.ControlForm)
                .Select(q => new QuestionDTO
                {
                    Id = q.Id,
                    Text = q.Text,
                    ControlFormId = q.ControlFormId,
                    ControlFormName = q.ControlForm != null ? q.ControlForm.FormName : null
                })
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null) return NotFound();

            return question;
        }

        // POST: api/Questions
        [HttpPost]
        public async Task<ActionResult<QuestionDTO>> CreateQuestion([FromBody] QuestionDTO questionDto)
        {
            var controlForm = await _context.ControlForms.FindAsync(questionDto.ControlFormId);
            if (controlForm == null) return BadRequest("ControlForm mövcud deyil.");

            var question = new Question
            {
                Text = questionDto.Text,
                ControlFormId = questionDto.ControlFormId
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            questionDto.Id = question.Id;
            questionDto.ControlFormName = controlForm.FormName;

            return CreatedAtAction(nameof(GetQuestion), new { id = question.Id }, questionDto);
        }

        // PUT: api/Questions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuestion(int id, [FromBody] QuestionDTO questionDto)
        {
            if (id != questionDto.Id) return BadRequest();

            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound();

            question.Text = questionDto.Text;
            question.ControlFormId = questionDto.ControlFormId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Questions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null) return NotFound();

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

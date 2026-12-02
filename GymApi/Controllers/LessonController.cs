using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;
        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto newlessondto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newlessondto.Name,
                    Trainer = newlessondto.Trainer,
                    DurationMinutes = newlessondto.DurationMinutes,
                    Level = newlessondto.Level,
                    RegTime = DateTime.Now
                };

                _context.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new {message = "Sikeres lesson felvitel", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message, result = "" });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> GetAllLessons()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();
                if (lessons.Count == 0)
                {
                    return NotFound(new {message = "Nincs rögzített lesson az adatbázisban", result = "" });
                }

                return Ok(new {message = "Sikeres lekérdezés", result = lessons });
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message, result = "" });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> GetLessonById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);

                if (lesson == null)
                {
                    return NotFound(new {message = "Nem található lesson a megadott id-vel", result = "" });
                }

                return Ok(new { message = "Sikeres lekérdezés.", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message, result = "" });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
                if (lesson == null)
                {
                    return NotFound(new {message = "Nem található lesson a megadott id-vel", result = "" });
                }
                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return Ok(new {message = "Sikeres törlés", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message, result = "" });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateLesson([FromQuery] Guid id)
        {
            return null;
        }
    }
}

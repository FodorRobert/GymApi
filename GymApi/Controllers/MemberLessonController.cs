using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLessonAssignment([FromBody] AssignLessonDTO assignlessondto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == assignlessondto.MemberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == assignlessondto.LessonId);

                if (member == null || lesson == null)
                {
                    return NotFound(new {message = "Hibás tag vagy lesson id", result = "" });
                }

                var existingLesson = member.Lessons.FirstOrDefault(l => l.Id == assignlessondto.LessonId);
                if (existingLesson == null)
                {
                    return Conflict(new {message = "A megadott összerendelés nem létezik", result = "" });
                }

                member.Lessons.Remove(existingLesson);
                await _context.SaveChangesAsync();

                return Ok(new {message = "Az összerendelés sikeresen törölve", result = assignlessondto });
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message, result = "" });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> GetAllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members.Include(m => m.Lessons).ToListAsync();
                return Ok(new {message = "Sikeres lekérdezés", result = members });
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message, result = "" });
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> GetMemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == id);
                if (member == null)
                {
                    return NotFound(new {message = "Nem található tag a megadott id-val", result = "" });
                }

                return Ok(new {message = "Sikeres lekérdezés", result = member });
            }
            catch (Exception ex)
            {
                return BadRequest(new {message = ex.Message, result = "" });
            }
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] AssignLessonDTO assignlessondto)
        {
            return null;
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_project.Data;
using My_project.Models;

namespace My_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TeacherController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddTeacher(Teacher teacher)
        {
            try
            {
                _context.Teachers.Add(teacher);
                await _context.SaveChangesAsync();
                return Ok("Teacher added successfully!");
            }
            catch (Exception ex) {
                return StatusCode(500, $"An error occurred while saving the teacher: {ex.Message}");
            } 
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTechers()
        {
            try
            {
                var teachers = await _context.Teachers.ToListAsync();
                return Ok(teachers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while retrieving teachers: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeacherById(string id)
        {
            try
            {
                var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);
                if (teacher == null)
                {
                    return NotFound($"Teacher with ID {id} not found.");
                }
                return Ok(teacher);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occured:{ex.Message}");
            }
        }





        }
    }

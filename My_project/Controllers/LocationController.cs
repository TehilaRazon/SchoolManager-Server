using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_project.Data;
using My_project.Models;

namespace My_project.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class LocationController : ControllerBase
    {

        private readonly AppDbContext _context;

        public LocationController(AppDbContext context)
        {
            _context = context;
        }

        //מקבל נתוני מיקום של תלמיד בפורמט DMS ממיר אותם לפורמט דצימלי ושומר במסד הנתונים
        [HttpPost]
        public async Task<IActionResult> ReceiveLocation([FromBody] LocationDto locationData)
        {
            try
            {
                if (locationData == null)
                {
                    return BadRequest("Location data is missing.");
                }

                double decLongitude = ConvertDmsToDec(locationData.Coordinates.Longitude);
                double decLatitude = ConvertDmsToDec(locationData.Coordinates.Latitude);

                var newLocation = new StudentLocation
                {
                    StudentId = locationData.ID,
                    Longitude = decLongitude,
                    Latitude = decLatitude,
                    Timestap = locationData.Time
                };

                await _context.studentLocations.AddAsync(newLocation);
                await _context.SaveChangesAsync();
                return Ok(new { Message = "Location saved successfully!" });

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        //פונקצית עזר לחישוב המרה מתמטית של קואורדינטות
        //נוסחה: Degrees + Minutes/60 + Seconds/3600
        private double ConvertDmsToDec(Coordinate coordinate)
        {
            var resault = coordinate.Degrees + (coordinate.Minutes / 60) + (coordinate.Seconds / 3600);
            return resault;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLocations()
        {
            try
            {
                var locations = await _context.studentLocations.ToListAsync();
                return Ok(locations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while retrieving locations: {ex.Message}");
            }
        }



    }
}

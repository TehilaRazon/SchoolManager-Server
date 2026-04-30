using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace My_project.Models
{
    public class Coordinate
    {
        public double Degrees { get; set; }
        public double Minutes { get; set; }
        public double Seconds { get; set; }
    }

    public class LatAndLongCoordinates
    {
        public Coordinate Longitude { get; set; }
        public Coordinate Latitude { get; set; }
        
    }
     public class LocationDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string ID { get; set; }

        public LatAndLongCoordinates Coordinates { get; set; }
        public DateTime Time { get; set; }

    }
}




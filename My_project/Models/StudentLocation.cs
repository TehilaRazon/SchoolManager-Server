namespace My_project.Models
{
    public class StudentLocation
    {
        public int Id { get; set; }
        public string StudentId { get; set; }

        public double Longitude { get; set; }

        public double Latitude { get; set; }

        public double Year { get; set; }
      
        public DateTime Timestap { get; set; }
    }
}

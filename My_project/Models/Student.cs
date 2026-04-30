using System.ComponentModel.DataAnnotations;

namespace My_project.Models
{
    public class Student
    //מחלקה שמייצגת תלמיד במערכת
    {
        
        [Key]
        public required string Id { get; init; }
        
        public string FullName { get; set; }
        public int? ClassNumber {  get; set; }


    }
}

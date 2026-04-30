using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_project.Models
{
    public class Teacher
        //מחלקה שמייצגת מורה במערכת 
    {
        
        [Key]
        public required string Id { get; set; }

        
        [MaxLength(50)]
        public string FullName { get; set; }
        
        public int ClassNumber { get; set; }
    }
}

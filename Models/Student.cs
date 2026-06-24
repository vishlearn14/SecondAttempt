using System.ComponentModel.DataAnnotations;

namespace StudentWebApp.Models
{
    public class Student
    {
        

        public int Id { get; set; }      // Primary Key
        [Required]
        [StringLength(100)]
        public string Name { get; set; } // Student Name
        public int Age { get; set; }     // Student Age
        public string Grade { get; set; }// Student Grade
        
    }
}

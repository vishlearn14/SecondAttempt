namespace StudentWebApp.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseCode { get; set; }   // e.g., BCA101
        public string Title { get; set; }
        public int Credits { get; set; }
        public string Department { get; set; }   // e.g., Computer Science

        public ICollection<Student> Students { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace B09C07_W01.Models
{
    public class Student
    {
       
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string? Email { get; set; }
        public string? ContactNo { get; set; }
        //Navigation Properties
        public ICollection<Enrollment>? Enrollments { get; set; } = null;
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace B09C07_W01.Models
{
    public class Student
    {
       
        public int Id { get; set; }
        [Required]
        [StringLength(30)]
        [Column("Student Name")]
        public string Name { get; set; } = "";
        public int Age { get; set; }
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string? Email { get; set; }
        [StringLength(15)]
        public string? ContactNo { get; set; }
        //Navigation Properties
        public ICollection<Enrollment>? Enrollments { get; set; } = null;
    }
}
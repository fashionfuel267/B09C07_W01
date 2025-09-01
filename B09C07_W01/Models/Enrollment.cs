using System.ComponentModel.DataAnnotations.Schema;

namespace B09C07_W01.Models
{
    public enum EnrollmentStatus
    {
        Enrolled,
        Completed,
        Dropped
    }
    public class Enrollment
    {
        //Scalar Properties 
        public int Id { get; set; }
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Enrolled; // e.g., "Enrolled", "Completed", "Dropped"

        //Navigation Properties
        public Student? Student { get; set; } = null;
        public Course? Course { get; set; } = null;
    }
}
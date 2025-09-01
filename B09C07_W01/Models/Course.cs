namespace B09C07_W01.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; } // Duration in hours
        public decimal CourseFee { get; set; }
        //Navigation Properties
        public ICollection<Enrollment>? Enrollments { get; set; } = null;
    }
}
namespace Quanlykhoahoc.Models
{
  
    // Sinh viên
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }

    // Giáo viên
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string FullName { get; set; }
        public ICollection<Section> Sections { get; set; }
    }

    // Khóa học
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public ICollection<Section> Sections { get; set; }
    }

    // Lớp học phần
    public class Section
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
    }

    // Đăng ký lớp học (Bảng trung gian N-N giữa Sinh viên và Lớp học phần)
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public DateTime EnrollmentDate { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int SectionId { get; set; }
        public Section Section { get; set; }
    }
}

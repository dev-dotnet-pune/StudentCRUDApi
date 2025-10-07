using StudentCRUDApi.Models;
using System.Collections.Generic;
using System.Linq;
namespace StudentCRUDApi.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private static readonly List<Student> students = new List<Student>
        {
            new Student { StudentId = 1, Name = "Dev", Course = "Computer Science" },
            new Student { StudentId = 2, Name = "Dipanshu", Course = "Electronics" },
            new Student { StudentId = 3, Name = "Yashraj", Course = "Mechanical" }
        };

        public IEnumerable<Student> GetAllStudents() => students;

        public Student GetStudentById(int id) => students.FirstOrDefault(s => s.StudentId == id);

        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public void UpdateStudent(Student student)
        {
            var existing = students.FirstOrDefault(s => s.StudentId == student.StudentId);
            if (existing != null)
            {
                existing.Name = student.Name;
                existing.Course = student.Course;
            }
        }

        public void UpdateCourse(int id, string course)
        {
            var student = students.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                student.Course = course;
            }
        }

        public void DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.StudentId == id);
            if (student != null)
            {
                students.Remove(student);
            }
        }
    }
}

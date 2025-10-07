using System.Collections.Generic;
using StudentCRUDApi.Models;

namespace StudentCRUDApi.Repository
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAllStudents();
        Student GetStudentById(int id);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void UpdateCourse(int id, string course);
        void DeleteStudent(int id);
    }
}

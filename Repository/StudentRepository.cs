using first_dotnet_application.Models;

namespace first_dotnet_application.Repository
{
    public class StudentRepository : IStudent
    {
        private List<StudentModel> students = new List<StudentModel>()
        {
            new StudentModel() { Id = 1, Name = "Alice", Age = 20, Grade = "A" },
            new StudentModel() { Id = 2, Name = "Bob", Age = 22, Grade = "B" },
            new StudentModel() { Id = 3, Name = "Charlie", Age = 21, Grade = "C" }
        };

        public List<StudentModel> GetAllStudents()
        {
            return students;
        }

        public StudentModel GetStudentById(int id)
        {
            return students.FirstOrDefault(s => s.Id == id);
        }

        public void AddStudent(StudentModel student)
        {
            students.Add(student);
        }
    }
}

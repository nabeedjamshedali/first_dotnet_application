namespace first_dotnet_application.Repository
{
    public interface IStudent
    {
        public List<Models.StudentModel> GetAllStudents();
        public Models.StudentModel GetStudentById(int id);
    }
}

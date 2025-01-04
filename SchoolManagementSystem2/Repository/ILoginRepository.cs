using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ILoginRepository
    {
       int TeacherLogin(Login L);

       Teacher GetTeacherByName(String? name);

        Student GetStudentByEmail(String? email);
    }
}

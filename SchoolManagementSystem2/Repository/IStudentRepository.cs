using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Models;
using System.Data.SqlClient;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public interface IStudentRepository
    {
        PagedResult<Student> GetStudentList(int pageNo, int pageSize, int isAllRecords);
        int InsertUpdateStudent(Student s);

        Student GetStudentById(int? id);

        int DeleteStudent(int? id);

        List<Student> GetStudentName();

        List<Student> GetTotalNewStudent();
    }
}

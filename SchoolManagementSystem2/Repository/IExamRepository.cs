using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IExamRepository
    {
        PagedResult<Exam> GetExamDetail(int pageNo, int pageSize);
        Exam GetExamById(int? id);
        int InsertUpdateExam(Exam E);
        int DeleteExam(int? id);
        List<Exam> GetExamByType();
    }
}

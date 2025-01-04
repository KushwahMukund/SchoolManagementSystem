using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ISubjectRepository
    {
        PagedResult<Subject> GetSubjectList(int pageNo, int PageSize);
        int InsertUpdateSubject(Subject s);

        Subject GetSubjectById(int? id);

        int DeleteSubject(int? id);
        List<Subject> GetSubjectByName();


        List<Subject> GetSubjectNameByClassRoomId(int? id);
    }
}

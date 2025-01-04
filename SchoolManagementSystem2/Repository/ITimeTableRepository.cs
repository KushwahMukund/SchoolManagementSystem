using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface ITimeTableRepository
    {
        PagedResult<TimeTable> GetTimeTableList(int pageNo, int pageSize);
        int InsertupdateTimeTable(TimeTable Tt);
        TimeTable GetTimeTableById(int? id);
        int DeleteTimeTableById(int? id);
        List<TimeTable> GetTimeTable();

    }
}

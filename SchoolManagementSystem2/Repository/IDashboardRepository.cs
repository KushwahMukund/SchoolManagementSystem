using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Repository
{
    public interface IDashboardRepository
    {
        Task<AttendanceOverview> GetTodayStudentAttendanceAsync();
        Task<List<DashboardActivityItem>> GetRecentActivitiesAsync(int maxItems = 4);
        Task<List<DashboardEventItem>> GetUpcomingEventsAsync(int maxItems = 4);
    }
}

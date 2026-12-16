using AutoMapper;
using SchoolManagementSystem2.Models;

namespace SchoolManagementSystem2.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<string?, string>().ConvertUsing(s => s ?? string.Empty);

            CreateMap<TeacherDbRecord, Teacher>()
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth ?? DateTime.MinValue))
                .ForMember(d => d.DateOfJoining, o => o.MapFrom(s => s.DateOfJoining ?? DateTime.MinValue))
                .ForMember(d => d.Sex, o => o.MapFrom(s => NormalizeGender(s.Sex)))
                .ForMember(d => d.Status, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Status) ? "Active" : s.Status))
                .ForMember(d => d.Subjects, o => o.Ignore());

            CreateMap<StudentDbRecord, Student>()
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth ?? DateTime.MinValue))
                .ForMember(d => d.DateOfJoining, o => o.MapFrom(s => s.DateOfJoining ?? DateTime.MinValue))
                .ForMember(d => d.StudentStatus, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.StudentStatus) ? "Active" : s.StudentStatus));

            CreateMap<ExamDbRecord, Exam>()
                .ForMember(d => d.Date, o => o.MapFrom(s => s.Date ?? DateTime.MinValue));

            CreateMap<SubjectDbRecord, Subject>()
                .ForMember(d => d.SubjectType, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.SubjectType) ? "Core" : s.SubjectType))
                .ForMember(d => d.Status, o => o.MapFrom(s => string.IsNullOrWhiteSpace(s.Status) ? "Active" : s.Status));

            CreateMap<IssueDbRecord, Issue>()
                .ForMember(d => d.IsResolved, o => o.MapFrom(s => s.IsResolve || s.IsResolved))
                .ForMember(d => d.Name, o => o.MapFrom(s => !string.IsNullOrEmpty(s.StudentName) ? s.StudentName : (s.Name ?? string.Empty)));

            CreateMap<ClassRoomDbRecord, ClassRoom>()
                .ForMember(d => d.Name, o => o.MapFrom(s => !string.IsNullOrEmpty(s.TeacherName) ? s.TeacherName : (s.Name ?? string.Empty)));

            CreateMap<ClassRoomStudentDbRecord, ClassRoomStudent>()
                .ForMember(d => d.Name, o => o.MapFrom(s => !string.IsNullOrEmpty(s.Name) ? s.Name : (s.StudentName ?? string.Empty)))
                .ForMember(d => d.StudentIds, o => o.MapFrom(s => s.StudentId.HasValue ? new List<string> { s.StudentId.Value.ToString() } : new List<string>()));

            CreateMap<TimeTableDbRecord, TimeTable>()
                .ForMember(d => d.SubjectName, o => o.MapFrom(s => !string.IsNullOrEmpty(s.SubjectName) ? s.SubjectName : (s.Sname ?? string.Empty)))
                .ForMember(d => d.TeacherName, o => o.MapFrom(s => !string.IsNullOrEmpty(s.TeacherName) ? s.TeacherName : (s.Tname ?? string.Empty)));

            CreateMap<ResultDbRecord, Result>()
                .ForMember(d => d.Marks, o => o.MapFrom(s => Convert.ToInt32(Math.Round(s.Marks))))
                .ForMember(d => d.TotalMarks, o => o.MapFrom(s => s.TotalMarks != 0 ? Convert.ToInt32(Math.Round(s.TotalMarks)) : s.Total))
                .ForMember(d => d.Year, o => o.MapFrom(s => s.Year != 0 ? s.Year : s.ExamYear))
                .ForMember(d => d.Percentage, o => o.MapFrom(s => s.Percentage != 0 ? Math.Round(s.Percentage, 2) : s.avreg));

            CreateMap<BroadCastDbRecord, BroadCast>()
                .ForMember(d => d.StartDate, o => o.MapFrom(s => s.StartDate ?? DateTime.MinValue))
                .ForMember(d => d.EndDate, o => o.MapFrom(s => s.EndDate ?? DateTime.MinValue))
                .ForMember(d => d.CompleteTime, o => o.MapFrom(s => FormatCompleteTime(s.CompleteTime, s.CreatedDate)));

            CreateMap<DirectChatDbRecord, DirectChat>()
                .ForMember(d => d.TeacherName, o => o.MapFrom(s => !string.IsNullOrEmpty(s.TeacherName) ? s.TeacherName : (s.Name ?? string.Empty)))
                .ForMember(d => d.TeacherImage, o => o.MapFrom(s => !string.IsNullOrEmpty(s.TeacherImage) ? s.TeacherImage : (s.Image ?? string.Empty)))
                .ForMember(d => d.Date, o => o.MapFrom(s => s.Date ?? DateTime.Now));

            CreateMap<List<AverageResultRowRecord>, AverageResult>()
                .ForMember(d => d.Year, o => o.MapFrom(s => s.Select(r => r.YR ?? string.Empty).ToList()))
                .ForMember(d => d.AverageTenthPassStudent, o => o.MapFrom(s => s.Select(r => r.TENTH).ToList()))
                .ForMember(d => d.AverageTwelvethPassStudent, o => o.MapFrom(s => s.Select(r => r.FOURTH).ToList()));
        }

        private static string NormalizeGender(string? sex)
        {
            if (string.IsNullOrWhiteSpace(sex))
            {
                return string.Empty;
            }

            var trimmed = sex.Trim();
            if (string.Equals(trimmed, "Male", StringComparison.OrdinalIgnoreCase))
            {
                return "Male";
            }
            if (string.Equals(trimmed, "Female", StringComparison.OrdinalIgnoreCase))
            {
                return "Female";
            }

            return trimmed;
        }

        private static string FormatCompleteTime(string? completeTime, DateTime? createdDate)
        {
            if (!string.IsNullOrEmpty(completeTime))
            {
                return completeTime;
            }

            if (!createdDate.HasValue)
            {
                return string.Empty;
            }

            var span = DateTime.Now.Subtract(createdDate.Value);
            if (span.Days > 0)
            {
                return $"{span.Days} day{(span.Days > 1 ? "s" : "")}";
            }
            if (span.Hours > 0)
            {
                return $"{span.Hours} hour{(span.Hours > 1 ? "s" : "")}";
            }
            return $"{span.Minutes} minute{(span.Minutes > 1 ? "s" : "")}";
        }
    }
}

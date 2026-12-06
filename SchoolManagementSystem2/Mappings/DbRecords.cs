namespace SchoolManagementSystem2.Mappings
{
    public class SubjectDbRecord
    {
        public int SubjectId { get; set; }
        public string? SubjectCode { get; set; }
        public string? Name { get; set; }
        public int Grade { get; set; }
        public string? SubjectType { get; set; }
        public string? Status { get; set; }
        public string? Description { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class IssueDbRecord
    {
        public int IssueId { get; set; }
        public int StudentId { get; set; }
        public string? Type { get; set; }
        public string? Details { get; set; }
        public bool IsResolve { get; set; }
        public bool IsResolved { get; set; }
        public string? StudentName { get; set; }
        public string? Name { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class ClassRoomDbRecord
    {
        public int ClassRoomId { get; set; }
        public string? Section { get; set; }
        public string? Grade { get; set; }
        public int TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public string? Name { get; set; }
    }

    public class ClassRoomStudentDbRecord
    {
        public int ClassRoomStudentId { get; set; }
        public int ClassRoomId { get; set; }
        public int? StudentId { get; set; }
        public string? StudentName { get; set; }
        public string? Name { get; set; }
        public string? Section { get; set; }
        public string? Grade { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class TimeTableDbRecord
    {
        public int TimeTableId { get; set; }
        public string? Day { get; set; }
        public string? Time { get; set; }
        public int SubjectId { get; set; }
        public int TeacherId { get; set; }
        public string? SubjectName { get; set; }
        public string? Sname { get; set; }
        public string? TeacherName { get; set; }
        public string? Tname { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class ResultDbRecord
    {
        public int ResultId { get; set; }
        public int ClassRoomId { get; set; }
        public int StudentId { get; set; }
        public int ExamId { get; set; }
        public int SubjectId { get; set; }
        public string? StudentName { get; set; }
        public string? SubjectName { get; set; }
        public string? Section { get; set; }
        public string? Grade { get; set; }
        public int Type { get; set; }
        public string? ExamName { get; set; }
        public double Marks { get; set; }
        public double TotalMarks { get; set; }
        public int Total { get; set; }
        public int Year { get; set; }
        public int ExamYear { get; set; }
        public double Percentage { get; set; }
        public double avreg { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class BroadCastDbRecord
    {
        public int BroadCastId { get; set; }
        public string? Message { get; set; }
        public bool IsTeacher { get; set; }
        public bool IsStudent { get; set; }
        public int Priority { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CompleteTime { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class DirectChatDbRecord
    {
        public string? Name { get; set; }
        public string? Image { get; set; }
        public string? TeacherName { get; set; }
        public string? TeacherImage { get; set; }
        public string? Message { get; set; }
        public DateTime? Date { get; set; }
    }

    public class AverageResultRowRecord
    {
        public string? YR { get; set; }
        public decimal TENTH { get; set; }
        public decimal FOURTH { get; set; }
    }

    public class TeacherDbRecord
    {
        public int TeacherId { get; set; }
        public string? EmployeeId { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Name { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Sex { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Designation { get; set; }
        public string? Specialization { get; set; }
        public string? Qualification { get; set; }
        public string? EmploymentType { get; set; }
        public string? Status { get; set; }
        public bool AttendanceStatus { get; set; }
        public string? EmergencyContact { get; set; }
        public string? BloodGroup { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string? Image { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class StudentDbRecord
    {
        public int StudentId { get; set; }
        public string? AdmissionNumber { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public string? Class { get; set; }
        public string? Section { get; set; }
        public string? RollNumber { get; set; }
        public string? AcademicYear { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Name { get; set; }
        public string? ParentName { get; set; }
        public string? FatherPhone { get; set; }
        public string? MotherPhone { get; set; }
        public string? GuardianName { get; set; }
        public string? GuardianRelationship { get; set; }
        public string? EmergencyContact { get; set; }
        public string? BloodGroup { get; set; }
        public string? PreviousSchool { get; set; }
        public string? StudentStatus { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Sex { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string? Image { get; set; }
        public int ModifiedBy { get; set; }
        public bool Status { get; set; }
    }

    public class ExamDbRecord
    {
        public int ExamId { get; set; }
        public string? Name { get; set; }
        public DateTime? Date { get; set; }
        public int Type { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class AdminUserDbRecord
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int RoleId { get; set; }
    }
}

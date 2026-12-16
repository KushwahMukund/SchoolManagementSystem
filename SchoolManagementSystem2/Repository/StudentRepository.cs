using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Services.Security;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        private readonly IPasswordHasherService? _passwordHasher;

        public StudentRepository(
            DbContext context,
            IPasswordHasherService? passwordHasher = null,
            IMapper? mapper = null)
            : base(context, mapper)
        {
            _passwordHasher = passwordHasher;
        }

        public PagedResult<Student> GetStudentList(int pageNo, int pageSize, int isAllRecords)
            => GetStudentListAsync(pageNo, pageSize, isAllRecords).GetAwaiter().GetResult();

        public PagedResult<Student> GetStudentList(int pageNo, int pageSize, int isAllRecords, string? searchTerm)
            => GetStudentListAsync(pageNo, pageSize, isAllRecords, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<Student>> GetStudentListAsync(int pageNo, int pageSize, int isAllRecords, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetStudentListAsync(pageNo, pageSize, isAllRecords);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblStudent
                WHERE ISNULL(IsDelete, 0) = 0
                  AND (
                      Name LIKE @Search ESCAPE '\'
                      OR ISNULL(ParentName, '') LIKE @Search ESCAPE '\'
                      OR Email LIKE @Search ESCAPE '\'
                      OR Phone LIKE @Search ESCAPE '\'
                      OR ISNULL(Sex, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(AdmissionNumber, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(Class, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(Section, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(RollNumber, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(AcademicYear, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(FatherPhone, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(MotherPhone, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(GuardianName, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(EmergencyContact, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(BloodGroup, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(PreviousSchool, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(StudentStatus, '') LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredStudents AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY StudentId DESC) AS RowNumber,
                        StudentId, AdmissionNumber, AdmissionDate, Class, Section, RollNumber, AcademicYear,
                        Email, Name, ParentName, DateOfBirth, Sex, Address, Phone,
                        FatherPhone, MotherPhone, GuardianName, GuardianRelationship,
                        EmergencyContact, BloodGroup, PreviousSchool, StudentStatus,
                        Image, DateOfJoining
                    FROM tblStudent
                    WHERE ISNULL(IsDelete, 0) = 0
                      AND (
                          Name LIKE @Search ESCAPE '\'
                          OR ISNULL(ParentName, '') LIKE @Search ESCAPE '\'
                          OR Email LIKE @Search ESCAPE '\'
                          OR Phone LIKE @Search ESCAPE '\'
                          OR ISNULL(Sex, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(AdmissionNumber, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(Class, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(Section, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(RollNumber, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(AcademicYear, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(FatherPhone, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(MotherPhone, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(GuardianName, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(EmergencyContact, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(BloodGroup, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(PreviousSchool, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(StudentStatus, '') LIKE @Search ESCAPE '\'
                      )
                )
                SELECT StudentId, AdmissionNumber, AdmissionDate, Class, Section, RollNumber, AcademicYear,
                       Email, Name, ParentName, DateOfBirth, Sex, Address, Phone,
                       FatherPhone, MotherPhone, GuardianName, GuardianRelationship,
                       EmergencyContact, BloodGroup, PreviousSchool, StudentStatus,
                       Image, DateOfJoining
                FROM FilteredStudents
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<StudentDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "Student");
        }

        public Task<PagedResult<Student>> GetStudentListAsync(int pageNo, int pageSize, int isAllRecords)
            => GetPagedListAsync<StudentDbRecord>(
                "GetStudentList",
                pageNo,
                pageSize,
                "Student",
                new { IsAllRecords = isAllRecords },
                fallbackToItemCount: true);

        public int InsertUpdateStudent(Student s)
            => InsertUpdateStudentAsync(s).GetAwaiter().GetResult();

        public Task<int> InsertUpdateStudentAsync(Student s)
        {
            ArgumentNullException.ThrowIfNull(s);

            string passwordToSave = s.Password ?? string.Empty;
            if (_passwordHasher != null && !string.IsNullOrWhiteSpace(passwordToSave) &&
                !passwordToSave.StartsWith("$2a$") && !passwordToSave.StartsWith("$2b$"))
            {
                passwordToSave = _passwordHasher.HashPassword(passwordToSave);
            }

            var dp = new DynamicParameters();
            dp.Add("@StudentId", s.StudentId);
            dp.Add("@Email", s.Email?.Trim() ?? string.Empty);
            dp.Add("@Password", passwordToSave);
            dp.Add("@Name", s.Name?.Trim() ?? string.Empty);
            dp.Add("@ParentName", s.ParentName?.Trim() ?? string.Empty);
            dp.Add("@DateOfBirth", s.DateOfBirth == default ? null : s.DateOfBirth);
            dp.Add("@Sex", s.Sex?.Trim() ?? string.Empty);
            dp.Add("@IMAGE", s.Image?.Trim() ?? string.Empty);
            dp.Add("@Address", s.Address?.Trim() ?? string.Empty);
            dp.Add("@Phone", s.Phone?.Trim() ?? string.Empty);
            dp.Add("@DateOfJoining", s.DateOfJoining == default ? DateTime.Now : s.DateOfJoining);
            dp.Add("@UserId", s.CreatedBy);
            dp.Add("@AdmissionNumber", s.AdmissionNumber?.Trim() ?? string.Empty);
            dp.Add("@AdmissionDate", s.AdmissionDate);
            dp.Add("@Class", s.Class?.Trim() ?? string.Empty);
            dp.Add("@Section", s.Section?.Trim() ?? string.Empty);
            dp.Add("@RollNumber", s.RollNumber?.Trim() ?? string.Empty);
            dp.Add("@AcademicYear", s.AcademicYear?.Trim() ?? string.Empty);
            dp.Add("@FatherPhone", s.FatherPhone?.Trim() ?? string.Empty);
            dp.Add("@MotherPhone", s.MotherPhone?.Trim() ?? string.Empty);
            dp.Add("@GuardianName", s.GuardianName?.Trim() ?? string.Empty);
            dp.Add("@GuardianRelationship", s.GuardianRelationship?.Trim() ?? string.Empty);
            dp.Add("@EmergencyContact", s.EmergencyContact?.Trim() ?? string.Empty);
            dp.Add("@BloodGroup", s.BloodGroup?.Trim() ?? string.Empty);
            dp.Add("@PreviousSchool", s.PreviousSchool?.Trim() ?? string.Empty);
            dp.Add("@StudentStatus", string.IsNullOrWhiteSpace(s.StudentStatus) ? "Active" : s.StudentStatus.Trim());
            dp.Add("@ReturnId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            dp.Add("@ReturnDuplicate", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return InsertUpdateAsync("InsertUpdateStudent", dp, outputParamName: "@ReturnDuplicate", duplicateKeyReturnValue: 2);
        }

        public Student? GetStudentById(int? id)
            => GetStudentByIdAsync(id).GetAwaiter().GetResult();

        public Task<Student?> GetStudentByIdAsync(int? id)
            => GetByIdAsync<StudentDbRecord>("GetStudentById", "@StudentId", id);

        public int DeleteStudent(int? id)
            => DeleteStudentAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteStudentAsync(int? id)
            => DeleteAsync("DeleteStudent", "@StudentId", id);

        public List<Student> GetStudentName()
            => GetStudentNameAsync().GetAwaiter().GetResult();

        public Task<List<Student>> GetStudentNameAsync()
            => SelectAllAsync<StudentDbRecord>("GetStudentName", suppressErrors: true);

        public List<Student> GetTotalNewStudent()
            => GetTotalNewStudentAsync().GetAwaiter().GetResult();

        public Task<List<Student>> GetTotalNewStudentAsync()
            => SelectAllAsync<StudentDbRecord>("GetTotalNewStudent", suppressErrors: true);
    }
}

using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Services.Security;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class TeacherRepository : GenericRepository<Teacher>, ITeacherRepository
    {
        private readonly IPasswordHasherService? _passwordHasher;

        public TeacherRepository(
            DbContext context,
            IPasswordHasherService? passwordHasher = null,
            IMapper? mapper = null)
            : base(context, mapper)
        {
            _passwordHasher = passwordHasher;
        }

        public PagedResult<Teacher> GetTeacherList(int pageNo, int pageSize)
            => GetTeacherListAsync(pageNo, pageSize).GetAwaiter().GetResult();

        public PagedResult<Teacher> GetTeacherList(int pageNo, int pageSize, string? searchTerm)
            => GetTeacherListAsync(pageNo, pageSize, searchTerm).GetAwaiter().GetResult();

        public Task<PagedResult<Teacher>> GetTeacherListAsync(int pageNo, int pageSize, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetTeacherListAsync(pageNo, pageSize);
            }

            const string countSql = @"
                SELECT COUNT(*)
                FROM tblTeacher
                WHERE ISNULL(IsDelete, 0) = 0
                  AND (
                      Name LIKE @Search ESCAPE '\'
                      OR Email LIKE @Search ESCAPE '\'
                      OR Phone LIKE @Search ESCAPE '\'
                      OR ISNULL(Sex, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(EmployeeId, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(Designation, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(Specialization, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(Qualification, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(EmploymentType, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(Status, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(EmergencyContact, '') LIKE @Search ESCAPE '\'
                      OR ISNULL(BloodGroup, '') LIKE @Search ESCAPE '\'
                  );";

            const string dataSql = @"
                WITH FilteredTeachers AS (
                    SELECT
                        ROW_NUMBER() OVER (ORDER BY TeacherId DESC) AS RowNumber,
                        TeacherId, EmployeeId, Email, Name, DateOfBirth, Sex, Address, Phone,
                        Designation, Specialization, Qualification, EmploymentType, Status,
                        EmergencyContact, BloodGroup, DateOfJoining, Image
                    FROM tblTeacher
                    WHERE ISNULL(IsDelete, 0) = 0
                      AND (
                          Name LIKE @Search ESCAPE '\'
                          OR Email LIKE @Search ESCAPE '\'
                          OR Phone LIKE @Search ESCAPE '\'
                          OR ISNULL(Sex, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(EmployeeId, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(Designation, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(Specialization, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(Qualification, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(EmploymentType, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(Status, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(EmergencyContact, '') LIKE @Search ESCAPE '\'
                          OR ISNULL(BloodGroup, '') LIKE @Search ESCAPE '\'
                      )
                )
                SELECT TeacherId, EmployeeId, Email, Name, DateOfBirth, Sex, Address, Phone,
                       Designation, Specialization, Qualification, EmploymentType, Status,
                       EmergencyContact, BloodGroup, DateOfJoining, Image
                FROM FilteredTeachers
                WHERE RowNumber BETWEEN ((@PageNumber - 1) * @RowsOfPage + 1) AND (@PageNumber * @RowsOfPage)
                ORDER BY RowNumber;";

            return SearchPagedAsync<TeacherDbRecord>(countSql, dataSql, searchTerm, pageNo, pageSize, "Teacher");
        }

        public Task<PagedResult<Teacher>> GetTeacherListAsync(int pageNo, int pageSize)
            => GetPagedListAsync<TeacherDbRecord>("GetTeacherList", pageNo, pageSize, "Teacher", fallbackToItemCount: true);

        public int InsertUpdateTeacher(Teacher t)
            => InsertUpdateTeacherAsync(t).GetAwaiter().GetResult();

        public Task<int> InsertUpdateTeacherAsync(Teacher t)
        {
            ArgumentNullException.ThrowIfNull(t);

            string passwordToSave = t.Password ?? string.Empty;
            if (_passwordHasher != null && !string.IsNullOrWhiteSpace(passwordToSave) &&
                !passwordToSave.StartsWith("$2a$") && !passwordToSave.StartsWith("$2b$"))
            {
                passwordToSave = _passwordHasher.HashPassword(passwordToSave);
            }

            var dp = new DynamicParameters();
            dp.Add("@TeacherId", t.TeacherId);
            dp.Add("@Email", t.Email?.Trim() ?? string.Empty);
            dp.Add("@Password", passwordToSave);
            dp.Add("@Name", t.Name?.Trim() ?? string.Empty);
            dp.Add("@DateOfBirth", t.DateOfBirth == default ? null : t.DateOfBirth);
            dp.Add("@Sex", t.Sex?.Trim() ?? string.Empty);
            dp.Add("@Address", t.Address?.Trim() ?? string.Empty);
            dp.Add("@Phone", t.Phone?.Trim() ?? string.Empty);
            dp.Add("@Image", t.Image?.Trim() ?? string.Empty);
            dp.Add("@DateOfJoining", t.DateOfJoining == default ? DateTime.Now : t.DateOfJoining);
            dp.Add("@UserId", t.CreatedBy);
            dp.Add("@EmployeeId", t.EmployeeId?.Trim() ?? string.Empty);
            dp.Add("@Designation", t.Designation?.Trim() ?? string.Empty);
            dp.Add("@Specialization", t.Specialization?.Trim() ?? string.Empty);
            dp.Add("@Qualification", t.Qualification?.Trim() ?? string.Empty);
            dp.Add("@EmploymentType", t.EmploymentType?.Trim() ?? string.Empty);
            dp.Add("@Status", string.IsNullOrWhiteSpace(t.Status) ? "Active" : t.Status.Trim());
            dp.Add("@EmergencyContact", t.EmergencyContact?.Trim() ?? string.Empty);
            dp.Add("@BloodGroup", t.BloodGroup?.Trim() ?? string.Empty);
            dp.Add("@ReturnId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            dp.Add("@ReturnDuplicate", dbType: DbType.Int32, direction: ParameterDirection.Output);

            return InsertUpdateAsync("InsertUpdateTeacher", dp, outputParamName: "@ReturnDuplicate", duplicateKeyReturnValue: 2);
        }

        public Teacher? GetTeacherById(int? id)
            => GetTeacherByIdAsync(id).GetAwaiter().GetResult();

        public Task<Teacher?> GetTeacherByIdAsync(int? id)
            => GetByIdAsync<TeacherDbRecord>("GetTeacherById", "@TeacherId", id);

        public int DeleteTeacher(int? id)
            => DeleteTeacherAsync(id).GetAwaiter().GetResult();

        public Task<int> DeleteTeacherAsync(int? id)
            => DeleteAsync("DeleteTeacher", "@TeacherId", id);

        public List<Teacher> GetTeachers()
            => GetTeachersAsync().GetAwaiter().GetResult();

        public Task<List<Teacher>> GetTeachersAsync()
            => SelectAllAsync<TeacherDbRecord>("GetTeachers", suppressErrors: true);

        public List<Teacher> GetTeacherAttendence()
            => GetTeacherAttendenceAsync().GetAwaiter().GetResult();

        public Task<List<Teacher>> GetTeacherAttendenceAsync()
            => SelectAllAsync<TeacherDbRecord>("GetTeacherAttendence", suppressErrors: true);
    }
}

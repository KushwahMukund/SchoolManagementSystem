using AutoMapper;
using Dapper;
using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Mappings;
using SchoolManagementSystem2.Models;
using System.Data;

namespace SchoolManagementSystem2.Repository
{
    public class LoginRepository : GenericRepository<Login>, ILoginRepository
    {
        public LoginRepository(DbContext context, IMapper? mapper = null)
            : base(context, mapper)
        {
        }

        public int TeacherLogin(Login L)
            => TeacherLoginAsync(L).GetAwaiter().GetResult();

        public Task<int> TeacherLoginAsync(Login L)
        {
            var dp = new DynamicParameters();
            dp.Add("@UserId", L.Email);
            dp.Add("@Password", L.Password);
            dp.Add("@Role", L.Role);
            dp.Add("@IsValid", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            return InsertUpdateAsync("TeacherAndStudentLogin", dp, outputParamName: "@IsValid");
        }

        public Teacher? GetTeacherByName(string? email)
            => GetTeacherByNameAsync(email).GetAwaiter().GetResult();

        public Task<Teacher?> GetTeacherByNameAsync(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return Task.FromResult<Teacher?>(null);

            return ExecuteSelectSingleAsync<TeacherDbRecord, Teacher>(
                "GetTeacherByName",
                new { UserName = email });
        }

        public Student? GetStudentByEmail(string? email)
            => GetStudentByEmailAsync(email).GetAwaiter().GetResult();

        public Task<Student?> GetStudentByEmailAsync(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return Task.FromResult<Student?>(null);

            return ExecuteSelectSingleAsync<StudentDbRecord, Student>(
                "GetStudentByEmail",
                new { UserName = email });
        }

        public Task<AdminUserDbRecord?> GetAdminByEmailAsync(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return Task.FromResult<AdminUserDbRecord?>(null);

            return ExecuteSelectSingleAsync<AdminUserDbRecord, AdminUserDbRecord>(
                @"SELECT TOP 1 Id, UserName, Email, Password, FirstName, LastName, RoleId
                  FROM tblUser
                  WHERE LOWER(LTRIM(RTRIM(Email))) = LOWER(LTRIM(RTRIM(@Email)))
                    AND ISNULL(IsDeleted, 0) = 0
                    AND RoleId = 1;",
                new { Email = email.Trim() },
                commandType: CommandType.Text);
        }

        public async Task<bool> UpdateTeacherPasswordAsync(int teacherId, string passwordHash)
            => await InsertUpdateAsync(
                "UPDATE tblTeacher SET Password = @Password, ModifiedDate = GETDATE() WHERE TeacherId = @TeacherId AND ISNULL(IsDelete, 0) = 0",
                new { Password = passwordHash, TeacherId = teacherId },
                commandType: CommandType.Text) > 0;

        public async Task<bool> UpdateStudentPasswordAsync(int studentId, string passwordHash)
            => await InsertUpdateAsync(
                "UPDATE tblStudent SET Password = @Password, ModifiedDate = GETDATE() WHERE StudentId = @StudentId AND ISNULL(IsDelete, 0) = 0",
                new { Password = passwordHash, StudentId = studentId },
                commandType: CommandType.Text) > 0;

        public async Task<bool> UpdateAdminPasswordAsync(int userId, string passwordHash)
            => await InsertUpdateAsync(
                "UPDATE tblUser SET Password = @Password, ModifiedDate = GETDATE() WHERE Id = @Id AND ISNULL(IsDeleted, 0) = 0",
                new { Password = passwordHash, Id = userId },
                commandType: CommandType.Text) > 0;
    }
}

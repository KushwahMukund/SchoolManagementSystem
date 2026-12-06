using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.Services.Export;
using SchoolManagementSystem2.Services.Security;

var builder = WebApplication.CreateBuilder(args);

// Data Context
builder.Services.AddSingleton<DbContext>();

// Services
builder.Services.AddSingleton<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddSingleton<IExcelExportService, ClosedXmlExcelExportService>();

// HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Repositories
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IExamRepository, ExamRepository>();
builder.Services.AddScoped<IClassRoomRepository, ClassRoomRepository>();
builder.Services.AddScoped<IClassRoomStudentRepository, ClassRoomStudentRepository>();
builder.Services.AddScoped<IAttendenceRepository, AttendenceRepository>();
builder.Services.AddScoped<ITimeTableRepository, TimeTableRepository>();
builder.Services.AddScoped<IIssueRepository, IssueRepository>();
builder.Services.AddScoped<IResultRepository, ResultRepository>();
builder.Services.AddScoped<IAverageResultRepository, AverageResultRepository>();
builder.Services.AddScoped<ITeacherAttendenceRepository, TeacherAttendenceRespository>();
builder.Services.AddScoped<IRoleManagementRepository, RoleManagementRepository>();
builder.Services.AddScoped<IBroadCastRepository, BroadCastRepository>();
builder.Services.AddScoped<IDirectChatRepository, DirectChatRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

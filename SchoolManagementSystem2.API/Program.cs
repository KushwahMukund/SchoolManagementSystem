using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Repository;
using SchoolManagementSystem2.SubjectRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<DbContext>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ISubjectRepository, SubjectRepository>();
builder.Services.AddTransient<ITeacherRepository, TeacherRepository>();
builder.Services.AddTransient<ILoginRepository, LoginRepository>();
builder.Services.AddTransient<IStudentRepository, StudentRepository>();
builder.Services.AddTransient<IExamRepository, ExamRepository>();
builder.Services.AddTransient<IClassRoomRepository, ClassRoomRepository>();
builder.Services.AddTransient<IClassRoomStudentRepository, ClassRoomStudentRepository>();
builder.Services.AddTransient<IAttendenceRepository, AttendenceRepository>();
builder.Services.AddTransient<ITimeTableRepository, TimeTableRepository>();
builder.Services.AddTransient<IIssueRepository, IssueRepository>();
builder.Services.AddTransient<IResultRepository, ResultRepository>();
builder.Services.AddTransient<IAverageResultRepository, AverageResultRepository>();
builder.Services.AddTransient<ITeacherAttendenceRepository, TeacherAttendenceRespository>();
builder.Services.AddTransient<IRoleManagementRepository, RoleManagementRepository>();
builder.Services.AddTransient<IBroadCastRepository, BroadCastRepository>();
builder.Services.AddTransient<IDirectChatRepository, DirectChatRepository>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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

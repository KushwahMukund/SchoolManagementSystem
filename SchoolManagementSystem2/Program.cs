using SchoolManagementSystem2.DataContext;
using SchoolManagementSystem2.Hubs;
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
builder.Services.AddTransient<IBroadCastRepository,BroadCastRepository>();
builder.Services.AddTransient<IDirectChatRepository, DirectChatRepository>();
builder.Services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSession(options =>
{
    // Set a short timeout for easy testing.
    options.IdleTimeout = TimeSpan.FromMinutes(120);
    //options.Cookie.HttpOnly = true;
    // Make the session cookie essential
    //options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.AddSignalR();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseSession();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

//app.MapHub<ChatHub>("/Home/Index");

app.Run();

using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Services.ChatBot
{
    public class ChatBotService : IChatBotService
    {
        private readonly IStudentRepository? _studentRepository;
        private readonly ITeacherRepository? _teacherRepository;
        private readonly ISubjectRepository? _subjectRepository;
        private readonly IClassRoomRepository? _classRoomRepository;
        private readonly IExamRepository? _examRepository;
        private readonly ITimeTableRepository? _timeTableRepository;
        private readonly IIssueRepository? _issueRepository;
        private readonly IBroadCastRepository? _broadCastRepository;
        private readonly ITeacherAttendenceRepository? _teacherAttendenceRepository;
        private readonly IDashboardRepository? _dashboardRepository;
        private readonly ILogger<ChatBotService>? _logger;

        public ChatBotService(
            IStudentRepository? studentRepository = null,
            ITeacherRepository? teacherRepository = null,
            ISubjectRepository? subjectRepository = null,
            IClassRoomRepository? classRoomRepository = null,
            IExamRepository? examRepository = null,
            ITimeTableRepository? timeTableRepository = null,
            IIssueRepository? issueRepository = null,
            IBroadCastRepository? broadCastRepository = null,
            ITeacherAttendenceRepository? teacherAttendenceRepository = null,
            IDashboardRepository? dashboardRepository = null,
            ILogger<ChatBotService>? logger = null)
        {
            _studentRepository = studentRepository;
            _teacherRepository = teacherRepository;
            _subjectRepository = subjectRepository;
            _classRoomRepository = classRoomRepository;
            _examRepository = examRepository;
            _timeTableRepository = timeTableRepository;
            _issueRepository = issueRepository;
            _broadCastRepository = broadCastRepository;
            _teacherAttendenceRepository = teacherAttendenceRepository;
            _dashboardRepository = dashboardRepository;
            _logger = logger;
        }

        public List<string> GetStarterSuggestions(ChatBotUserContext context)
        {
            if (context == null || !context.IsAuthenticated)
            {
                return new List<string>
                {
                    "How do I log in?",
                    "I forgot my password",
                    "Too many failed login attempts"
                };
            }

            if (context.IsStudent)
            {
                return new List<string>
                {
                    "Upcoming exams",
                    "Latest announcements",
                    "How do I check timetable?",
                    "How do I report an issue?"
                };
            }

            if (context.IsTeacher)
            {
                return new List<string>
                {
                    "Today's attendance summary",
                    "How do I mark student attendance?",
                    "How do I enter exam results?",
                    "Show open issues"
                };
            }

            return new List<string>
            {
                "Today's attendance summary",
                "Show open issues",
                "Upcoming exams",
                "How do I manage role permissions?"
            };
        }

        public async Task<ChatBotResponse> GetReplyAsync(string message, ChatBotUserContext context)
        {
            context ??= new ChatBotUserContext();
            var trimmed = (message ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return BuildResponse(
                    context,
                    "General",
                    "Please type a question or keyword — for example, ask how to mark attendance, enter results, search for a student, or check open issues.",
                    GetStarterSuggestions(context),
                    CreateAction("Open Dashboard", "/Home/Index", "fas fa-tachometer-alt"));
            }

            var lower = trimmed.ToLowerInvariant();

            if (!context.IsAuthenticated)
            {
                return HandleUnauthenticatedQuery(trimmed, lower);
            }

            if (IsGreeting(lower))
            {
                return BuildGreetingResponse(context);
            }

            // 1. Live data lookup intents (safe repository calls with graceful fallback)
            var liveResponse = await TryHandleLiveLookupAsync(trimmed, lower, context);
            if (liveResponse != null)
            {
                return liveResponse;
            }

            // 2. Guided knowledge base solutions
            return MatchSolutionGuide(trimmed, lower, context);
        }

        private static bool IsGreeting(string lower)
        {
            var cleaned = lower.Trim('!', '.', '?', ' ');
            return cleaned is "hi" or "hello" or "hey" or "help" or "start" or "menu" or "bot" or "assistant"
                || lower.Contains("what can you do")
                || lower.Contains("how can you help");
        }

        private ChatBotResponse BuildGreetingResponse(ChatBotUserContext context)
        {
            var name = string.IsNullOrWhiteSpace(context.UserName) ? context.Role : context.UserName;
            var reply = $"Hello {name}! I'm the SMS Help Assistant.\n\n" +
                        "I can help you find quick solutions by:\n" +
                        "• Guiding you step-by-step through Attendance, Results, Exams, Timetable, Students, Teachers & Roles\n" +
                        "• Looking up live records (e.g., \"find student Aarav\", \"show open issues\", \"today's attendance\")\n" +
                        "• Taking you straight to the right page with one click.";

            var actions = new List<ActionSpec>
            {
                new("Dashboard", "/Home/Index", "fas fa-tachometer-alt"),
                new("Mark Attendance", "/Attendence/Create", "fas fa-calendar-check", RoleManagementEnum.Attendence),
                new("Report Issue", "/Issue/Create", "fas fa-exclamation-triangle", RoleManagementEnum.Issue)
            };

            return BuildResponse(context, "General", reply, GetStarterSuggestions(context), actions.ToArray());
        }

        private ChatBotResponse HandleUnauthenticatedQuery(string original, string lower)
        {
            if (lower.Contains("forgot") || lower.Contains("reset") || lower.Contains("otp") || lower.Contains("password"))
            {
                return new ChatBotResponse
                {
                    Category = "Login",
                    Reply = "To reset your password:\n" +
                            "1. Click \"Forgot Password?\" on the Login page.\n" +
                            "2. Enter your registered Email and select your Role (Admin, Teacher, or Student).\n" +
                            "3. Click Send OTP, check your email inbox for the verification code, verify it, and set a new password.",
                    Actions = new List<ChatBotActionLink>
                    {
                        new() { Label = "Go to Forgot Password", Url = "/Login/ForgotPassword?reset=true", IconClass = "fas fa-key" }
                    },
                    SuggestedQuestions = new List<string> { "How do I log in?", "Too many failed login attempts" }
                };
            }

            if (lower.Contains("lock") || lower.Contains("too many") || lower.Contains("attempt") || lower.Contains("blocked"))
            {
                return new ChatBotResponse
                {
                    Category = "Login",
                    Reply = "For security, login is temporarily throttled after 5 consecutive failed attempts in the same session.\n" +
                            "• Double-check your Email, Password, and selected Role (Admin / Teacher / Student).\n" +
                            "• Wait for your session to reset or use \"Forgot Password?\" to reset your password via OTP.",
                    Actions = new List<ChatBotActionLink>
                    {
                        new() { Label = "Reset Password", Url = "/Login/ForgotPassword?reset=true", IconClass = "fas fa-key" }
                    },
                    SuggestedQuestions = new List<string> { "How do I log in?" }
                };
            }

            return new ChatBotResponse
            {
                Category = "Login",
                Reply = "To sign in to the School Management System:\n" +
                        "1. Enter your registered Email address.\n" +
                        "2. Enter your Password.\n" +
                        "3. Select your Role (Admin, Teacher, or Student) and click Login In.\n\n" +
                        "Once signed in, I can also search live school records and guide you through every module.",
                Actions = new List<ChatBotActionLink>
                {
                    new() { Label = "Login Page", Url = "/Login/Index", IconClass = "fas fa-sign-in-alt" },
                    new() { Label = "Forgot Password", Url = "/Login/ForgotPassword?reset=true", IconClass = "fas fa-key" }
                },
                SuggestedQuestions = new List<string> { "I forgot my password", "Too many failed login attempts" }
            };
        }

        private async Task<ChatBotResponse?> TryHandleLiveLookupAsync(string original, string lower, ChatBotUserContext context)
        {
            // A. Dashboard / Summary / Attendance Stats
            if (IsSummaryStatsIntent(lower))
            {
                return await HandleLiveSummaryStatsAsync(context);
            }

            // B. Student Search
            if (IsSearchIntent(lower, "student", "students") && !IsHowToIntent(lower))
            {
                var term = ExtractSearchTerm(original, "find student", "search student", "lookup student", "look up student", "student details", "student info", "students named", "student");
                return await HandleLiveStudentSearchAsync(term, context);
            }

            // C. Teacher Search
            if (IsSearchIntent(lower, "teacher", "teachers") && !lower.Contains("attendance") && !lower.Contains("attendence") && !IsHowToIntent(lower))
            {
                var term = ExtractSearchTerm(original, "find teacher", "search teacher", "lookup teacher", "look up teacher", "teacher details", "teacher info", "teachers named", "teacher");
                return await HandleLiveTeacherSearchAsync(term, context);
            }

            // D. Open / Recent Issues Lookup
            if ((lower.Contains("open issue") || lower.Contains("unresolved issue") || lower.Contains("show issue") || lower.Contains("list issue") || lower.Contains("recent issue") || lower.Contains("check issue") || lower.StartsWith("find issue") || lower.StartsWith("search issue"))
                && !IsHowToIntent(lower))
            {
                var term = ExtractSearchTerm(original, "find issue", "search issue", "open issues", "open issue", "unresolved issues", "show issues", "list issues", "recent issues", "check issues", "issue");
                if (term is "open" or "unresolved" or "recent" or "all")
                {
                    term = string.Empty;
                }
                return await HandleLiveIssuesAsync(term, context);
            }

            // E. Upcoming Exams Lookup
            if ((lower.Contains("upcoming exam") || lower.Contains("next exam") || lower.Contains("exam schedule") || lower.Contains("show exam") || lower.Contains("list exam") || lower.StartsWith("find exam") || lower.StartsWith("search exam"))
                && !IsHowToIntent(lower))
            {
                var term = ExtractSearchTerm(original, "find exam", "search exam", "upcoming exams", "upcoming exam", "next exam", "exam schedule", "show exams", "list exams", "exam");
                return await HandleLiveExamsAsync(term, context);
            }

            // F. Broadcast / Announcements Lookup
            if ((lower.Contains("announcement") || lower.Contains("broadcast") || lower.Contains("notice") || lower.Contains("circular"))
                && !IsHowToIntent(lower) && !lower.Contains("create") && !lower.Contains("send") && !lower.Contains("post") && !lower.Contains("add"))
            {
                return await HandleLiveBroadcastsAsync(context);
            }

            // G. Timetable Lookup
            if ((lower.Contains("show timetable") || lower.Contains("view timetable") || lower.Contains("check timetable") || lower.Contains("find timetable") || lower.Contains("search timetable") || lower.Contains("today's timetable") || lower.Contains("todays timetable"))
                && !IsHowToIntent(lower))
            {
                var term = ExtractSearchTerm(original, "find timetable", "search timetable", "show timetable", "view timetable", "check timetable", "today's timetable", "todays timetable", "timetable");
                return await HandleLiveTimeTableAsync(term, context);
            }

            // H. Subject / ClassRoom Listing
            if ((lower.Contains("list subject") || lower.Contains("show subject") || lower.StartsWith("find subject") || lower.StartsWith("search subject")) && !IsHowToIntent(lower))
            {
                var term = ExtractSearchTerm(original, "find subject", "search subject", "list subjects", "show subjects", "subject");
                return await HandleLiveSubjectsAsync(term, context);
            }

            if ((lower.Contains("list class") || lower.Contains("show class") || lower.Contains("classroom list") || lower.StartsWith("find class")) && !IsHowToIntent(lower))
            {
                var term = ExtractSearchTerm(original, "find classroom", "find class", "list classrooms", "show classrooms", "list classes", "show classes", "classroom list");
                return await HandleLiveClassRoomsAsync(term, context);
            }

            return null;
        }

        private static bool IsHowToIntent(string lower)
        {
            return lower.Contains("how to")
                || lower.Contains("how do i")
                || lower.Contains("how can i")
                || lower.Contains("steps")
                || lower.Contains("guide")
                || lower.Contains("create ")
                || lower.Contains("add ")
                || lower.Contains("edit ")
                || lower.Contains("update ")
                || lower.Contains("delete ")
                || lower.Contains("export ")
                || lower.Contains("why ")
                || lower.Contains("not showing")
                || lower.Contains("error");
        }

        private static bool IsSummaryStatsIntent(string lower)
        {
            return lower.Contains("today's attendance")
                || lower.Contains("todays attendance")
                || lower.Contains("attendance summary")
                || lower.Contains("attendance stats")
                || lower.Contains("how many student")
                || lower.Contains("total student")
                || lower.Contains("how many teacher")
                || lower.Contains("present teacher")
                || lower.Contains("absent teacher")
                || lower.Contains("school summary")
                || lower.Contains("dashboard stats")
                || lower.Contains("dashboard summary");
        }

        private static bool IsSearchIntent(string lower, string singular, string plural)
        {
            return lower.StartsWith($"find {singular}")
                || lower.StartsWith($"search {singular}")
                || lower.StartsWith($"lookup {singular}")
                || lower.StartsWith($"look up {singular}")
                || lower.StartsWith($"find {plural}")
                || lower.StartsWith($"search {plural}")
                || lower.Contains($"find {singular} ")
                || lower.Contains($"search {singular} ")
                || lower.Contains($"{singular} details")
                || lower.Contains($"{singular} info");
        }

        private static string ExtractSearchTerm(string original, params string[] prefixes)
        {
            var result = original.Trim();
            foreach (var prefix in prefixes)
            {
                var idx = result.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    result = result[(idx + prefix.Length)..].Trim();
                    break;
                }
            }

            foreach (var filler in new[] { "named ", "called ", "for ", "about ", "by ", "with ", ": ", "- " })
            {
                if (result.StartsWith(filler, StringComparison.OrdinalIgnoreCase))
                {
                    result = result[filler.Length..].Trim();
                }
            }

            return result.Trim('"', '\'', '?', '.', '!');
        }

        private async Task<ChatBotResponse> HandleLiveSummaryStatsAsync(ChatBotUserContext context)
        {
            try
            {
                var lines = new List<string> { "Here is the latest live summary:" };
                bool hasData = false;

                if (_studentRepository != null)
                {
                    var allStudents = await _studentRepository.GetStudentNameAsync();
                    var newAdmissions = await _studentRepository.GetTotalNewStudentAsync();
                    if (allStudents != null)
                    {
                        lines.Add($"• Total Students: {allStudents.Count} (New Admissions: {newAdmissions?.Count ?? 0})");
                        hasData = true;
                    }
                }

                if (_dashboardRepository != null)
                {
                    var att = await _dashboardRepository.GetTodayStudentAttendanceAsync();
                    if (att != null)
                    {
                        if (att.HasTodayAttendance)
                        {
                            lines.Add($"• Today's Student Attendance: {att.AttendancePercentage}% ({att.PresentCount} Present, {att.AbsentCount} Absent, {att.OnLeaveCount} On Leave)");
                        }
                        else
                        {
                            lines.Add("• Today's Student Attendance: Not marked yet today.");
                        }
                        hasData = true;
                    }
                }

                if (_teacherAttendenceRepository != null)
                {
                    var present = await _teacherAttendenceRepository.GetPresentTeachersAsync();
                    var absent = await _teacherAttendenceRepository.GetAbsentTeachersAsync();
                    if (present != null || absent != null)
                    {
                        lines.Add($"• Teacher Attendance: {present?.Count ?? 0} Present, {absent?.Count ?? 0} Absent");
                        hasData = true;
                    }
                }

                if (!hasData)
                {
                    return BuildResponse(
                        context,
                        "Dashboard",
                        "Live summary data is not currently available from the database, but you can check all metrics directly on the Dashboard.",
                        new List<string> { "How do I mark student attendance?", "Show open issues", "Upcoming exams" },
                        new ActionSpec("Open Dashboard", "/Home/Index", "fas fa-tachometer-alt"));
                }

                return BuildResponse(
                    context,
                    "Dashboard",
                    string.Join("\n", lines),
                    new List<string> { "How do I mark student attendance?", "Show open issues", "Upcoming exams" },
                    new ActionSpec("Open Dashboard", "/Home/Index", "fas fa-tachometer-alt"),
                    new ActionSpec("Mark Student Attendance", "/Attendence/Create", "fas fa-calendar-check", RoleManagementEnum.Attendence),
                    new ActionSpec("Teacher Attendance", "/TeacherAttendence/Index", "fas fa-user-check", RoleManagementEnum.TeacherAttendence));
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to fetch live summary stats.");
                return BuildResponse(
                    context,
                    "Dashboard",
                    "I couldn't reach the database right now to load live counts. You can view the summary cards and attendance progress directly on the Dashboard.",
                    new List<string> { "How do I mark student attendance?", "How do I add a student?" },
                    new ActionSpec("Open Dashboard", "/Home/Index", "fas fa-tachometer-alt"));
            }
        }

        private async Task<ChatBotResponse> HandleLiveStudentSearchAsync(string term, ChatBotUserContext context)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BuildResponse(
                    context,
                    "Students",
                    "To find a specific student, include their name, admission number, or class — for example: \"find student Aarav\" or \"find student Class 10\".\n\nYou can also browse and search all students on the Student page.",
                    new List<string> { "How do I add a student?", "How do I assign students to a class?" },
                    new ActionSpec("Open Student List", "/Student/Index", "fas fa-user-graduate", RoleManagementEnum.Student));
            }

            try
            {
                if (_studentRepository != null)
                {
                    var paged = await _studentRepository.GetStudentListAsync(1, 5, 0, term);
                    var matches = paged?.Results ?? new List<Student>();
                    if (matches.Count > 0)
                    {
                        var total = paged!.TotalRecords > 0 ? paged.TotalRecords : matches.Count;
                        var lines = new List<string> { $"Found {total} student(s) matching \"{term}\":" };
                        foreach (var s in matches.Take(5))
                        {
                            var classInfo = string.IsNullOrWhiteSpace(s.Class) ? "" : $" | {s.Class} {s.Section}".TrimEnd();
                            var rollInfo = string.IsNullOrWhiteSpace(s.RollNumber) ? "" : $" | Roll: {s.RollNumber}";
                            lines.Add($"• {s.Name}{classInfo}{rollInfo}");
                        }

                        var searchUrl = $"/Student/Index?search={Uri.EscapeDataString(term)}";
                        return BuildResponse(
                            context,
                            "Students",
                            string.Join("\n", lines),
                            new List<string> { "How do I add a student?", "How do I export students to Excel?" },
                            new ActionSpec($"View \"{term}\" in Students", searchUrl, "fas fa-search", RoleManagementEnum.Student),
                            new ActionSpec("Add New Student", "/Student/Create", "fas fa-user-plus", RoleManagementEnum.Student));
                    }

                    return BuildResponse(
                        context,
                        "Students",
                        $"No students matched \"{term}\". Try searching by first name, admission number, or roll number on the Student page.",
                        new List<string> { "How do I add a student?", "List classrooms" },
                        new ActionSpec("Open Student List", "/Student/Index", "fas fa-user-graduate", RoleManagementEnum.Student));
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to search students for {Term}.", term);
            }

            return BuildResponse(
                context,
                "Students",
                $"You can search for \"{term}\" directly using the search box on the Student page.",
                new List<string> { "How do I add a student?" },
                new ActionSpec("Open Student List", $"/Student/Index?search={Uri.EscapeDataString(term)}", "fas fa-user-graduate", RoleManagementEnum.Student));
        }

        private async Task<ChatBotResponse> HandleLiveTeacherSearchAsync(string term, ChatBotUserContext context)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BuildResponse(
                    context,
                    "Teachers",
                    "To find a teacher, include their name or specialization — for example: \"find teacher Sharma\" or \"find teacher Math\".",
                    new List<string> { "How do I add a teacher?", "Today's attendance summary" },
                    new ActionSpec("Open Teacher List", "/Teacher/Index", "fas fa-chalkboard-teacher", RoleManagementEnum.Teacher));
            }

            try
            {
                if (_teacherRepository != null)
                {
                    var paged = await _teacherRepository.GetTeacherListAsync(1, 5, term);
                    var matches = paged?.Results ?? new List<Teacher>();
                    if (matches.Count > 0)
                    {
                        var total = paged!.TotalRecords > 0 ? paged.TotalRecords : matches.Count;
                        var lines = new List<string> { $"Found {total} teacher(s) matching \"{term}\":" };
                        foreach (var t in matches.Take(5))
                        {
                            var rolePart = string.IsNullOrWhiteSpace(t.Designation) ? "" : $" ({t.Designation})";
                            var specPart = string.IsNullOrWhiteSpace(t.Specialization) ? "" : $" | {t.Specialization}";
                            lines.Add($"• {t.Name}{rolePart}{specPart} — {t.Email}");
                        }

                        var searchUrl = $"/Teacher/Index?search={Uri.EscapeDataString(term)}";
                        return BuildResponse(
                            context,
                            "Teachers",
                            string.Join("\n", lines),
                            new List<string> { "How do I add a teacher?", "How do I mark teacher attendance?" },
                            new ActionSpec($"View \"{term}\" in Teachers", searchUrl, "fas fa-search", RoleManagementEnum.Teacher));
                    }

                    return BuildResponse(
                        context,
                        "Teachers",
                        $"No teachers matched \"{term}\". Check the spelling or browse all teachers on the Teacher page.",
                        new List<string> { "How do I add a teacher?" },
                        new ActionSpec("Open Teacher List", "/Teacher/Index", "fas fa-chalkboard-teacher", RoleManagementEnum.Teacher));
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to search teachers for {Term}.", term);
            }

            return BuildResponse(
                context,
                "Teachers",
                $"You can search for \"{term}\" directly on the Teacher page.",
                new List<string> { "How do I add a teacher?" },
                new ActionSpec("Open Teacher List", $"/Teacher/Index?search={Uri.EscapeDataString(term)}", "fas fa-chalkboard-teacher", RoleManagementEnum.Teacher));
        }

        private async Task<ChatBotResponse> HandleLiveIssuesAsync(string term, ChatBotUserContext context)
        {
            try
            {
                if (_issueRepository != null)
                {
                    var paged = string.IsNullOrWhiteSpace(term)
                        ? await _issueRepository.GetIssueListAsync(1, 5)
                        : await _issueRepository.GetIssueListAsync(1, 5, term);
                    var items = paged?.Results ?? new List<Issue>();

                    if (items.Count > 0)
                    {
                        var total = paged!.TotalRecords > 0 ? paged.TotalRecords : items.Count;
                        var openItems = items.Where(i => !i.IsResolved).ToList();
                        var header = string.IsNullOrWhiteSpace(term)
                            ? $"Showing recent issues ({openItems.Count} unresolved in top {items.Count}, {total} total):"
                            : $"Found {total} issue(s) matching \"{term}\":";

                        var lines = new List<string> { header };
                        foreach (var issue in items.Take(5))
                        {
                            var status = issue.IsResolved ? "Resolved" : "Open";
                            var studentName = string.IsNullOrWhiteSpace(issue.Name) ? $"Student #{issue.StudentId}" : issue.Name;
                            lines.Add($"• [{status}] {issue.Type} — {studentName}: {Truncate(issue.Details, 60)}");
                        }

                        var indexUrl = string.IsNullOrWhiteSpace(term)
                            ? "/Issue/Index"
                            : $"/Issue/Index?search={Uri.EscapeDataString(term)}";

                        return BuildResponse(
                            context,
                            "Issues",
                            string.Join("\n", lines),
                            new List<string> { "How do I report an issue?", "How do I mark an issue resolved?" },
                            new ActionSpec("View All Issues", indexUrl, "fas fa-exclamation-triangle", RoleManagementEnum.Issue),
                            new ActionSpec("Report New Issue", "/Issue/Create", "fas fa-plus-circle", RoleManagementEnum.Issue));
                    }

                    return BuildResponse(
                        context,
                        "Issues",
                        string.IsNullOrWhiteSpace(term)
                            ? "There are currently no issues recorded in the system."
                            : $"No issues matched \"{term}\".",
                        new List<string> { "How do I report an issue?" },
                        new ActionSpec("Report New Issue", "/Issue/Create", "fas fa-plus-circle", RoleManagementEnum.Issue),
                        new ActionSpec("Issues Page", "/Issue/Index", "fas fa-exclamation-triangle", RoleManagementEnum.Issue));
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to fetch issues.");
            }

            return BuildResponse(
                context,
                "Issues",
                "You can view, search, resolve, or report student issues on the Issue page.",
                new List<string> { "How do I report an issue?" },
                new ActionSpec("Open Issues", "/Issue/Index", "fas fa-exclamation-triangle", RoleManagementEnum.Issue),
                new ActionSpec("Report Issue", "/Issue/Create", "fas fa-plus-circle", RoleManagementEnum.Issue));
        }

        private async Task<ChatBotResponse> HandleLiveExamsAsync(string term, ChatBotUserContext context)
        {
            try
            {
                if (_examRepository != null)
                {
                    var paged = string.IsNullOrWhiteSpace(term)
                        ? await _examRepository.GetExamDetailAsync(1, 5)
                        : await _examRepository.GetExamDetailAsync(1, 5, term);
                    var exams = paged?.Results ?? new List<Exam>();
                    if (exams.Count > 0)
                    {
                        var total = paged!.TotalRecords > 0 ? paged.TotalRecords : exams.Count;
                        var lines = new List<string> { $"Found {total} exam record(s):" };
                        foreach (var exam in exams.Take(5))
                        {
                            lines.Add($"• {exam.Name} ({exam.ExamTypeDescription}) — Date: {exam.ExamDate}");
                        }

                        var url = string.IsNullOrWhiteSpace(term)
                            ? "/Exam/Index"
                            : $"/Exam/Index?search={Uri.EscapeDataString(term)}";

                        return BuildResponse(
                            context,
                            "Exams",
                            string.Join("\n", lines),
                            new List<string> { "How do I enter exam results?", "How do I create an exam?" },
                            new ActionSpec("Open Exams", url, "fas fa-file-alt", RoleManagementEnum.Exam),
                            new ActionSpec("View Results", "/Result/Index", "fas fa-poll", RoleManagementEnum.Result));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to fetch exams.");
            }

            return BuildResponse(
                context,
                "Exams",
                "You can view scheduled exams or create a new exam schedule from the Exam menu.",
                new List<string> { "How do I create an exam?", "How do I enter exam results?" },
                new ActionSpec("Open Exams", "/Exam/Index", "fas fa-file-alt", RoleManagementEnum.Exam));
        }

        private async Task<ChatBotResponse> HandleLiveBroadcastsAsync(ChatBotUserContext context)
        {
            try
            {
                if (_broadCastRepository != null)
                {
                    var notices = await _broadCastRepository.GetBroadCastMessageAsync() ?? new List<BroadCast>();
                    if (notices.Count > 0)
                    {
                        var lines = new List<string> { $"Latest active announcements ({notices.Count}):" };
                        foreach (var bc in notices.Take(5))
                        {
                            lines.Add($"• [{bc.MessagePriorityTypeDescription}] {Truncate(bc.Message, 80)} ({bc.MessageStartDate} - {bc.MessageEndDate})");
                        }

                        return BuildResponse(
                            context,
                            "Broadcasts",
                            string.Join("\n", lines),
                            new List<string> { "How do I send a broadcast?", "Upcoming exams" },
                            new ActionSpec("View All Broadcasts", "/BroadCast/Index", "fas fa-bullhorn", RoleManagementEnum.BroadCast));
                    }

                    return BuildResponse(
                        context,
                        "Broadcasts",
                        "There are no active broadcast announcements right now.",
                        new List<string> { "How do I send a broadcast?" },
                        new ActionSpec("Open Broadcasts", "/BroadCast/Index", "fas fa-bullhorn", RoleManagementEnum.BroadCast));
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to fetch broadcasts.");
            }

            return BuildResponse(
                context,
                "Broadcasts",
                "You can check active announcements using the comments icon in the top navigation bar or on the Broadcast page.",
                new List<string> { "How do I send a broadcast?" },
                new ActionSpec("Open Broadcasts", "/BroadCast/Index", "fas fa-bullhorn", RoleManagementEnum.BroadCast));
        }

        private async Task<ChatBotResponse> HandleLiveTimeTableAsync(string term, ChatBotUserContext context)
        {
            try
            {
                if (_timeTableRepository != null)
                {
                    var paged = string.IsNullOrWhiteSpace(term)
                        ? await _timeTableRepository.GetTimeTableListAsync(1, 5)
                        : await _timeTableRepository.GetTimeTableListAsync(1, 5, term);
                    var items = paged?.Results ?? new List<TimeTable>();
                    if (items.Count > 0)
                    {
                        var total = paged!.TotalRecords > 0 ? paged.TotalRecords : items.Count;
                        var lines = new List<string> { $"Timetable entries ({total} total):" };
                        foreach (var tt in items.Take(5))
                        {
                            var subject = string.IsNullOrWhiteSpace(tt.SubjectName) ? $"Subject #{tt.SubjectId}" : tt.SubjectName;
                            var teacher = string.IsNullOrWhiteSpace(tt.TeacherName) ? $"Teacher #{tt.TeacherId}" : tt.TeacherName;
                            lines.Add($"• {tt.Day} at {tt.Time}: {subject} — {teacher}");
                        }

                        var url = string.IsNullOrWhiteSpace(term)
                            ? "/TimeTable/Index"
                            : $"/TimeTable/Index?search={Uri.EscapeDataString(term)}";

                        return BuildResponse(
                            context,
                            "Timetable",
                            string.Join("\n", lines),
                            new List<string> { "How do I create a timetable?" },
                            new ActionSpec("Open TimeTable", url, "fas fa-table", RoleManagementEnum.TimeTable));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to fetch timetable.");
            }

            return BuildResponse(
                context,
                "Timetable",
                "You can view, search, and manage class schedules on the TimeTable page.",
                new List<string> { "How do I create a timetable?" },
                new ActionSpec("Open TimeTable", "/TimeTable/Index", "fas fa-table", RoleManagementEnum.TimeTable));
        }

        private async Task<ChatBotResponse> HandleLiveSubjectsAsync(string term, ChatBotUserContext context)
        {
            try
            {
                if (_subjectRepository != null)
                {
                    var paged = string.IsNullOrWhiteSpace(term)
                        ? await _subjectRepository.GetSubjectListAsync(1, 5)
                        : await _subjectRepository.GetSubjectListAsync(1, 5, term);
                    var subjects = paged?.Results ?? new List<Subject>();
                    if (subjects.Count > 0)
                    {
                        var total = paged!.TotalRecords > 0 ? paged.TotalRecords : subjects.Count;
                        var lines = new List<string> { $"Subjects ({total} total):" };
                        foreach (var sub in subjects.Take(5))
                        {
                            lines.Add($"• {sub.Name} ({sub.SubjectCode}) — Grade {sub.Grade}, {sub.SubjectType} [{sub.Status}]");
                        }

                        return BuildResponse(
                            context,
                            "Subjects",
                            string.Join("\n", lines),
                            new List<string> { "How do I add a subject?" },
                            new ActionSpec("Open Subjects", "/Subject/Index", "fas fa-book", RoleManagementEnum.Subject));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to fetch subjects.");
            }

            return BuildResponse(
                context,
                "Subjects",
                "You can view, search, and add subjects on the Subject page.",
                new List<string> { "How do I add a subject?" },
                new ActionSpec("Open Subjects", "/Subject/Index", "fas fa-book", RoleManagementEnum.Subject));
        }

        private async Task<ChatBotResponse> HandleLiveClassRoomsAsync(string term, ChatBotUserContext context)
        {
            try
            {
                if (_classRoomRepository != null)
                {
                    var paged = string.IsNullOrWhiteSpace(term)
                        ? await _classRoomRepository.GetClassroomListAsync(1, 5)
                        : await _classRoomRepository.GetClassroomListAsync(1, 5, term);
                    var classes = paged?.Results ?? new List<ClassRoom>();
                    if (classes.Count > 0)
                    {
                        var total = paged!.TotalRecords > 0 ? paged.TotalRecords : classes.Count;
                        var lines = new List<string> { $"Classrooms ({total} total):" };
                        foreach (var cr in classes.Take(5))
                        {
                            var teacherPart = string.IsNullOrWhiteSpace(cr.Name) ? "" : $" — Teacher: {cr.Name}";
                            lines.Add($"• Grade {cr.Grade} - Section {cr.Section}{teacherPart}");
                        }

                        return BuildResponse(
                            context,
                            "Classrooms",
                            string.Join("\n", lines),
                            new List<string> { "How do I assign students to a class?" },
                            new ActionSpec("Open Classrooms", "/ClassRoom/Index", "fas fa-school", RoleManagementEnum.Class),
                            new ActionSpec("Student Class Assignment", "/ClassRoomStudent/Index", "fas fa-users", RoleManagementEnum.StudentClass));
                    }
                }
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "ChatBot failed to fetch classrooms.");
            }

            return BuildResponse(
                context,
                "Classrooms",
                "You can view and manage classes on the Class page, and enroll students under Student Class.",
                new List<string> { "How do I assign students to a class?" },
                new ActionSpec("Open Classrooms", "/ClassRoom/Index", "fas fa-school", RoleManagementEnum.Class));
        }

        private ChatBotResponse MatchSolutionGuide(string original, string lower, ChatBotUserContext context)
        {
            // 1. Access Denied / Permissions / Role Management
            if (lower.Contains("role") || lower.Contains("permission") || lower.Contains("access denied") || lower.Contains("unauthorized") || lower.Contains("can't see") || lower.Contains("missing menu"))
            {
                var reply = context.IsAdmin
                    ? "To configure screen permissions for Teachers or Students:\n" +
                      "1. Open Role Management from the sidebar.\n" +
                      "2. Select the target Role Type (Teacher or Student).\n" +
                      "3. Check/uncheck Add, Edit, Delete, and View permissions per screen, then click Save.\n\n" +
                      "Tip: Users may need to log out and log back in for updated session permissions to take effect."
                    : "If you see \"Access Denied\" or a module is missing from your sidebar, your current role doesn't have permission for that screen.\n" +
                      "• Solution: Ask your school Administrator to enable access for your role in Role Management, then log out and sign back in.";

                return BuildResponse(
                    context,
                    "Roles & Permissions",
                    reply,
                    new List<string> { "How do I report an issue?", "Open Dashboard" },
                    new ActionSpec("Role Management", "/RoleManagement/Create", "fas fa-user-shield", AdminOnly: true),
                    new ActionSpec("Report Issue", "/Issue/Create", "fas fa-exclamation-triangle", RoleManagementEnum.Issue));
            }

            // 2. Teacher Attendance (check before student attendance)
            if ((lower.Contains("teacher") && (lower.Contains("attendance") || lower.Contains("attendence") || lower.Contains("present") || lower.Contains("absent"))))
            {
                return BuildResponse(
                    context,
                    "Teacher Attendance",
                    "To mark or view Teacher Attendance:\n" +
                    "1. Open Teacher Attendance from the sidebar.\n" +
                    "2. Toggle each teacher's status (Present / Absent) and click Save.\n" +
                    "3. Live Present and Absent teacher counts update automatically on the Dashboard.",
                    new List<string> { "Today's attendance summary", "How do I mark student attendance?" },
                    new ActionSpec("Teacher Attendance", "/TeacherAttendence/Index", "fas fa-user-check", RoleManagementEnum.TeacherAttendence),
                    new ActionSpec("Open Dashboard", "/Home/Index", "fas fa-tachometer-alt"));
            }

            // 3. Student Attendance (and troubleshooting empty student list!)
            if (lower.Contains("attendance") || lower.Contains("attendence") || lower.Contains("present") || lower.Contains("absent") || lower.Contains("on leave"))
            {
                return BuildResponse(
                    context,
                    "Attendance",
                    "To mark Student Attendance:\n" +
                    "1. Go to Attendance from the sidebar.\n" +
                    "2. Select the ClassRoom from the dropdown.\n" +
                    "3. Mark each student as Present, Absent, or On Leave and save.\n\n" +
                    "Troubleshooting — No students showing for a class?\n" +
                    "• Make sure students are assigned to that ClassRoom under Student Class (/ClassRoomStudent/Create) first.",
                    new List<string> { "Today's attendance summary", "How do I assign students to a class?" },
                    new ActionSpec("Mark Attendance", "/Attendence/Create", "fas fa-calendar-check", RoleManagementEnum.Attendence),
                    new ActionSpec("Assign Student Class", "/ClassRoomStudent/Create", "fas fa-users", RoleManagementEnum.StudentClass));
            }

            // 4. Results / Marks / Marksheet / Topper / Chart
            if (lower.Contains("result") || lower.Contains("mark") || lower.Contains("grade") || lower.Contains("topper") || lower.Contains("percentage") || lower.Contains("score"))
            {
                return BuildResponse(
                    context,
                    "Results",
                    "To enter or view Student Results:\n" +
                    "1. Ensure the Exam exists under Exam (/Exam/Index) and Subjects are created under Subject.\n" +
                    "2. Go to Result -> Create (/Result/Create).\n" +
                    "3. Select the ClassRoom, Exam Type, and Subject, enter each student's marks, and save.\n\n" +
                    "Tip: On the Dashboard, use the Exam Type dropdown (Quarterly, Half Yearly, Final, Monthly, Weekly) to filter class performance, or click Details -> Detail to view a student's full marksheet.",
                    new List<string> { "Upcoming exams", "How do I export data to Excel?" },
                    new ActionSpec("View Results", "/Result/Index", "fas fa-poll", RoleManagementEnum.Result),
                    new ActionSpec("Enter Marks", "/Result/Create", "fas fa-edit", RoleManagementEnum.Result));
            }

            // 5. Exams
            if (lower.Contains("exam") || lower.Contains("test schedule"))
            {
                return BuildResponse(
                    context,
                    "Exams",
                    "To schedule or manage Exams:\n" +
                    "1. Open Exam from the sidebar.\n" +
                    "2. Click Add/Create, pick the Exam Date, enter the Exam Name, and choose the Exam Type (Quarterly, Half Yearly, Final, Monthly, or Weekly).\n" +
                    "3. Upcoming exams automatically appear under Upcoming Events on the Dashboard.",
                    new List<string> { "Upcoming exams", "How do I enter exam results?" },
                    new ActionSpec("Open Exams", "/Exam/Index", "fas fa-file-alt", RoleManagementEnum.Exam),
                    new ActionSpec("Create Exam", "/Exam/Create", "fas fa-plus-circle", RoleManagementEnum.Exam));
            }

            // 6. Timetable / Schedule
            if (lower.Contains("timetable") || lower.Contains("time table") || lower.Contains("schedule") || lower.Contains("period"))
            {
                return BuildResponse(
                    context,
                    "Timetable",
                    "To create or update a Timetable slot:\n" +
                    "1. Open TimeTable from the sidebar.\n" +
                    "2. Click Create, select the Day, Time, Subject, and Teacher, then Save.\n" +
                    "3. Use the search bar on the TimeTable page to filter by day, teacher, or subject.",
                    new List<string> { "Show timetable", "List subjects" },
                    new ActionSpec("Open TimeTable", "/TimeTable/Index", "fas fa-table", RoleManagementEnum.TimeTable),
                    new ActionSpec("Add Timetable Slot", "/TimeTable/Create", "fas fa-plus-circle", RoleManagementEnum.TimeTable));
            }

            // 7. Student-Class Assignment
            if (lower.Contains("assign student") || lower.Contains("student class") || lower.Contains("enroll") || lower.Contains("classroomstudent") || (lower.Contains("student") && lower.Contains("class") && !lower.Contains("add student")))
            {
                return BuildResponse(
                    context,
                    "Student Class",
                    "To assign students to a ClassRoom:\n" +
                    "1. First create the ClassRoom under Class (/ClassRoom/Create) with Grade, Section, and Class Teacher.\n" +
                    "2. Open Student Class (/ClassRoomStudent/Create).\n" +
                    "3. Select the ClassRoom and assign the student(s) to it.\n\n" +
                    "This links students for Attendance and Result entry.",
                    new List<string> { "How do I mark student attendance?", "List classrooms" },
                    new ActionSpec("Student Class", "/ClassRoomStudent/Index", "fas fa-users", RoleManagementEnum.StudentClass),
                    new ActionSpec("Assign Student", "/ClassRoomStudent/Create", "fas fa-user-plus", RoleManagementEnum.StudentClass));
            }

            // 8. ClassRooms
            if (lower.Contains("classroom") || lower.Contains("class room") || lower.Contains("section") || lower.Contains("create class") || lower.Contains("add class"))
            {
                return BuildResponse(
                    context,
                    "Classrooms",
                    "To create or edit a ClassRoom:\n" +
                    "1. Go to Class (/ClassRoom/Index).\n" +
                    "2. Click Create, select the Grade, enter the Section (e.g., A, B), and assign the Teacher.\n" +
                    "3. After creating the class, enroll students in Student Class (/ClassRoomStudent/Index).",
                    new List<string> { "List classrooms", "How do I assign students to a class?" },
                    new ActionSpec("Open Classrooms", "/ClassRoom/Index", "fas fa-school", RoleManagementEnum.Class),
                    new ActionSpec("Create ClassRoom", "/ClassRoom/Create", "fas fa-plus-circle", RoleManagementEnum.Class));
            }

            // 9. Students
            if (lower.Contains("student") || lower.Contains("admission") || lower.Contains("roll number"))
            {
                return BuildResponse(
                    context,
                    "Students",
                    "To add, edit, or find Students:\n" +
                    "1. Open Student (/Student/Index) from the sidebar.\n" +
                    "2. Use the search bar to filter by name, class, or admission number, or click a row's Details button to view full profile info.\n" +
                    "3. Click Add Student to register a new student (requires Admission Number, Date, Class, Section, Roll Number, Academic Year, Email, Name, Parent Name, and Father Phone).\n\n" +
                    "Tip: You can also search from here by typing \"find student <name>\".",
                    new List<string> { "Find student", "How do I assign students to a class?", "How do I export data to Excel?" },
                    new ActionSpec("Open Students", "/Student/Index", "fas fa-user-graduate", RoleManagementEnum.Student),
                    new ActionSpec("Add Student", "/Student/Create", "fas fa-user-plus", RoleManagementEnum.Student));
            }

            // 10. Teachers
            if (lower.Contains("teacher") || lower.Contains("faculty") || lower.Contains("staff"))
            {
                return BuildResponse(
                    context,
                    "Teachers",
                    "To add, edit, or search Teachers:\n" +
                    "1. Open Teacher (/Teacher/Index) from the sidebar.\n" +
                    "2. Click Add Teacher and fill in Name, Email, Status, Date of Birth, Gender, Address, Phone, Designation (PRT/TGT/PGT/Principal), and Employment Type.\n" +
                    "3. Use the search box or Details modal to inspect teacher info, or Export to download Excel.\n\n" +
                    "Tip: Ask \"find teacher <name>\" here to search immediately.",
                    new List<string> { "Find teacher", "How do I mark teacher attendance?" },
                    new ActionSpec("Open Teachers", "/Teacher/Index", "fas fa-chalkboard-teacher", RoleManagementEnum.Teacher),
                    new ActionSpec("Add Teacher", "/Teacher/Create", "fas fa-user-plus", RoleManagementEnum.Teacher));
            }

            // 11. Subjects
            if (lower.Contains("subject") || lower.Contains("course") || lower.Contains("curriculum"))
            {
                return BuildResponse(
                    context,
                    "Subjects",
                    "To manage Subjects:\n" +
                    "1. Open Subject (/Subject/Index) from the sidebar.\n" +
                    "2. Click Create and provide a non-empty Subject Code, Subject Name, Grade, Subject Type (e.g., Core), Status, and Description.\n" +
                    "3. Subjects are used in both TimeTable and Result entry.",
                    new List<string> { "List subjects", "How do I create a timetable?" },
                    new ActionSpec("Open Subjects", "/Subject/Index", "fas fa-book", RoleManagementEnum.Subject),
                    new ActionSpec("Add Subject", "/Subject/Create", "fas fa-plus-circle", RoleManagementEnum.Subject));
            }

            // 12. Issues / Support / Problems
            if (lower.Contains("issue") || lower.Contains("problem") || lower.Contains("complaint") || lower.Contains("ticket") || lower.Contains("resolve") || lower.Contains("bug"))
            {
                return BuildResponse(
                    context,
                    "Issues",
                    "To report or resolve an Issue:\n" +
                    "1. Open Issue -> Create (/Issue/Create) to log a new issue.\n" +
                    "2. Select the Student, enter the Issue Type and Details, and Save.\n" +
                    "3. To mark an issue resolved, open Issue (/Issue/Index), edit the issue, check \"Resolve\", and save.",
                    new List<string> { "Show open issues", "How do I export data to Excel?" },
                    new ActionSpec("Open Issues", "/Issue/Index", "fas fa-exclamation-triangle", RoleManagementEnum.Issue),
                    new ActionSpec("Report New Issue", "/Issue/Create", "fas fa-plus-circle", RoleManagementEnum.Issue));
            }

            // 13. Broadcasts / Announcements / Notifications
            if (lower.Contains("broadcast") || lower.Contains("announcement") || lower.Contains("notice") || lower.Contains("notification") || lower.Contains("alert"))
            {
                return BuildResponse(
                    context,
                    "Broadcasts",
                    "To publish a Broadcast announcement:\n" +
                    "1. Open Broad Cast (/BroadCast/Create).\n" +
                    "2. Enter the Message, select Priority, choose Start Date and End Date, and tick whether it targets Students and/or Teachers.\n" +
                    "3. Active messages appear in the top navbar comments dropdown for easy visibility.",
                    new List<string> { "Latest announcements", "Upcoming exams" },
                    new ActionSpec("View Broadcasts", "/BroadCast/Index", "fas fa-bullhorn", RoleManagementEnum.BroadCast),
                    new ActionSpec("Create Broadcast", "/BroadCast/Create", "fas fa-plus-circle", RoleManagementEnum.BroadCast));
            }

            // 14. Export / Excel / Search / Pagination
            if (lower.Contains("export") || lower.Contains("excel") || lower.Contains("download") || lower.Contains("xlsx") || lower.Contains("report"))
            {
                return BuildResponse(
                    context,
                    "Reports & Export",
                    "You can export records to Excel (.xlsx) on Student, Teacher, Subject, Class, Student Class, Exam, TimeTable, Result, and Issue pages:\n" +
                    "1. Open the module page you want to export.\n" +
                    "2. Click the Export button near the top of the table to download the `.xlsx` spreadsheet.",
                    new List<string> { "Open Students", "View Results", "Show open issues" },
                    new ActionSpec("Export Students", "/Student/Index", "fas fa-file-excel", RoleManagementEnum.Student),
                    new ActionSpec("Export Results", "/Result/Index", "fas fa-file-excel", RoleManagementEnum.Result));
            }

            // 15. Password / Login / Account
            if (lower.Contains("password") || lower.Contains("login") || lower.Contains("sign in") || lower.Contains("logout") || lower.Contains("otp"))
            {
                return BuildResponse(
                    context,
                    "Account & Login",
                    "Account & Login tips:\n" +
                    "• Always select the matching Role (Admin, Teacher, or Student) on the Login screen.\n" +
                    "• To reset a forgotten password, use \"Forgot Password?\" on the Login page to verify via email OTP.\n" +
                    "• To switch accounts or refresh role permissions, click Log Out in the top-right navbar.",
                    new List<string> { "How do I manage role permissions?", "Open Dashboard" },
                    new ActionSpec("Open Dashboard", "/Home/Index", "fas fa-tachometer-alt"));
            }

            // 16. Context-aware fallback
            return BuildContextualFallback(original, context);
        }

        private ChatBotResponse BuildContextualFallback(string query, ChatBotUserContext context)
        {
            var currentPageHint = !string.IsNullOrWhiteSpace(context.CurrentPage)
                ? $" (current page: {context.CurrentPage})"
                : string.Empty;

            var reply = $"I couldn't find an exact match for \"{Truncate(query, 60)}\"{currentPageHint}, but here is how I can help:\n\n" +
                        "• Search live records: \"find student <name>\", \"find teacher <name>\", \"show open issues\", \"upcoming exams\"\n" +
                        "• Step-by-step guides: ask about Attendance, Results, Exams, Timetable, Classrooms, Broadcasts, Excel Export, or Role Permissions\n" +
                        "• Still stuck? Log a support ticket directly on the Issue page.";

            return BuildResponse(
                context,
                "General",
                reply,
                GetStarterSuggestions(context),
                new ActionSpec("Open Dashboard", "/Home/Index", "fas fa-tachometer-alt"),
                new ActionSpec("Report an Issue", "/Issue/Create", "fas fa-exclamation-triangle", RoleManagementEnum.Issue));
        }

        private ChatBotResponse BuildResponse(
            ChatBotUserContext context,
            string category,
            string reply,
            List<string> suggestions,
            params ActionSpec[] actionSpecs)
        {
            var actions = new List<ChatBotActionLink>();
            foreach (var spec in actionSpecs)
            {
                if (spec.AdminOnly && !context.IsAdmin)
                {
                    continue;
                }

                if (spec.RequiredScreen.HasValue && !context.CanAccessScreen(spec.RequiredScreen.Value))
                {
                    continue;
                }

                actions.Add(new ChatBotActionLink
                {
                    Label = spec.Label,
                    Url = spec.Url,
                    IconClass = spec.IconClass
                });
            }

            return new ChatBotResponse
            {
                Category = category,
                Reply = reply,
                Actions = actions,
                SuggestedQuestions = suggestions
            };
        }

        private static ActionSpec CreateAction(string label, string url, string iconClass)
            => new(label, url, iconClass);

        private static string Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var trimmed = value.Trim();
            return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength] + "...";
        }

        private sealed record ActionSpec(
            string Label,
            string Url,
            string IconClass,
            RoleManagementEnum? RequiredScreen = null,
            bool AdminOnly = false);
    }
}

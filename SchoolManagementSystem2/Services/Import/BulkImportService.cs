using ClosedXML.Excel;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SchoolManagementSystem2.Services.Import
{
    public class BulkImportService : IBulkImportService
    {
        public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
        public const int MaxRowsPerImport = 2000;
        private const string DefaultTeacherPassword = "Teacher@123";
        private const string DefaultStudentPassword = "Student@123";

        private static readonly Regex EmailRegex = new(@"^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$", RegexOptions.Compiled);

        private static readonly IReadOnlyList<BulkImportTemplateSpec> TemplateSpecs = new List<BulkImportTemplateSpec>
        {
            new()
            {
                Entity = BulkImportEntity.Teacher,
                DisplayName = "Teachers",
                Description = "Bulk add teacher accounts with automatic BCrypt password hashing and duplicate checks.",
                Headers = new[]
                {
                    "EmployeeId", "Name", "Email", "Password", "Gender", "DateOfBirth", "Phone", "Address",
                    "Designation", "Specialization", "Qualification", "EmploymentType", "Status",
                    "EmergencyContact", "BloodGroup", "DateOfJoining"
                },
                RequiredHeaders = new[] { "Name", "Email", "Gender", "DateOfBirth", "Phone", "Address", "EmploymentType" },
                SampleRow = new[]
                {
                    "EMP101", "Riya Kapoor", "riya.kapoor@vidhyalayam.edu.in", "Teacher@123", "Female", "1992-05-14",
                    "9825012345", "14, Civil Lines, Pune", "TGT", "English", "M.A., B.Ed.", "Full-Time", "Active",
                    "9825099999", "O+", "2026-04-01"
                },
                Notes = "Password defaults to Teacher@123 if left blank. Gender: Male/Female. EmploymentType: Full-Time/Part-Time/Contract. Status: Active/Inactive/On Leave."
            },
            new()
            {
                Entity = BulkImportEntity.Student,
                DisplayName = "Students",
                Description = "Bulk add student records with automatic BCrypt password hashing and duplicate checks.",
                Headers = new[]
                {
                    "AdmissionNumber", "AdmissionDate", "Class", "Section", "RollNumber", "AcademicYear",
                    "Name", "ParentName", "FatherPhone", "MotherPhone", "GuardianName", "GuardianRelationship",
                    "EmergencyContact", "Email", "Password", "Gender", "DateOfBirth", "Phone", "Address",
                    "BloodGroup", "PreviousSchool", "StudentStatus"
                },
                RequiredHeaders = new[]
                {
                    "AdmissionNumber", "AdmissionDate", "Class", "Section", "RollNumber", "AcademicYear",
                    "Name", "ParentName", "FatherPhone", "EmergencyContact", "Email", "Gender", "DateOfBirth", "Phone", "Address"
                },
                SampleRow = new[]
                {
                    "ADM-2026-201", "2026-04-10", "Class 5", "A", "2001", "2026-27",
                    "Aarav Sharma", "Rajesh Sharma / Sunita Sharma", "9800112233", "9900112233",
                    "Rajesh Sharma", "Father", "9800112233", "aarav.sharma.201@student.vidhyalayam.edu.in",
                    "Student@123", "Male", "2016-08-21", "9700112233", "22, Vijay Nagar, Indore",
                    "B+", "Sunrise Public School", "Active"
                },
                Notes = "Password defaults to Student@123 if left blank. StudentStatus: Active/Inactive/Transferred. Dates accept yyyy-MM-dd or dd-MM-yyyy."
            },
            new()
            {
                Entity = BulkImportEntity.Subject,
                DisplayName = "Subjects",
                Description = "Bulk add curriculum subjects with subject codes, grades, and descriptions.",
                Headers = new[] { "SubjectCode", "Name", "Grade", "SubjectType", "Status", "Description" },
                RequiredHeaders = new[] { "SubjectCode", "Name", "Grade", "Description" },
                SampleRow = new[] { "SUB-101", "Computer Science", "10", "Core", "Active", "Foundations of programming and digital literacy" },
                Notes = "SubjectType defaults to Core. Status defaults to Active."
            },
            new()
            {
                Entity = BulkImportEntity.ClassRoom,
                DisplayName = "Classes",
                Description = "Bulk create classes/sections and assign each class teacher by Employee ID, Email, or Teacher ID.",
                Headers = new[] { "Section", "Grade", "TeacherId", "EmployeeId", "TeacherEmail" },
                RequiredHeaders = new[] { "Section", "Grade" },
                SampleRow = new[] { "Fifth", "C", "", "EMP007", "" },
                Notes = "Follows existing DB convention: Section = class name (e.g., First, Fifth, Tenth), Grade = section letter (e.g., A, B, C). Provide one of TeacherId, EmployeeId, or TeacherEmail."
            },
            new()
            {
                Entity = BulkImportEntity.ClassRoomStudent,
                DisplayName = "Student Class Assignments",
                Description = "Bulk assign students to classrooms using Admission Number, Student Email, or Student ID.",
                Headers = new[] { "ClassRoomId", "Section", "Grade", "StudentId", "AdmissionNumber", "StudentEmail" },
                RequiredHeaders = Array.Empty<string>(),
                SampleRow = new[] { "", "First", "B", "", "ADM-2026-001", "" },
                Notes = "Identify classroom using ClassRoomId OR Section + Grade. Identify student using StudentId, AdmissionNumber, OR StudentEmail."
            },
            new()
            {
                Entity = BulkImportEntity.TimeTable,
                DisplayName = "TimeTable",
                Description = "Bulk assign teacher-subject timetable periods by Day and Time.",
                Headers = new[] { "Day", "Time", "TeacherId", "EmployeeId", "TeacherEmail", "SubjectId", "SubjectCode", "SubjectName" },
                RequiredHeaders = new[] { "Day", "Time" },
                SampleRow = new[] { "Monday", "10:00-11:00", "", "EMP007", "", "", "SUB-011", "" },
                Notes = "Provide one teacher identifier (TeacherId, EmployeeId, or TeacherEmail) and one subject identifier (SubjectId, SubjectCode, or SubjectName)."
            }
        };

        private readonly ITeacherRepository _teacherRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IClassRoomRepository _classRoomRepository;
        private readonly IClassRoomStudentRepository _classRoomStudentRepository;
        private readonly ITimeTableRepository _timeTableRepository;

        public BulkImportService(
            ITeacherRepository teacherRepository,
            IStudentRepository studentRepository,
            ISubjectRepository subjectRepository,
            IClassRoomRepository classRoomRepository,
            IClassRoomStudentRepository classRoomStudentRepository,
            ITimeTableRepository timeTableRepository)
        {
            _teacherRepository = teacherRepository;
            _studentRepository = studentRepository;
            _subjectRepository = subjectRepository;
            _classRoomRepository = classRoomRepository;
            _classRoomStudentRepository = classRoomStudentRepository;
            _timeTableRepository = timeTableRepository;
        }

        public IReadOnlyList<BulkImportTemplateSpec> GetSupportedEntities() => TemplateSpecs;

        public BulkImportTemplateSpec GetTemplateSpec(BulkImportEntity entity)
            => TemplateSpecs.First(s => s.Entity == entity);

        public bool TryParseEntity(string? rawEntity, out BulkImportEntity entity)
        {
            if (string.IsNullOrWhiteSpace(rawEntity))
            {
                entity = default;
                return false;
            }

            var normalized = rawEntity.Trim().Replace("-", "", StringComparison.Ordinal).Replace("_", "", StringComparison.Ordinal).ToLowerInvariant();
            entity = normalized switch
            {
                "teacher" or "teachers" => BulkImportEntity.Teacher,
                "student" or "students" => BulkImportEntity.Student,
                "subject" or "subjects" => BulkImportEntity.Subject,
                "classroom" or "classrooms" or "class" or "classes" => BulkImportEntity.ClassRoom,
                "classroomstudent" or "classroomstudents" or "studentclass" or "studentclasses" => BulkImportEntity.ClassRoomStudent,
                "timetable" or "timetables" => BulkImportEntity.TimeTable,
                _ => (BulkImportEntity)(-1)
            };

            return Enum.IsDefined(entity);
        }

        public byte[] GenerateTemplateExcel(BulkImportEntity entity)
        {
            var spec = GetTemplateSpec(entity);
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(spec.DisplayName.Length > 31 ? spec.DisplayName[..31] : spec.DisplayName);

            for (int c = 0; c < spec.Headers.Length; c++)
            {
                var headerCell = worksheet.Cell(1, c + 1);
                headerCell.Value = spec.Headers[c];
                headerCell.Style.Font.Bold = true;
                headerCell.Style.Font.FontColor = XLColor.White;
                headerCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
                headerCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            for (int c = 0; c < spec.SampleRow.Length && c < spec.Headers.Length; c++)
            {
                worksheet.Cell(2, c + 1).SetValue(spec.SampleRow[c]);
            }

            worksheet.SheetView.FreezeRows(1);
            for (int c = 0; c < spec.Headers.Length; c++)
            {
                int headerLen = spec.Headers[c].Length;
                int sampleLen = c < spec.SampleRow.Length ? spec.SampleRow[c].Length : 0;
                worksheet.Column(c + 1).Width = Math.Clamp(Math.Max(headerLen, sampleLen) + 4, 14, 42);
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GenerateTemplateCsv(BulkImportEntity entity)
        {
            var spec = GetTemplateSpec(entity);
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", spec.Headers.Select(EscapeCsv)));
            sb.AppendLine(string.Join(",", spec.SampleRow.Select(EscapeCsv)));
            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        }

        public async Task<BulkImportResult> ImportAsync(BulkImportEntity entity, Stream fileStream, string fileName, int userId)
        {
            ArgumentNullException.ThrowIfNull(fileStream);

            var result = new BulkImportResult
            {
                Entity = entity.ToString(),
                FileName = fileName ?? string.Empty
            };

            var ext = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
            if (ext != ".xlsx" && ext != ".csv")
            {
                result.FailedCount = 1;
                result.Errors.Add(new BulkImportRowError { RowNumber = 0, Message = "Only .xlsx (Excel) and .csv files are supported." });
                return result;
            }

            if (fileStream.CanSeek && fileStream.Length > MaxFileSizeBytes)
            {
                result.FailedCount = 1;
                result.Errors.Add(new BulkImportRowError { RowNumber = 0, Message = "File size exceeds the 5 MB limit." });
                return result;
            }

            List<Dictionary<string, string>> rows;
            try
            {
                rows = ext == ".xlsx" ? ReadExcelRows(fileStream) : ReadCsvRows(fileStream);
            }
            catch (Exception ex)
            {
                result.FailedCount = 1;
                result.Errors.Add(new BulkImportRowError { RowNumber = 0, Message = $"Could not parse file: {ex.Message}" });
                return result;
            }

            if (rows.Count == 0)
            {
                result.FailedCount = 1;
                result.Errors.Add(new BulkImportRowError { RowNumber = 0, Message = "The uploaded file contains no data rows." });
                return result;
            }

            if (rows.Count > MaxRowsPerImport)
            {
                result.FailedCount = 1;
                result.Errors.Add(new BulkImportRowError { RowNumber = 0, Message = $"Maximum {MaxRowsPerImport} rows allowed per upload (found {rows.Count})." });
                return result;
            }

            result.TotalRows = rows.Count;

            switch (entity)
            {
                case BulkImportEntity.Teacher:
                    await ImportTeachersAsync(rows, userId, result);
                    break;
                case BulkImportEntity.Student:
                    await ImportStudentsAsync(rows, userId, result);
                    break;
                case BulkImportEntity.Subject:
                    await ImportSubjectsAsync(rows, userId, result);
                    break;
                case BulkImportEntity.ClassRoom:
                    await ImportClassRoomsAsync(rows, userId, result);
                    break;
                case BulkImportEntity.ClassRoomStudent:
                    await ImportClassRoomStudentsAsync(rows, userId, result);
                    break;
                case BulkImportEntity.TimeTable:
                    await ImportTimeTablesAsync(rows, userId, result);
                    break;
                default:
                    result.FailedCount = 1;
                    result.Errors.Add(new BulkImportRowError { RowNumber = 0, Message = $"Unsupported entity: {entity}." });
                    break;
            }

            return result;
        }

        private async Task ImportTeachersAsync(List<Dictionary<string, string>> rows, int userId, BulkImportResult result)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                int rowNum = i + 2;
                var row = rows[i];
                var name = GetVal(row, "Name", "FullName", "TeacherName");
                var email = GetVal(row, "Email", "EmailAddress");
                var identifier = !string.IsNullOrWhiteSpace(email) ? email : name;

                try
                {
                    var empId = GetVal(row, "EmployeeId", "EmpId");
                    var sex = NormalizeGender(GetVal(row, "Gender", "Sex"));
                    var dobRaw = GetVal(row, "DateOfBirth", "DOB");
                    var phone = GetVal(row, "Phone", "PhoneNumber", "Mobile");
                    var address = GetVal(row, "Address");
                    var employmentType = GetVal(row, "EmploymentType");
                    var designation = GetVal(row, "Designation");
                    var specialization = GetVal(row, "Specialization", "Subject");
                    var qualification = GetVal(row, "Qualification");
                    var status = GetVal(row, "Status");
                    var emergencyContact = GetVal(row, "EmergencyContact");
                    var bloodGroup = GetVal(row, "BloodGroup");
                    var dojRaw = GetVal(row, "DateOfJoining", "DOJ");
                    var password = GetVal(row, "Password", "DefaultPassword");

                    var missing = new List<string>();
                    if (string.IsNullOrWhiteSpace(name)) missing.Add("Name");
                    if (string.IsNullOrWhiteSpace(email)) missing.Add("Email");
                    if (string.IsNullOrWhiteSpace(sex)) missing.Add("Gender");
                    if (string.IsNullOrWhiteSpace(dobRaw)) missing.Add("DateOfBirth");
                    if (string.IsNullOrWhiteSpace(phone)) missing.Add("Phone");
                    if (string.IsNullOrWhiteSpace(address)) missing.Add("Address");
                    if (string.IsNullOrWhiteSpace(employmentType)) missing.Add("EmploymentType");

                    if (missing.Count > 0)
                    {
                        FailRow(result, rowNum, identifier, $"Missing required field(s): {string.Join(", ", missing)}.");
                        continue;
                    }

                    if (!EmailRegex.IsMatch(email))
                    {
                        FailRow(result, rowNum, identifier, $"Invalid email format: {email}.");
                        continue;
                    }

                    if (!Teacher.GenderOptions.Contains(sex, StringComparer.OrdinalIgnoreCase))
                    {
                        FailRow(result, rowNum, identifier, $"Invalid Gender '{sex}'. Allowed: {string.Join(", ", Teacher.GenderOptions)}.");
                        continue;
                    }

                    if (!TryParseFlexibleDate(dobRaw, out var dob))
                    {
                        FailRow(result, rowNum, identifier, $"Invalid DateOfBirth '{dobRaw}'.");
                        continue;
                    }

                    var matchedEmployment = Teacher.EmploymentTypeOptions.FirstOrDefault(x => x.Equals(employmentType, StringComparison.OrdinalIgnoreCase));
                    if (matchedEmployment == null)
                    {
                        FailRow(result, rowNum, identifier, $"Invalid EmploymentType '{employmentType}'. Allowed: {string.Join(", ", Teacher.EmploymentTypeOptions)}.");
                        continue;
                    }

                    var matchedDesignation = string.IsNullOrWhiteSpace(designation)
                        ? string.Empty
                        : Teacher.DesignationOptions.FirstOrDefault(x => x.Equals(designation, StringComparison.OrdinalIgnoreCase));
                    if (matchedDesignation == null)
                    {
                        FailRow(result, rowNum, identifier, $"Invalid Designation '{designation}'. Allowed: {string.Join(", ", Teacher.DesignationOptions)}.");
                        continue;
                    }

                    var matchedStatus = string.IsNullOrWhiteSpace(status)
                        ? "Active"
                        : Teacher.StatusOptions.FirstOrDefault(x => x.Equals(status, StringComparison.OrdinalIgnoreCase));
                    if (matchedStatus == null)
                    {
                        FailRow(result, rowNum, identifier, $"Invalid Status '{status}'. Allowed: {string.Join(", ", Teacher.StatusOptions)}.");
                        continue;
                    }

                    var matchedBloodGroup = string.IsNullOrWhiteSpace(bloodGroup)
                        ? string.Empty
                        : Teacher.BloodGroupOptions.FirstOrDefault(x => x.Equals(bloodGroup, StringComparison.OrdinalIgnoreCase));
                    if (matchedBloodGroup == null)
                    {
                        FailRow(result, rowNum, identifier, $"Invalid BloodGroup '{bloodGroup}'.");
                        continue;
                    }

                    DateTime doj = DateTime.Today;
                    if (!string.IsNullOrWhiteSpace(dojRaw) && !TryParseFlexibleDate(dojRaw, out doj))
                    {
                        FailRow(result, rowNum, identifier, $"Invalid DateOfJoining '{dojRaw}'.");
                        continue;
                    }

                    var teacher = new Teacher
                    {
                        TeacherId = 0,
                        EmployeeId = empId,
                        Name = name,
                        Email = email,
                        Password = string.IsNullOrWhiteSpace(password) ? DefaultTeacherPassword : password,
                        Sex = Teacher.GenderOptions.First(x => x.Equals(sex, StringComparison.OrdinalIgnoreCase)),
                        DateOfBirth = dob,
                        Phone = phone,
                        Address = address,
                        Designation = matchedDesignation,
                        Specialization = specialization,
                        Qualification = qualification,
                        EmploymentType = matchedEmployment,
                        Status = matchedStatus,
                        EmergencyContact = emergencyContact,
                        BloodGroup = matchedBloodGroup,
                        DateOfJoining = doj,
                        CreatedBy = userId
                    };

                    int code = await _teacherRepository.InsertUpdateTeacherAsync(teacher);
                    if (code == 0)
                    {
                        result.InsertedCount++;
                    }
                    else if (code == 1)
                    {
                        SkipRow(result, rowNum, identifier, "Duplicate email address.");
                    }
                    else if (code == 2)
                    {
                        SkipRow(result, rowNum, identifier, $"Duplicate Employee ID '{empId}'.");
                    }
                    else
                    {
                        FailRow(result, rowNum, identifier, $"Unexpected database result code: {code}.");
                    }
                }
                catch (Exception ex)
                {
                    FailRow(result, rowNum, identifier, ex.Message);
                }
            }
        }

        private async Task ImportStudentsAsync(List<Dictionary<string, string>> rows, int userId, BulkImportResult result)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                int rowNum = i + 2;
                var row = rows[i];
                var admNo = GetVal(row, "AdmissionNumber", "AdmissionNo");
                var name = GetVal(row, "Name", "FullName", "StudentName");
                var email = GetVal(row, "Email", "EmailAddress");
                var identifier = !string.IsNullOrWhiteSpace(admNo) ? admNo : (!string.IsNullOrWhiteSpace(email) ? email : name);

                try
                {
                    var admDateRaw = GetVal(row, "AdmissionDate");
                    var className = GetVal(row, "Class");
                    var section = GetVal(row, "Section");
                    var rollNo = GetVal(row, "RollNumber", "RollNo");
                    var academicYear = GetVal(row, "AcademicYear");
                    var parentName = GetVal(row, "ParentName", "Parents");
                    var fatherPhone = GetVal(row, "FatherPhone");
                    var motherPhone = GetVal(row, "MotherPhone");
                    var guardianName = GetVal(row, "GuardianName");
                    var guardianRel = GetVal(row, "GuardianRelationship");
                    var emergencyContact = GetVal(row, "EmergencyContact");
                    var sex = NormalizeGender(GetVal(row, "Gender", "Sex"));
                    var dobRaw = GetVal(row, "DateOfBirth", "DOB");
                    var phone = GetVal(row, "Phone", "PhoneNumber", "Mobile");
                    var address = GetVal(row, "Address");
                    var bloodGroup = GetVal(row, "BloodGroup");
                    var prevSchool = GetVal(row, "PreviousSchool");
                    var status = GetVal(row, "StudentStatus", "Status");
                    var password = GetVal(row, "Password", "DefaultPassword");

                    var missing = new List<string>();
                    if (string.IsNullOrWhiteSpace(admNo)) missing.Add("AdmissionNumber");
                    if (string.IsNullOrWhiteSpace(admDateRaw)) missing.Add("AdmissionDate");
                    if (string.IsNullOrWhiteSpace(className)) missing.Add("Class");
                    if (string.IsNullOrWhiteSpace(section)) missing.Add("Section");
                    if (string.IsNullOrWhiteSpace(rollNo)) missing.Add("RollNumber");
                    if (string.IsNullOrWhiteSpace(academicYear)) missing.Add("AcademicYear");
                    if (string.IsNullOrWhiteSpace(name)) missing.Add("Name");
                    if (string.IsNullOrWhiteSpace(parentName)) missing.Add("ParentName");
                    if (string.IsNullOrWhiteSpace(fatherPhone)) missing.Add("FatherPhone");
                    if (string.IsNullOrWhiteSpace(emergencyContact)) missing.Add("EmergencyContact");
                    if (string.IsNullOrWhiteSpace(email)) missing.Add("Email");
                    if (string.IsNullOrWhiteSpace(sex)) missing.Add("Gender");
                    if (string.IsNullOrWhiteSpace(dobRaw)) missing.Add("DateOfBirth");
                    if (string.IsNullOrWhiteSpace(phone)) missing.Add("Phone");
                    if (string.IsNullOrWhiteSpace(address)) missing.Add("Address");

                    if (missing.Count > 0)
                    {
                        FailRow(result, rowNum, identifier, $"Missing required field(s): {string.Join(", ", missing)}.");
                        continue;
                    }

                    if (!EmailRegex.IsMatch(email))
                    {
                        FailRow(result, rowNum, identifier, $"Invalid email format: {email}.");
                        continue;
                    }

                    if (!TryParseFlexibleDate(admDateRaw, out var admDate))
                    {
                        FailRow(result, rowNum, identifier, $"Invalid AdmissionDate '{admDateRaw}'.");
                        continue;
                    }

                    if (!TryParseFlexibleDate(dobRaw, out var dob))
                    {
                        FailRow(result, rowNum, identifier, $"Invalid DateOfBirth '{dobRaw}'.");
                        continue;
                    }

                    var matchedStatus = string.IsNullOrWhiteSpace(status)
                        ? "Active"
                        : Student.StudentStatusOptions.FirstOrDefault(x => x.Equals(status, StringComparison.OrdinalIgnoreCase));
                    if (matchedStatus == null)
                    {
                        FailRow(result, rowNum, identifier, $"Invalid StudentStatus '{status}'. Allowed: {string.Join(", ", Student.StudentStatusOptions)}.");
                        continue;
                    }

                    var matchedBloodGroup = string.IsNullOrWhiteSpace(bloodGroup)
                        ? string.Empty
                        : Student.BloodGroupOptions.FirstOrDefault(x => x.Equals(bloodGroup, StringComparison.OrdinalIgnoreCase));
                    if (matchedBloodGroup == null)
                    {
                        FailRow(result, rowNum, identifier, $"Invalid BloodGroup '{bloodGroup}'.");
                        continue;
                    }

                    var student = new Student
                    {
                        StudentId = 0,
                        AdmissionNumber = admNo,
                        AdmissionDate = admDate,
                        Class = className,
                        Section = section,
                        RollNumber = rollNo,
                        AcademicYear = academicYear,
                        Name = name,
                        ParentName = parentName,
                        FatherPhone = fatherPhone,
                        MotherPhone = motherPhone,
                        GuardianName = guardianName,
                        GuardianRelationship = guardianRel,
                        EmergencyContact = emergencyContact,
                        Email = email,
                        Password = string.IsNullOrWhiteSpace(password) ? DefaultStudentPassword : password,
                        Sex = sex,
                        DateOfBirth = dob,
                        Phone = phone,
                        Address = address,
                        BloodGroup = matchedBloodGroup,
                        PreviousSchool = prevSchool,
                        StudentStatus = matchedStatus,
                        DateOfJoining = admDate,
                        CreatedBy = userId
                    };

                    int code = await _studentRepository.InsertUpdateStudentAsync(student);
                    if (code == 0)
                    {
                        result.InsertedCount++;
                    }
                    else if (code == 1)
                    {
                        SkipRow(result, rowNum, identifier, "Duplicate email address.");
                    }
                    else if (code == 2)
                    {
                        SkipRow(result, rowNum, identifier, $"Duplicate Admission Number '{admNo}'.");
                    }
                    else
                    {
                        FailRow(result, rowNum, identifier, $"Unexpected database result code: {code}.");
                    }
                }
                catch (Exception ex)
                {
                    FailRow(result, rowNum, identifier, ex.Message);
                }
            }
        }

        private async Task ImportSubjectsAsync(List<Dictionary<string, string>> rows, int userId, BulkImportResult result)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                int rowNum = i + 2;
                var row = rows[i];
                var subjectCode = GetVal(row, "SubjectCode", "Code");
                var name = GetVal(row, "Name", "SubjectName");
                var identifier = !string.IsNullOrWhiteSpace(subjectCode) ? subjectCode : name;

                try
                {
                    var gradeRaw = GetVal(row, "Grade");
                    var subjectType = GetVal(row, "SubjectType", "Type");
                    var status = GetVal(row, "Status");
                    var description = GetVal(row, "Description");

                    if (string.IsNullOrWhiteSpace(subjectCode) || string.IsNullOrWhiteSpace(name) ||
                        string.IsNullOrWhiteSpace(gradeRaw) || string.IsNullOrWhiteSpace(description))
                    {
                        FailRow(result, rowNum, identifier, "SubjectCode, Name, Grade, and Description are required.");
                        continue;
                    }

                    if (!int.TryParse(gradeRaw, out int grade) || grade < 1 || grade > 12)
                    {
                        FailRow(result, rowNum, identifier, $"Invalid Grade '{gradeRaw}'. Must be an integer between 1 and 12.");
                        continue;
                    }

                    var subject = new Subject
                    {
                        SubjectId = 0,
                        SubjectCode = subjectCode,
                        Name = name,
                        Grade = grade,
                        SubjectType = string.IsNullOrWhiteSpace(subjectType) ? "Core" : subjectType,
                        Status = string.IsNullOrWhiteSpace(status) ? "Active" : status,
                        Description = description,
                        CreatedBy = userId,
                        ModifiedBy = userId
                    };

                    int code = await _subjectRepository.InsertUpdateSubjectAsync(subject);
                    if (code > 0)
                    {
                        result.InsertedCount++;
                    }
                    else if (code == -2)
                    {
                        SkipRow(result, rowNum, identifier, $"Duplicate Subject Code '{subjectCode}'.");
                    }
                    else
                    {
                        FailRow(result, rowNum, identifier, $"Failed to insert subject (code {code}).");
                    }
                }
                catch (Exception ex)
                {
                    FailRow(result, rowNum, identifier, ex.Message);
                }
            }
        }

        private async Task ImportClassRoomsAsync(List<Dictionary<string, string>> rows, int userId, BulkImportResult result)
        {
            var teachers = await _teacherRepository.GetTeachersAsync() ?? new List<Teacher>();
            var existingClasses = await _classRoomRepository.GetClassRoomNameAsync() ?? new List<ClassRoom>();
            var existingKeys = existingClasses
                .Select(c => $"{c.Section?.Trim().ToLowerInvariant()}|{c.Grade?.Trim().ToLowerInvariant()}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < rows.Count; i++)
            {
                int rowNum = i + 2;
                var row = rows[i];
                var section = GetVal(row, "Section", "ClassName");
                var grade = GetVal(row, "Grade", "SectionLetter");
                var identifier = $"{section}-{grade}".Trim('-');

                try
                {
                    if (string.IsNullOrWhiteSpace(section) || string.IsNullOrWhiteSpace(grade))
                    {
                        FailRow(result, rowNum, identifier, "Section and Grade are required.");
                        continue;
                    }

                    var key = $"{section.Trim().ToLowerInvariant()}|{grade.Trim().ToLowerInvariant()}";
                    if (existingKeys.Contains(key))
                    {
                        SkipRow(result, rowNum, identifier, "ClassRoom with same Section and Grade already exists.");
                        continue;
                    }

                    var teacher = ResolveTeacher(teachers, row);
                    if (teacher == null)
                    {
                        FailRow(result, rowNum, identifier, "Teacher not found. Provide valid TeacherId, EmployeeId, or TeacherEmail.");
                        continue;
                    }

                    int id = await _classRoomRepository.InsertUpdateClassRoomAsync(new ClassRoom
                    {
                        ClassRoomId = 0,
                        Section = section,
                        Grade = grade,
                        TeacherId = teacher.TeacherId,
                        CreatedBy = userId
                    });

                    if (id > 0)
                    {
                        existingKeys.Add(key);
                        result.InsertedCount++;
                    }
                    else
                    {
                        FailRow(result, rowNum, identifier, "Failed to insert classroom.");
                    }
                }
                catch (Exception ex)
                {
                    FailRow(result, rowNum, identifier, ex.Message);
                }
            }
        }

        private async Task ImportClassRoomStudentsAsync(List<Dictionary<string, string>> rows, int userId, BulkImportResult result)
        {
            var classRooms = await _classRoomRepository.GetClassRoomNameAsync() ?? new List<ClassRoom>();
            var students = await _studentRepository.GetStudentNameAsync() ?? new List<Student>();

            for (int i = 0; i < rows.Count; i++)
            {
                int rowNum = i + 2;
                var row = rows[i];
                var admNo = GetVal(row, "AdmissionNumber", "AdmissionNo");
                var email = GetVal(row, "StudentEmail", "Email");
                var identifier = !string.IsNullOrWhiteSpace(admNo) ? admNo : (!string.IsNullOrWhiteSpace(email) ? email : GetVal(row, "StudentId"));

                try
                {
                    var classRoom = ResolveClassRoom(classRooms, row);
                    if (classRoom == null)
                    {
                        FailRow(result, rowNum, identifier, "ClassRoom not found. Provide valid ClassRoomId or Section + Grade.");
                        continue;
                    }

                    var student = ResolveStudent(students, row);
                    if (student == null)
                    {
                        FailRow(result, rowNum, identifier, "Student not found. Provide valid StudentId, AdmissionNumber, or StudentEmail.");
                        continue;
                    }

                    await _classRoomStudentRepository.InsertUpdateClassRoomStudentAsync(new ClassRoomStudent
                    {
                        ClassRoomStudentId = 0,
                        ClassRoomId = classRoom.ClassRoomId,
                        StudentIds = new List<string> { student.StudentId.ToString() },
                        CreatedBy = userId
                    });

                    result.InsertedCount++;
                }
                catch (Exception ex)
                {
                    FailRow(result, rowNum, identifier, ex.Message);
                }
            }
        }

        private async Task ImportTimeTablesAsync(List<Dictionary<string, string>> rows, int userId, BulkImportResult result)
        {
            var teachers = await _teacherRepository.GetTeachersAsync() ?? new List<Teacher>();
            var subjects = await _subjectRepository.GetSubjectByNameAsync() ?? new List<Subject>();

            for (int i = 0; i < rows.Count; i++)
            {
                int rowNum = i + 2;
                var row = rows[i];
                var day = GetVal(row, "Day");
                var time = GetVal(row, "Time", "TimeSlot");
                var identifier = $"{day} {time}".Trim();

                try
                {
                    if (string.IsNullOrWhiteSpace(day) || string.IsNullOrWhiteSpace(time))
                    {
                        FailRow(result, rowNum, identifier, "Day and Time are required.");
                        continue;
                    }

                    var teacher = ResolveTeacher(teachers, row);
                    if (teacher == null)
                    {
                        FailRow(result, rowNum, identifier, "Teacher not found. Provide valid TeacherId, EmployeeId, or TeacherEmail.");
                        continue;
                    }

                    var subject = ResolveSubject(subjects, row);
                    if (subject == null)
                    {
                        FailRow(result, rowNum, identifier, "Subject not found. Provide valid SubjectId, SubjectCode, or SubjectName.");
                        continue;
                    }

                    int id = await _timeTableRepository.InsertupdateTimeTableAsync(new TimeTable
                    {
                        TimeTableId = 0,
                        Day = day,
                        Time = time,
                        TeacherId = teacher.TeacherId,
                        SubjectId = subject.SubjectId,
                        CreatedBy = userId
                    });

                    if (id > 0)
                    {
                        result.InsertedCount++;
                    }
                    else
                    {
                        SkipRow(result, rowNum, identifier, $"Duplicate timetable slot for {teacher.Name} / {subject.Name} at {time}.");
                    }
                }
                catch (Exception ex)
                {
                    FailRow(result, rowNum, identifier, ex.Message);
                }
            }
        }

        private static Teacher? ResolveTeacher(List<Teacher> teachers, Dictionary<string, string> row)
        {
            var idRaw = GetVal(row, "TeacherId");
            if (int.TryParse(idRaw, out int teacherId) && teacherId > 0)
                return teachers.FirstOrDefault(t => t.TeacherId == teacherId);

            var empId = GetVal(row, "EmployeeId", "EmpId");
            if (!string.IsNullOrWhiteSpace(empId))
                return teachers.FirstOrDefault(t => string.Equals(t.EmployeeId?.Trim(), empId, StringComparison.OrdinalIgnoreCase));

            var email = GetVal(row, "TeacherEmail", "Email");
            if (!string.IsNullOrWhiteSpace(email))
                return teachers.FirstOrDefault(t => string.Equals(t.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase));

            return null;
        }

        private static Student? ResolveStudent(List<Student> students, Dictionary<string, string> row)
        {
            var idRaw = GetVal(row, "StudentId");
            if (int.TryParse(idRaw, out int studentId) && studentId > 0)
                return students.FirstOrDefault(s => s.StudentId == studentId);

            var admNo = GetVal(row, "AdmissionNumber", "AdmissionNo");
            if (!string.IsNullOrWhiteSpace(admNo))
                return students.FirstOrDefault(s => string.Equals(s.AdmissionNumber?.Trim(), admNo, StringComparison.OrdinalIgnoreCase));

            var email = GetVal(row, "StudentEmail", "Email");
            if (!string.IsNullOrWhiteSpace(email))
                return students.FirstOrDefault(s => string.Equals(s.Email?.Trim(), email, StringComparison.OrdinalIgnoreCase));

            return null;
        }

        private static ClassRoom? ResolveClassRoom(List<ClassRoom> classRooms, Dictionary<string, string> row)
        {
            var idRaw = GetVal(row, "ClassRoomId");
            if (int.TryParse(idRaw, out int classRoomId) && classRoomId > 0)
                return classRooms.FirstOrDefault(c => c.ClassRoomId == classRoomId);

            var section = GetVal(row, "Section", "ClassName");
            var grade = GetVal(row, "Grade", "SectionLetter");
            if (!string.IsNullOrWhiteSpace(section) && !string.IsNullOrWhiteSpace(grade))
            {
                return classRooms.FirstOrDefault(c =>
                    string.Equals(c.Section?.Trim(), section, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(c.Grade?.Trim(), grade, StringComparison.OrdinalIgnoreCase));
            }

            return null;
        }

        private static Subject? ResolveSubject(List<Subject> subjects, Dictionary<string, string> row)
        {
            var idRaw = GetVal(row, "SubjectId");
            if (int.TryParse(idRaw, out int subjectId) && subjectId > 0)
                return subjects.FirstOrDefault(s => s.SubjectId == subjectId);

            var code = GetVal(row, "SubjectCode", "Code");
            if (!string.IsNullOrWhiteSpace(code))
                return subjects.FirstOrDefault(s => string.Equals(s.SubjectCode?.Trim(), code, StringComparison.OrdinalIgnoreCase));

            var name = GetVal(row, "SubjectName", "Name");
            if (!string.IsNullOrWhiteSpace(name))
                return subjects.FirstOrDefault(s => string.Equals(s.Name?.Trim(), name, StringComparison.OrdinalIgnoreCase));

            return null;
        }

        private static List<Dictionary<string, string>> ReadExcelRows(Stream stream)
        {
            using var workbook = new XLWorkbook(stream);
            var ws = workbook.Worksheets.FirstOrDefault()
                ?? throw new InvalidOperationException("Excel workbook contains no worksheets.");

            var firstRow = ws.FirstRowUsed();
            var lastRow = ws.LastRowUsed();
            if (firstRow == null || lastRow == null || lastRow.RowNumber() <= firstRow.RowNumber())
                return new List<Dictionary<string, string>>();

            int headerRowNum = firstRow.RowNumber();
            int lastCol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;

            var headers = new List<string>();
            for (int c = 1; c <= lastCol; c++)
            {
                headers.Add(NormalizeHeader(ws.Cell(headerRowNum, c).GetFormattedString()));
            }

            var result = new List<Dictionary<string, string>>();
            for (int r = headerRowNum + 1; r <= lastRow.RowNumber(); r++)
            {
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                bool hasAnyValue = false;

                for (int c = 1; c <= lastCol; c++)
                {
                    var key = headers[c - 1];
                    if (string.IsNullOrEmpty(key)) continue;

                    var cell = ws.Cell(r, c);
                    string val;
                    if (cell.DataType == XLDataType.DateTime)
                    {
                        val = cell.GetDateTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        val = cell.GetFormattedString().Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(val)) hasAnyValue = true;
                    dict[key] = val;
                }

                if (hasAnyValue) result.Add(dict);
            }

            return result;
        }

        internal static List<Dictionary<string, string>> ReadCsvRows(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
            var content = reader.ReadToEnd();
            var parsedLines = ParseCsvRecords(content);
            if (parsedLines.Count <= 1) return new List<Dictionary<string, string>>();

            var headers = parsedLines[0].Select(NormalizeHeader).ToList();
            var result = new List<Dictionary<string, string>>();

            for (int r = 1; r < parsedLines.Count; r++)
            {
                var fields = parsedLines[r];
                if (fields.All(string.IsNullOrWhiteSpace)) continue;

                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int c = 0; c < headers.Count; c++)
                {
                    var key = headers[c];
                    if (string.IsNullOrEmpty(key)) continue;
                    dict[key] = c < fields.Count ? fields[c].Trim() : string.Empty;
                }
                result.Add(dict);
            }

            return result;
        }

        private static List<List<string>> ParseCsvRecords(string content)
        {
            var records = new List<List<string>>();
            var currentRecord = new List<string>();
            var currentField = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < content.Length; i++)
            {
                char ch = content[i];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '"')
                        {
                            currentField.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        currentField.Append(ch);
                    }
                }
                else
                {
                    if (ch == '"')
                    {
                        inQuotes = true;
                    }
                    else if (ch == ',')
                    {
                        currentRecord.Add(currentField.ToString());
                        currentField.Clear();
                    }
                    else if (ch == '\r')
                    {
                        if (i + 1 < content.Length && content[i + 1] == '\n') i++;
                        currentRecord.Add(currentField.ToString());
                        currentField.Clear();
                        records.Add(currentRecord);
                        currentRecord = new List<string>();
                    }
                    else if (ch == '\n')
                    {
                        currentRecord.Add(currentField.ToString());
                        currentField.Clear();
                        records.Add(currentRecord);
                        currentRecord = new List<string>();
                    }
                    else
                    {
                        currentField.Append(ch);
                    }
                }
            }

            if (currentField.Length > 0 || currentRecord.Count > 0)
            {
                currentRecord.Add(currentField.ToString());
                records.Add(currentRecord);
            }

            return records;
        }

        private static string NormalizeHeader(string header)
            => Regex.Replace(header ?? string.Empty, @"[\s_\-\.]+", string.Empty).ToLowerInvariant();

        private static string GetVal(Dictionary<string, string> row, params string[] keys)
        {
            foreach (var key in keys)
            {
                var norm = NormalizeHeader(key);
                if (row.TryGetValue(norm, out var val) && !string.IsNullOrWhiteSpace(val))
                    return val.Trim();
            }
            return string.Empty;
        }

        private static string NormalizeGender(string raw)
        {
            var trimmed = raw.Trim();
            if (trimmed.Equals("M", StringComparison.OrdinalIgnoreCase)) return "Male";
            if (trimmed.Equals("F", StringComparison.OrdinalIgnoreCase)) return "Female";
            return trimmed;
        }

        private static bool TryParseFlexibleDate(string raw, out DateTime date)
        {
            string[] formats =
            {
                "yyyy-MM-dd", "dd-MM-yyyy", "dd/MM/yyyy", "MM/dd/yyyy",
                "d-M-yyyy", "d/M/yyyy", "yyyy/MM/dd", "dd-MMM-yyyy"
            };
            return DateTime.TryParseExact(raw.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                || DateTime.TryParse(raw.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }

        private static void FailRow(BulkImportResult result, int rowNumber, string identifier, string message)
        {
            result.FailedCount++;
            result.Errors.Add(new BulkImportRowError
            {
                RowNumber = rowNumber,
                Identifier = identifier ?? string.Empty,
                Message = message
            });
        }

        private static void SkipRow(BulkImportResult result, int rowNumber, string identifier, string message)
        {
            result.SkippedCount++;
            result.Errors.Add(new BulkImportRowError
            {
                RowNumber = rowNumber,
                Identifier = identifier ?? string.Empty,
                Message = $"Skipped: {message}"
            });
        }
    }
}

using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Result
    {
        public int ResultId { get; set; }
        public List<Student>? Students { get; set; }  
        public List<Subject>? Subjects { get; set; }

        public List<Exam>? Exams { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public List<Exam>? exams
        {
            get => Exams;
            set => Exams = value;
        }

        public double Percentage { get; set; }
        public int TotalMarks { get; set; }
        public int Year { get; set; }
        public int Position { get; set; }

        public string PositionLabel => FormatOrdinal(Position);

        public string StandardLabel
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Section))
                    return Grade ?? string.Empty;
                if (string.IsNullOrWhiteSpace(Grade))
                    return Section;
                return $"{Section} ({Grade})";
            }
        }

        private static string FormatOrdinal(int number)
        {
            if (number <= 0) return "-";
            int lastTwoDigits = number % 100;
            if (lastTwoDigits >= 11 && lastTwoDigits <= 13)
                return $"{number}th";

            return (number % 10) switch
            {
                1 => $"{number}st",
                2 => $"{number}nd",
                3 => $"{number}rd",
                _ => $"{number}th"
            };
        }

        [Display(Name = "Class")]
        public List<ClassRoom>? ClassRooms { get; set; }
        public int ClassRoomId { get; set; }
        public string? Section { get; set; }
        public string? Grade { get; set; }
        public string? StudentName { get; set; }
        
        public string? SubjectName { get; set; }
        public string? SubjcetName
        {
            get => SubjectName;
            set => SubjectName = value;
        }

        public int Type { get; set; }
        public string? ExamName { get; set; }

        [Display(Name = "Exam")]
        public string ExamTypeDescription
        {
            get
            {
                return Enum.IsDefined(typeof(ExamTypeEnum), Type)
                    ? ((ExamTypeEnum)Type).ToString()
                    : Type.ToString();
            }
        }

        public int StudentId { get; set; }
        public int ExamId { get; set; }
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Required Field")]
        public int Marks { get; set; }
        public bool IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
}

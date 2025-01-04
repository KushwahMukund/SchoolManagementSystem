using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class Attendence
    {
        public int AttendenceId { get; set; }

        public DateTime Date { get; set; }=DateTime.Now;
        public bool Status { get; set; }

        public bool IsDelete { get; set; }
        public int CreatedBy{get;set;}
        public int ModifiedBy { get;set;}
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ClassRoomId { get; set; }
        [DisplayName("Class")]
        public List<ClassRoom> ClassRooms { get; set; }
        public int ClassRoomStudentId { get; set; }
        public List<ClassRoomStudent> ClassRoomStudents { get; set; }
        public int TeacherId { get; set; }
        public int StudentId { get; set; }
    }
}

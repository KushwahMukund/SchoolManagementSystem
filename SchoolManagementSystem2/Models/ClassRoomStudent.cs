using System.ComponentModel;

namespace SchoolManagementSystem2.Models
{
    public class ClassRoomStudent
    {
        public int ClassRoomStudentId { get; set; }
        public int ClassRoomId { get; set; }    

      
        public List<string> StudentIds { get; set; }


        [DisplayName("Student Name")]
        public string Name { get; set; }
        public string Section { get; set; }
        public string Grade { get; set; }

        public bool Status { get; set; }
        public  List<Student> Students { get; set; }
        public List<ClassRoom> ClassRooms { get; set; }
        public List<Attendence> attendences { get; set; }   
        
        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
}

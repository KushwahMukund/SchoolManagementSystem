using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class ClassRoom
    {
        public int ClassRoomId { get; set; }

        [Required(ErrorMessage = "Please enter Section")]
        public string Section { get; set; }

        [Required(ErrorMessage = "Please select Grade")]
        public string Grade { get; set; }
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select Teacher")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Teacher")]
        public int TeacherId { get; set; }
        public List<Teacher> Teachers { get; set; }
        public Boolean IsDelete { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        public int ModifiedBy { get; set; }
    }
    
}

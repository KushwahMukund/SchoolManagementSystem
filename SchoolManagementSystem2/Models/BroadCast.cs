using DocumentFormat.OpenXml.Drawing.Charts;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models
{
    public class BroadCast
    {
        public int BroadCastId { get; set; }

        [Required(ErrorMessage = "Please enter Message")]
        public string Message { get; set; }
        public bool IsStudent { get; set; }
        public bool IsTeacher { get; set; }

        [Required(ErrorMessage = "Please select Priority")]
        public int Priority { get; set; }

        [Required(ErrorMessage = "Please select Start Date")]
        public DateTime StartDate { get; set; } 

        [Required(ErrorMessage = "Please select End Date")]
        public DateTime EndDate { get; set; }

        public string CompleteTime { get; set; }
        public string MessageStartDate
        {
            get
            {
                return StartDate.ToString("dd/MM/yyyy");
            }
        }
        public string MessageEndDate
        {
            get
            {
                return EndDate.ToString("dd/MM/yyyy");
            }
        }
        public string MessagePriorityTypeDescription
        {
            get
            {
                return Convert.ToString(Enum.Parse(typeof(BroadCastPriorityTypeEnum), Convert.ToString(Priority)));
            }
        }
        public bool IsDelete { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }=DateTime.Now; 
        public int ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now; 
    }
}

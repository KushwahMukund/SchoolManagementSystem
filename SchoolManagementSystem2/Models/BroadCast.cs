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
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Please select End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; } = DateTime.Today;

        public string? CompleteTime { get; set; }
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
                return Enum.IsDefined(typeof(BroadCastPriorityTypeEnum), Priority)
                    ? ((BroadCastPriorityTypeEnum)Priority).ToString()
                    : Priority.ToString();
            }
        }
        public bool IsDelete { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }=DateTime.Now; 
        public int ModifiedBy { get; set; }
        public DateTime ModifiedDate { get; set; } = DateTime.Now; 
    }
}

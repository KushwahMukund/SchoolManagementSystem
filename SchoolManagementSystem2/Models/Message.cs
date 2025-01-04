using DocumentFormat.OpenXml.Drawing.Charts;

namespace SchoolManagementSystem2.Models
{
    public class Message
    {
        public int MessageId { set; get; }
        public string Messages { get; set; }
        public int SenderStudent { get; set; }
        public int SenderTeacher { get; set; }
        public int ReceiverStudent { get; set; }
        public int ReceiverTeacher { get; set; }

    }
}

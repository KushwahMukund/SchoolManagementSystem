//using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations;


namespace SchoolManagementSystem2.Models
{
    public class RoleManagement
    {

       
        public int RoleType { get; set; }
        public List<RoleDetail> RoleDetails { get; set; }

        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

    }


    public class RoleDetail
    {
        public int ScreenId { get; set; } 
        public Boolean IsEdit { get; set; }
        public Boolean IsDelete { get; set; }  
        public Boolean IsAdd { get; set; }
        public bool Hide
        {
            get
            {
                return IsAdd || IsEdit || IsDelete ? false : true;
            }
        }
    }
}

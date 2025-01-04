//using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem2.Models;
using System.ComponentModel.DataAnnotations;

public class Login
{

    [Required(ErrorMessage = "Please enter User Id")]
    [Display(Name ="User Id")]
    [RegularExpression(@"^[a-zA-Z0-9+_.-]+@[a-zA-Z0-9.-]+$")]
    [EmailAddress]
    public string Email { get; set; }
    public int TeacherId { get; set; }

    [Required(ErrorMessage = "Please enter Password")]
    [Display(Name ="Password")]
    public string Password { get; set; }
    public string Name { get; set; }

    [Required(ErrorMessage = "Please select Role")]
    [Display(Name="Role")]
    public int Role { get; set; }
    

   
}

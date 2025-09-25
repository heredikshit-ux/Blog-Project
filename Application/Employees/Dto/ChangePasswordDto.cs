

using System.ComponentModel.DataAnnotations;

namespace Application.Employees.Dto;

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Old Password is Requires")]
    public string OldPassword { get; set; }
    [Required(ErrorMessage = "New Password is Required")]
    public string NewPassword { get; set; }
    [Required(ErrorMessage = "Confirm Password is Required")]
    [Compare("New Password", ErrorMessage = "Password do Not Match")]
    public string ConfirmPassword { get; set; }
}

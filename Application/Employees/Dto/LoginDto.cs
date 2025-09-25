
using System.ComponentModel.DataAnnotations;

namespace Application.Employees.Dto;

public class LoginDto
{
    [Required(ErrorMessage = "UserName or Email is required")]

    public string UserNameorEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is Required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}


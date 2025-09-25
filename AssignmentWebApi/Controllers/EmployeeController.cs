using Application.Employees;
using Application.Employees.Dto;
using AssignmentWebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AssignmentWebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeApplication _employee;
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;


    public EmployeeController(IEmployeeApplication employee, IConfiguration configuration, IEmailService emailService)
    {
        _employee = employee;
        _configuration = configuration;
        _emailService = emailService;
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateEmployeeDto input)
    {
        try
        {
            var data = await _employee.CreateEmployee(input);
            return Ok(data.Id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost("Login")]
    public async Task<IActionResult> EmployeeLogin(LoginDto input)
    {
        try
        {
            var response = await _employee.LoginAsync(input);

            var jwtSetting = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
          {
                    new  Claim(JwtRegisteredClaimNames.Sub , response.Id.ToString() ),
                    new  Claim(ClaimTypes.Role, response.Role),
                   // new  Claim(JwtRegisteredClaimNames.Jti ,"2232323232"),
                    new Claim("other","other")
                 };

            var token = new JwtSecurityToken(
    issuer: jwtSetting["Issuer"],
    audience: jwtSetting["Audience"],
    claims: claims,
    expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSetting["ExpiryInMinutes"])),
    signingCredentials: creds
);

            response.Token = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { message = "Login successful", data = response });
        }
        catch (Exception ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
    }

    [HttpGet]

    public async Task<List<EmployeeDto>> GetAll()
    {
        return await _employee.GetAllEmployees();
    }

    [HttpGet("{id}")]
    public async Task<EmployeeDto> Get(int id)
    {
        return await _employee.GetById(id);
    }

    [HttpPut("{id}")]
    public async Task Put(int id, CreateEmployeeDto input)
    {
        await _employee.GetById(id);
    }
    [HttpDelete("{id}")]
    public async Task Delete(int id)
    {
        await _employee.DeleteEmployee(id);
    }


    [Authorize]
    [HttpPut("Change Password")]

    public async Task<IActionResult> ChangePassword(ChangePasswordDto input)
    {
        try
        {
            var user = HttpContext.User;

            var userid = user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user.FindFirstValue("Sub");

            await _employee.ChangePasswordAsync(Convert.ToInt32(userid), input);

            return Ok("Password is Changed");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("Forget-Password/{emailId}")]

    public async Task<IActionResult> ForgetPassword(string emailId)
    {
        try
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var code = await _employee.ForgetPasswordAsync(emailId, ipAddress);
            await SendResetPasswordEmail(emailId, code);
            return Ok("Reset Password link sended to Your EmailId");

        }

        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("Reset-Password/{code}")]

    public async Task<IActionResult> ResetPassword(string code)
    {
        try
        {
            return Ok("code is " + code);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private async Task SendResetPasswordEmail(string email, string code)
    {
        var subject = "Reset Your Password-Your Website";

        var resetUrl = $"https://localhost:7096/employee/reset-password/{code}";

        var body = $@"

 <html>
    <body style='font-family: Arial, sans-serif; font-size: 14px; color: #333;'>
        <p>Hi,</p>
        <p>We received a request to reset your password.</p>
        <p>
            Please click the link below to reset your password:
        </p>
        <p>
            <a href='{{resetUrl}}' style='background-color: #007bff; color: #fff; padding: 8px 12px; text-decoration: none; border-radius: 4px;'>Reset Password</a>
        </p>
        <p>If you did not request a password reset, you can safely ignore this email or consider changing your password for security purposes.</p>
        <p>Thank you,<br/>Your Website Team</p>
    </body>
    </html>";

        await _emailService.SendEmailAsync(email, subject, body);

    }

    [Authorize(Roles = "Admin,Employee")]
    [HttpPost("reset-by-employee")]
    public async Task<IActionResult> ResetPasswordById(int id)
    {
        var responseDto = await _employee.ResetPasswordById(id);
        await _emailService.SendEmailAsync(responseDto.Email, responseDto.Subject, responseDto.Body);

        return Ok("Password changed and sent to email successfully!");
    }

}



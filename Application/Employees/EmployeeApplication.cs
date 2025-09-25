

using Application.Employees.Dto;
using Data.Employees;
using Data.Roles;
using Domain;

namespace Application.Employees;

public class EmployeeApplication : IEmployeeApplication
{
    private readonly IEmployeeRepositary _employeeRepositary;
    private readonly IRoleRepositary _roleRepositary;

    public EmployeeApplication(IEmployeeRepositary employeeRepositary, IRoleRepositary roleRepositary)
    {
        _employeeRepositary = employeeRepositary;
        _roleRepositary = roleRepositary;
    }

    public async Task<EmployeeDto> CreateEmployee(CreateEmployeeDto input)
    {
        var checkEmployee = await _employeeRepositary.GetByEmail(input.Email);
        if (checkEmployee != null)
        {
            throw new Exception("Email id Is already Exists");
        }

        var employee = new Employee();
        employee.Name = input.Name;
        employee.Email = input.Email;
        employee.IsEnabled = true;
        employee.PasswordHash = input.Password;
        employee.CreatedDate = DateTime.Now;
        employee.RoleId = 1;

        var result = await _employeeRepositary.CreateEmployee(employee);
        var employeeDto = new EmployeeDto();
        employee.Id = result.Id;

        return employeeDto;
    }

    public async Task<String> DeleteEmployee(int id)
    {
        await _employeeRepositary.DeleteEmployee(id);
        return "Deleted";
    }

    public async Task<List<EmployeeDto>> GetAllEmployees()
    {
        var data = await _employeeRepositary.GetAllEmployee();
        var employees = data.Select(x => new EmployeeDto()
        {
            Id = x.Id,
            Name = x.Name,
            Email = x.Email,
            PasswordHash = x.PasswordHash,
            UpdatedDate = x.UpdateDate,
            CreatedDate = x.CreatedDate,

        }).ToList();

        return employees;
    }

    public async Task<EmployeeDto> GetById(int id)
    {
        var result = await _employeeRepositary.GetById(id);
        var data = new EmployeeDto()
        {
            Id = result.Id,
            Name = result.Name,
            Email = result.Email,
            IsEnabled = result.IsEnabled,
            PasswordHash = result.PasswordHash,
            UpdatedDate = result.UpdateDate,
            CreatedDate = result.CreatedDate,

        };

        return data;


    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _employeeRepositary.LoginAsync(dto.UserNameorEmail, dto.Password);

        if (user == null)
        {
            throw new Exception("Invalid Username or Email");

        }
        var role = await _roleRepositary.GetById(user.RoleId);

        return new LoginResponseDto
        {
            Id = user.Id,
            UserName = user.Name,
            Email = user.Email,
            Role = role.Name ?? "User"
        };
    }

    public async Task<bool> ChangePasswordAsync(int id, ChangePasswordDto dto)
    {
        var employee = await _employeeRepositary.GetByIdAndPassword(id, dto.OldPassword);

        if (employee == null)
        {
            throw new Exception("Employee Not Found !");

        }

        employee.PasswordHash = dto.NewPassword;

        await _employeeRepositary.UpdateEmployee(employee);
        return true;
    }

    public async Task<string> ForgetPasswordAsync(string emailId, string ipAddress)
    {
        var checkEmployee = await _employeeRepositary.GetByEmail(emailId);

        if (checkEmployee == null)
        {
            throw new Exception("Email Id not Exisits");
        }

        var code = await _employeeRepositary.ResetPasswordCode(emailId, checkEmployee.Id, ipAddress);
        return code;
    }

    public async Task<ResetPasswordResponseDto> ResetPasswordById(int id)
    {
        var user = await _employeeRepositary.GetById(id);

        if (user == null)
        {
            throw new Exception("User id doesn' exists");
        }

        if (user.RoleId != 3)// user role ki id 3 hai
        {
            throw new Exception("user role is admin or employee so cannot reset");
        }
        // 332485
        // 349348

        var random = new Random();

        string password = random.Next(100000, 999999).ToString();

        await _employeeRepositary.ChangeUserPasswordById(id, password);

        var result = new ResetPasswordResponseDto
        {
            Subject = "Password Changed!",
            Body = "Your new password is :" + password,
            Email = user.Email,
        };

        return result;
    }
}

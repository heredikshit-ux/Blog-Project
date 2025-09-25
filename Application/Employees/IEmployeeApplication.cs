
using Application.Employees.Dto;

namespace Application.Employees;

public interface IEmployeeApplication
{
    Task<EmployeeDto> CreateEmployee(CreateEmployeeDto emoloyee);
    Task<EmployeeDto> GetById(int id);
    Task<List<EmployeeDto>> GetAllEmployees();
    Task<String> DeleteEmployee(int id);
    Task<LoginResponseDto> LoginAsync(LoginDto dto);
    Task<bool> ChangePasswordAsync(int id, ChangePasswordDto dto);
    Task<string> ForgetPasswordAsync(string emailId, string ipAddress);
    Task<ResetPasswordResponseDto> ResetPasswordById(int id);
}

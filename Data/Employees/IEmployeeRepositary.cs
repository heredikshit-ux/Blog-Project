
using Domain;

namespace Data.Employees;

public interface IEmployeeRepositary
{
    Task<Employee> CreateEmployee(Employee employee);
    Task<Employee> GetById(int id);
    Task<Employee> GetByEmail(string email);
    Task<List<Employee>> GetAllEmployee();
    Task UpdateEmployee(Employee input);
    Task DeleteEmployee(int id);
    Task<Employee?> LoginAsync(string usernameorEmail, string password);
    Task<string> ResetPasswordCode(string emailId, int userId, string ipAddress);
    Task<Employee> GetByIdAndPassword(int id, string password);
    Task ChangeUserPasswordById(int id, string password);
}

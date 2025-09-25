using Domain;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;

namespace Data.Employees;

public class EmployeeRepositary:IEmployeeRepositary
{
    private readonly ProjectContext _context;

    public EmployeeRepositary(ProjectContext context)
    {
        _context = context;
    }

    public async Task<Employee> CreateEmployee(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task UpdateEmployee(Employee input)
    {
        _context.Employees.Update(input);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteEmployee(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        _context.Employees.Remove(employee);
    }

    public async Task<List<Employee>> GetAllEmployee()
    {
        return await _context.Employees.ToListAsync();

    }

    public async Task<Employee> GetById(int id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<Employee> GetByEmail(string email)
    {
        return await _context.Employees.FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<Employee?> LoginAsync(string usernameorEmail, string password)
    {
        return await _context.Employees.FirstOrDefaultAsync(x => (x.Email == usernameorEmail)
        && x.PasswordHash == password);
    }

    public async Task<Employee?> GetByIdAndPassword(int id, string password)
    {
        return await _context.Employees.FirstOrDefaultAsync(x => x.Id == id && x.PasswordHash == password);
            
    }

    public async Task<string> ResetPasswordCode(string emailId,int userId,string ipAddress)
    {
        var resetCode = new ResetPasswordCode(userId,emailId, ipAddress);

        _context.ResetPasswordCodes.Add(resetCode);
        await _context.SaveChangesAsync();
        return resetCode.Code;
    }

    public async Task ChangeUserPasswordById(int id, string password)
    {
        var user = await _context.Employees.FindAsync(id);
        user.PasswordHash = password;

        _context.Employees.Update(user);
        await _context.SaveChangesAsync();
    }
}

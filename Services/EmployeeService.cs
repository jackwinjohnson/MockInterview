using Microsoft.AspNetCore.Http.HttpResults;
using MockInterview1.Data;
using MockInterview1.Dtos;
using MockInterview1.Models;
using MockInterview1.Services.IServices;

namespace MockInterview1.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public EmployeeService(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }



        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var Id = await _applicationDbContext.Employees.FindAsync(id);
            if (Id != null)
                _applicationDbContext.Employees.Remove(Id);
            await _applicationDbContext.SaveChangesAsync();
            return (true);

        }

        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {

            var employees = _applicationDbContext.Employees.ToList();
            return employees.Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description
            }).ToList();

        }

        public Task<EmployeeDto> GetEmployeeByIdAsync(int id)
        {
            var employee = _applicationDbContext.Employees.Find(id);
            return Task.FromResult(new EmployeeDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Description = employee.Description
            });

        }




        public async Task<EmployeeUpdateDto> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeUpdateDto)
        {
            var employee = _applicationDbContext.Employees.Find(id);
            if (employee != null)
            {
                employee.Name = employeeUpdateDto.Name;
                employee.Description = employeeUpdateDto.Description;
                _applicationDbContext.SaveChanges();

            }
            return await Task.FromResult(employeeUpdateDto);
        }

        public async Task<EmployeeCreateDto> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto)
        {
            await _applicationDbContext.Employees.AddAsync(new Employee
            {
                Name = employeeCreateDto.Name,
                Description = employeeCreateDto.Description
            });
            await _applicationDbContext.SaveChangesAsync();
            return employeeCreateDto;
        }
    }
}

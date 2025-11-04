using MockInterview1.Dtos;

namespace MockInterview1.Services.IServices
{
    public interface IEmployeeService
    {

        Task<List<EmployeeDto>> GetAllEmployeesAsync();

        Task<EmployeeDto> GetEmployeeByIdAsync(int id);

        Task<EmployeeCreateDto> CreateEmployeeAsync(EmployeeCreateDto employeeCreateDto);

        Task<EmployeeUpdateDto> UpdateEmployeeAsync(int id, EmployeeUpdateDto employeeUpdateDto);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}

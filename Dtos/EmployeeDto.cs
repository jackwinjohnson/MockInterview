namespace MockInterview1.Dtos
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
//             var employee = await _applicationDbContext.Employees.FindAsync(id);
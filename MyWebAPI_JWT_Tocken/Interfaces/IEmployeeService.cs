using MyWebAPI_JWT_Tocken.Models;

namespace MyWebAPI_JWT_Tocken.Interfaces
{
    public interface IEmployeeService
    {
        List<Employee> GetEmployees();

        Employee? GetEmployeeById(int id);

        Employee AddEmployee(Employee employee);
    }
}

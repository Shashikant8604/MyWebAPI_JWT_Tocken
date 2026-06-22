using Microsoft.EntityFrameworkCore;
using MyWebAPI_JWT_Tocken.Data;
using MyWebAPI_JWT_Tocken.Interfaces;
using MyWebAPI_JWT_Tocken.Models;

namespace MyWebAPI_JWT_Tocken.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }


        public List<Employee> GetEmployees()
        {
            return _context.Employees.ToList();
        }

        public Employee? GetEmployeeById(int id)
        {
            return _context.Employees.FirstOrDefault(x => x.Id == id);
        }

        public Employee AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return employee;
        }
    }
}

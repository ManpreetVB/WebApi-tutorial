using System;
using System.ComponentModel.DataAnnotations;
using WebApi_Tutorial.Models;

namespace WebApi_Tutorial.DAL
{


    public class EmployeeDAL
    {

       // private readonly string connection;

        //public EmployeeDAL(IConfiguration configuration)
        //{
        //    connection = configuration.GetConnectionString("Connection");
        //}

        private static List<EmployeeDetails> employees = new List<EmployeeDetails>
        {
            new EmployeeDetails {EmployeeId=1,EmployeeName="Arsh",Email="arsh@gmail.com"},
            new EmployeeDetails {EmployeeId=2,EmployeeName="Harsh",Email="harsh@gmail.com"},

        };
        public string AddEmployee(EmployeeDetails employeeDetails)
        {
            employees.Add(employeeDetails);
            return "Employee Added";
        }
        public List<EmployeeDetails> GetAllEmployees()
        {
            return employees;
        }
        public string UpdateEmployee(EmployeeDetails employeeDetails)
        {
            var employee = employees.Find(e => e.EmployeeId == employeeDetails.EmployeeId);

            if (employee == null)
            {
                return "employee not found";
            }

            employee.EmployeeName = employeeDetails.EmployeeName;
            employee.Email = employeeDetails.Email;

            return "employee updated";
        }
        public EmployeeDetails GetEmployeeById(int id)
        {
            return employees.Find(e => e.EmployeeId == id);
        }


        public string DeleteEmployee(int id)
        {
            var employee = employees.Find(e => e.EmployeeId == id);

            if (employee == null)
                return "Employee Not Found";

            employees.Remove(employee);
            return "Employee Deleted";
        }


    }
}

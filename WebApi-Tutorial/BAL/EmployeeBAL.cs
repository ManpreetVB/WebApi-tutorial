using WebApi_Tutorial.DAL;
using WebApi_Tutorial.Models;

namespace WebApi_Tutorial.BAL
{
    public class EmployeeBAL
    {
        private readonly EmployeeDAL employeeDAL;
        public EmployeeBAL()
        {
            employeeDAL = new EmployeeDAL();
        }

        public List<EmployeeDetails> GetAllEmployees()
        {
            return employeeDAL.GetAllEmployees();
        }
        public string AddEmployee(EmployeeDetails employeeDetails)
        {
            if (string.IsNullOrEmpty(employeeDetails.EmployeeName))
            {
                return "EmployeeName is required";
            }
            if (string.IsNullOrEmpty(employeeDetails.Email))
            {
                return "Email is required";
            }
            return employeeDAL.AddEmployee(employeeDetails);
        }

        public string UpdateEmployee(EmployeeDetails employeeDetails)
        {
            if (string.IsNullOrEmpty(employeeDetails.EmployeeName))
                return "EmployeeName is required";

            if (string.IsNullOrEmpty(employeeDetails.Email))
                return "Email is required";

            return employeeDAL.UpdateEmployee(employeeDetails);
        }


        public EmployeeDetails GetEmployeeById(int id)
        {
            return employeeDAL.GetEmployeeById(id);
        }

        public string DeleteEmployee(int id)
        {
            return employeeDAL.DeleteEmployee(id);
        }
    }
}

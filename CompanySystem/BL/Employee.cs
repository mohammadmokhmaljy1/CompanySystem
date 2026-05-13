using CompanySystem.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanySystem.BL
{
    internal class Employee
    {
        public int EmployeeID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public DateTime HireDate { get; set; }

        public int DepartmentID { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        DataAccessLayer dal;

        public Employee() 
        {
            dal = new DataAccessLayer();
        }
        public DataTable GetAllEmployees()
        {
            return dal.GetData("sp_GetAllEmployees", null);
        }

        public DataTable InsertEmployee(string firstName, string lastName, string email, decimal salary, DateTime hireDate, int departmentID)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@FName", firstName),
                new SqlParameter("@LName", lastName),
                new SqlParameter("@Email", email),
                new SqlParameter("@Salary", salary),
                new SqlParameter("@HDate", hireDate),
                new SqlParameter("@DeptID", departmentID)
            };
            return dal.GetData("sp_InsertEmployee", parameters);
        }
    }
}

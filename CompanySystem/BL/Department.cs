using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CompanySystem.DAL;

namespace CompanySystem.BL
{
    internal class Department
    {
        DataAccessLayer dal;

        public Department()
        {
            dal = new DataAccessLayer();
        }

        public DataTable GetAllDepartments()
        {
            return dal.GetData("GetAllDepartments", null);
        }

        public void AddDepartment(string name, string location)
        {
            SqlParameter[] parameters = new SqlParameter[2];
            parameters[0] = new SqlParameter("@DeptName", name);
            parameters[1] = new SqlParameter("@Location", location);
            dal.ExecuteCommand("InsertDepartment", parameters);
        }

        public void DeleteDepartment(int id)
        {
            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@DeptID", id);
            dal.ExecuteCommand("DeleteDepartment", parameters);
        }

        public DataTable SearchDepartment(string SearchTerm)
        {
            SqlParameter[] parameters = new SqlParameter[1];
            parameters[0] = new SqlParameter("@SearchTerm", SearchTerm);
            return dal.GetData("SearchDepartment", parameters);
        }

        public void UpdateDepartment(int id, string name, string location)
        {
            SqlParameter[] parameters = new SqlParameter[3];
            parameters[0] = new SqlParameter("@DeptID", id);
            parameters[1] = new SqlParameter("@DeptName", name);
            parameters[2] = new SqlParameter("@Location", location);
            dal.ExecuteCommand("UpdateDepartment", parameters);
        }
    }
}

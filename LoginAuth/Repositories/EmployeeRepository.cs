using LoginAuth.Data;
using LoginAuth.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using LoginAuth.Repositories;

namespace LoginAuth.Repositories
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly DbHelper _db;

        public EmployeeRepository(DbHelper db)
        {
            _db = db;
        }

        public List<Employee> GetAll()
        {
            var list=new List<Employee>();
            using (SqlConnection con = _db.GetDbConnection())
            {
                SqlCommand cmd=new SqlCommand("sp_GetEmployees", con);
                cmd.CommandType=System.Data.CommandType.StoredProcedure;
                con.Open();
                SqlDataReader reader=cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Employee
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"])

                    });
                }


            }

            return list;
        }

        void Add(Employee emp)
        {
            using (SqlConnection con=_db.GetDbConnection())
            {
                SqlCommand cmd=new SqlCommand("sp_AddEmployee", con);
                cmd.CommandType =CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("Email",emp.Email);
                cmd.Parameters.AddWithValue("Salary",emp.Salary);

                con.Open();
                cmd.ExecuteNonQuery();
                             

            }
        }

    }
}
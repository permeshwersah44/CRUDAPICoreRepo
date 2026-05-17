
using Microsoft.Data.SqlClient;
using System.Data;
using System.Xml.Linq;
using WebAPIEmp.Models;



namespace WebAPIEmp.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public readonly string _connection;
        public EmployeeRepository(IConfiguration config)
        {
            _connection = config.GetConnectionString("DefaultConnection");
        }
        public List<Employee> GetAll()
        {
            List<Employee> list = new List<Employee>(); 
            using(SqlConnection con=new SqlConnection(_connection))
            {
                SqlCommand cmd = new SqlCommand("sp_GetEmployees", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Employee
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Name = dr["Name"].ToString(),
                        salary = Convert.ToDecimal(dr["Salary"])
                    });
                    
                }


            }
            return list;
                
        }

        public void Add(Employee emp)
        {
            using(SqlConnection con=new SqlConnection(_connection))
            {
                SqlCommand cmd=new SqlCommand("sp_InsertEmployee", con);
                cmd.CommandType= CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", emp.Name);
                cmd.Parameters.AddWithValue("@Salary",emp.salary);

                con.Open();
                cmd.ExecuteNonQuery();


            }

        }

        public void Update(Employee emp)
        {
           using(SqlConnection con =new SqlConnection(_connection))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("Id", emp.Id);
                cmd.Parameters.AddWithValue("Name", emp.Name);
                cmd.Parameters.AddWithValue("Salary", emp.salary);

                con.Open();
                cmd.ExecuteNonQuery();


            }
        }

        public void Delete(int id) 
        { 
            using (SqlConnection con=new SqlConnection(_connection))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(@"Id", id);
                con.Open();
                cmd.ExecuteNonQuery();


            }
        }



    }
}

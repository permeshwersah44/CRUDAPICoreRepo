using System.Data.SqlTypes;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Data.SqlClient;
namespace LoginAuth.Data
{
    public class DbHelper
    {
        private readonly IConfiguration _config;
        private readonly string _connectionstring;

        public DbHelper(IConfiguration config)
        {
            _config = config;
            _connectionstring = _config.GetConnectionString("DefaultConnection");

           
        }

        public SqlConnection GetDbConnection()
        {
            return new SqlConnection(_connectionstring);
        }

    }
}

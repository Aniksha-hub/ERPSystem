using System.Data;
using Microsoft.Data.SqlClient;

namespace ERPSystem.DAL
{
    public class DbHelper
    {
        private readonly IConfiguration _config;
        private readonly string _connStr;

        public DbHelper(IConfiguration config)
        {
            _config = config;
            _connStr = _config.GetConnectionString("DefaultConnection");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connStr);
        }
    }
}

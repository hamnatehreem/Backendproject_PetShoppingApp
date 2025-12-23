using Microsoft.Data.SqlClient;
using System.Data;

namespace Pet_Shopping_App.Infrastructure.Repositories
{
    public class DBContext
    {
        private readonly IConfiguration _configuration;
        private readonly string connectionstring;
        public DBContext(IConfiguration configuration)
        {
            _configuration = configuration;
            connectionstring = _configuration.GetConnectionString("DefaultConnection");
        }
        public IDbConnection CreateConnection() => new SqlConnection(connectionstring);

    }
}

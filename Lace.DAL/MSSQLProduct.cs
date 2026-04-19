using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Lace.DAL;

public class MSSQLProduct : IDatabaseFactory
{
    public readonly string _connectionString;
    public MSSQLProduct(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }
    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
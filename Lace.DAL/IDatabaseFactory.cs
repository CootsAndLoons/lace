using System;
using Microsoft.Data.SqlClient;

namespace Lace.DAL;

public interface IDatabaseFactory
{
    SqlConnection GetConnection();
}

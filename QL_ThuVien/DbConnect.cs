using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_ThuVien
{
    internal class DbConnect
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = @"Data Source = .; Initial Catalog = QL_ThuVien; Integrated Security = True";
            return new SqlConnection(connectionString);
        }
    }
}

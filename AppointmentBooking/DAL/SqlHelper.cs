using System.Configuration;
using System.Data.SqlClient;

namespace AppointmentBooking.DAL
{
    public static class SqlHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString
            );
        }
    }

}

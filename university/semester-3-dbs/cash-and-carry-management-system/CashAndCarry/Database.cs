
using Oracle.ManagedDataAccess.Client;
using System;

namespace CashAndCarry
{
    public class Database
    {
        private static readonly string connectionString =
            "User Id=CASHCARRY;" +
            "Password=YOUR_PASSWORD;" + // put the password you gave the CASHCARRY user
            "Data Source=127.0.0.1:1521/XE;" +
            "Pooling=false;" +
            "Connection Timeout=15;";

        public static OracleConnection GetConnection()
        {
            return new OracleConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (OracleConnection con = GetConnection())
                {
                    con.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

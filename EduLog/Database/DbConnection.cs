using MySql.Data.MySqlClient;
using System;

namespace EduLog.Database
{
    public static class DbConnection
    {
        private static readonly string connectionString = 
            "Server=localhost;Database=edulog_db;Uid=root;Pwd=;";

    public static MySqlConnection GetConnection()
     {
     try
   {
         var connection = new MySqlConnection(connectionString);
           return connection;
            }
        catch (Exception ex)
      {
    throw new Exception($"Database connection error: {ex.Message}");
            }
        }

        public static bool TestConnection()
   {
try
       {
                using (var connection = GetConnection())
                {
        connection.Open();
          return connection.State == System.Data.ConnectionState.Open;
         }
            }
  catch
     {
        return false;
  }
        }
    }
}

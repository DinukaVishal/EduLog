using MySql.Data.MySqlClient;
using System;
using EduLog.Configuration;

namespace EduLog.Database
{
    public static class DbConnection
    {
        // Get connection string from ConfigurationManager
        private static string GetConnectionString()
        {
   return ConfigurationManager.Instance.GetConnectionString();
    }

        public static MySqlConnection GetConnection()
 {
            try
  {
           var connection = new MySqlConnection(GetConnectionString());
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
    
        /// <summary>
    /// Tests connection with detailed error message
      /// </summary>
        public static (bool success, string message) TestConnectionWithMessage()
        {
   try
   {
        using (var connection = GetConnection())
 {
       connection.Open();
            if (connection.State == System.Data.ConnectionState.Open)
   {
           return (true, "Connection successful!");
   }
      return (false, "Connection failed to open.");
       }
            }
catch (Exception ex)
         {
           return (false, ex.Message);
    }
   }
    }
}

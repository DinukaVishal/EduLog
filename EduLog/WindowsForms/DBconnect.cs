using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace EduLog.WindowsForms
{
    // Database connection class from Windows Forms project
    public class DBconnect
    {
        private MySqlConnection connection = new MySqlConnection("server=localhost;port=3306;username=root;password=;database=edulog_db");

        public MySqlConnection getconnection
        {
            get
            {
 return connection;
          }
  }

     public void openConnect()
        {
            if (connection.State == ConnectionState.Closed)
        connection.Open();
 }

        public void closeConnect()
        {
            if (connection.State == ConnectionState.Open)
    connection.Close();
        }
    }
}

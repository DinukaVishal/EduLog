using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.IO;

namespace EduLog.WindowsForms
{
    public class StudentClass
    {
        DBconnect connect = new DBconnect();

        // Get total student count
        public string totalStudent()
     {
  string query = "SELECT COUNT(*) FROM students";
   MySqlCommand command = new MySqlCommand(query, connect.getconnection);
       connect.openConnect();
 string count = command.ExecuteScalar().ToString();
 connect.closeConnect();
     return count;
 }

        // Get male student count
        public string maleStudent()
        {
   string query = "SELECT COUNT(*) FROM students WHERE gender='Male'";
            MySqlCommand command = new MySqlCommand(query, connect.getconnection);
    connect.openConnect();
            string count = command.ExecuteScalar().ToString();
 connect.closeConnect();
      return count;
        }

        // Get female student count
        public string femaleStudent()
   {
            string query = "SELECT COUNT(*) FROM students WHERE gender='Female'";
   MySqlCommand command = new MySqlCommand(query, connect.getconnection);
      connect.openConnect();
   string count = command.ExecuteScalar().ToString();
   connect.closeConnect();
            return count;
        }

        // Execute count query
        public string exeCount(string query)
        {
     MySqlCommand command = new MySqlCommand(query, connect.getconnection);
    connect.openConnect();
   string count = command.ExecuteScalar().ToString();
  connect.closeConnect();
      return count;
        }
  
  // Get student data
     public DataTable getList(MySqlCommand command)
        {
     command.Connection = connect.getconnection;
      MySqlDataAdapter adapter = new MySqlDataAdapter(command);
   DataTable table = new DataTable();
 adapter.Fill(table);
   return table;
        }
    }
}

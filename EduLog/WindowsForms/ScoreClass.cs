using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace EduLog.WindowsForms
{
    public class ScoreClass
{
        DBconnect connect = new DBconnect();

  // Get score/grades data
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

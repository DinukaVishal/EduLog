using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace EduLog.WindowsForms
{
    public class CourseClass
    {
    DBconnect connect = new DBconnect();

        // Get course data
        public DataTable getCourse(MySqlCommand command)
    {
     command.Connection = connect.getconnection;
   MySqlDataAdapter adapter = new MySqlDataAdapter(command);
   DataTable table = new DataTable();
  adapter.Fill(table);
  return table;
  }

        // Get courses from grades table as fallback
        public DataTable getCoursesFromGrades()
        {
MySqlCommand command = new MySqlCommand("SELECT DISTINCT subject as CourseName FROM grades", connect.getconnection);
        MySqlDataAdapter adapter = new MySqlDataAdapter(command);
        DataTable table = new DataTable();
      adapter.Fill(table);
          return table;
        }
    }
}

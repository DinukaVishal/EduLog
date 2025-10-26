using EduLog.Database;
using EduLog.Models;
using EduLog.Security;
using MySql.Data.MySqlClient;
using System;

namespace EduLog.Controllers
{
    public class AuthController
    {
     public static (bool success, User? user, string message) Login(string loginCode, string password, string role)
        {
    try
     {
         using (var connection = DbConnection.GetConnection())
      {
   connection.Open();
             string query = "";
   string tableName = "";

              // Determine which table to query based on role
  switch (role.ToLower())
     {
     case "admin":
        tableName = "admins";
query = "SELECT username as code, password FROM admins WHERE username = @code";
            break;
            case "teacher":
         tableName = "teachers";
     query = "SELECT teacher_code as code, password, first_name, last_name, email FROM teachers WHERE teacher_code = @code";
     break;
     case "student":
      tableName = "students";
     query = "SELECT student_code as code, password, first_name, last_name FROM students WHERE student_code = @code";
    break;
         default:
     return (false, null, "Invalid role!");
}

      using (var cmd = new MySqlCommand(query, connection))
  {
       cmd.Parameters.AddWithValue("@code", loginCode);

       using (var reader = cmd.ExecuteReader())
   {
if (reader.Read())
        {
string storedHash = reader.GetString("password");
      string inputHash = Hashing.HashPassword(password);

        if (storedHash.Equals(inputHash, StringComparison.OrdinalIgnoreCase))
         {
        var user = new User
      {
    Code = reader.GetString("code"),
  Password = storedHash,
    Role = role,
              FirstName = role != "Admin" ? reader.GetString("first_name") : null,
          LastName = role != "Admin" ? reader.GetString("last_name") : null,
      Email = role == "Teacher" && !reader.IsDBNull(reader.GetOrdinal("email")) 
        ? reader.GetString("email") : null
          };

    return (true, user, "Login successful!");
    }
    else
        {
      return (false, null, "Invalid password!");
     }
  }
    else
          {
   return (false, null, $"{role} not found!");
 }
      }
 }
      }
     }
      catch (Exception ex)
        {
  return (false, null, $"Error: {ex.Message}");
      }
      }
    }
}

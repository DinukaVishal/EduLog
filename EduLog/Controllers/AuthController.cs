using EduLog.Database;
using EduLog.Models;
using EduLog.Security;
using MySql.Data.MySqlClient;
using System;

namespace EduLog.Controllers
{
    public class AuthController
    {
        public static (bool success, User? user, string message) Login(string usernameOrEmail, string password, string role)
        {
    try
        {
         using (var connection = DbConnection.GetConnection())
      {
   connection.Open();
    string query = @"SELECT id, username, email, password, role, created_at 
   FROM users 
     WHERE (username = @identifier OR email = @identifier) 
       AND role = @role";

      using (var cmd = new MySqlCommand(query, connection))
  {
       cmd.Parameters.AddWithValue("@identifier", usernameOrEmail);
     cmd.Parameters.AddWithValue("@role", role);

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
    Id = reader.GetInt32("id"),
    Username = reader.GetString("username"),
               Email = reader.GetString("email"),
         Password = storedHash,
      Role = reader.GetString("role"),
             CreatedAt = reader.GetDateTime("created_at")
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
   return (false, null, "User not found!");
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

        public static int? GetStudentId(int userId)
 {
     try
       {
                using (var connection = DbConnection.GetConnection())
   {
   connection.Open();
     string query = "SELECT id FROM students WHERE user_id = @userId";

     using (var cmd = new MySqlCommand(query, connection))
      {
        cmd.Parameters.AddWithValue("@userId", userId);
      var result = cmd.ExecuteScalar();
   return result != null ? Convert.ToInt32(result) : null;
        }
       }
    }
            catch
 {
       return null;
        }
        }
    }
}

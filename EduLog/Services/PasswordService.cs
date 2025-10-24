using EduLog.Database;
using EduLog.Security;
using MySql.Data.MySqlClient;
using System;

namespace EduLog.Services
{
    /// <summary>
    /// Service for managing user passwords
    /// </summary>
    public static class PasswordService
    {
        /// <summary>
  /// Change user password
     /// </summary>
        /// <param name="userId">User ID</param>
     /// <param name="currentPassword">Current password (plain text)</param>
   /// <param name="newPassword">New password (plain text)</param>
      /// <returns>Success status and message</returns>
   public static (bool Success, string Message) ChangePassword(int userId, string currentPassword, string newPassword)
     {
            try
   {
      // Validate inputs
   if (string.IsNullOrWhiteSpace(currentPassword))
      return (false, "Current password cannot be empty");

        if (string.IsNullOrWhiteSpace(newPassword))
        return (false, "New password cannot be empty");

  if (newPassword.Length < 6)
   return (false, "New password must be at least 6 characters long");

   if (currentPassword == newPassword)
         return (false, "New password must be different from current password");

      // Hash passwords
    string currentPasswordHash = Hashing.HashPassword(currentPassword);
   string newPasswordHash = Hashing.HashPassword(newPassword);

    using (var connection = DbConnection.GetConnection())
          {
connection.Open();

     // Verify current password
          string verifyQuery = "SELECT password FROM users WHERE id = @id";
     using (var verifyCmd = new MySqlCommand(verifyQuery, connection))
    {
   verifyCmd.Parameters.AddWithValue("@id", userId);
  var storedHash = verifyCmd.ExecuteScalar()?.ToString();

    if (storedHash == null)
     return (false, "User not found");

    if (!storedHash.Equals(currentPasswordHash, StringComparison.OrdinalIgnoreCase))
   return (false, "Current password is incorrect");
        }

  // Update password - Try with updated_at first, fallback to simple update
                try
         {
      string updateQuery = "UPDATE users SET password = @password, updated_at = NOW() WHERE id = @id";
  using (var updateCmd = new MySqlCommand(updateQuery, connection))
      {
               updateCmd.Parameters.AddWithValue("@password", newPasswordHash);
       updateCmd.Parameters.AddWithValue("@id", userId);
    
         int rowsAffected = updateCmd.ExecuteNonQuery();
        
           if (rowsAffected > 0)
            return (true, "Password changed successfully");
      else
      return (false, "Failed to update password");
 }
       }
  catch (MySqlException ex) when (ex.Number == 1054) // Unknown column 'updated_at'
         {
           // Fallback: update without updated_at column
          string updateQuery = "UPDATE users SET password = @password WHERE id = @id";
 using (var updateCmd = new MySqlCommand(updateQuery, connection))
         {
           updateCmd.Parameters.AddWithValue("@password", newPasswordHash);
        updateCmd.Parameters.AddWithValue("@id", userId);
      
     int rowsAffected = updateCmd.ExecuteNonQuery();
           
  if (rowsAffected > 0)
         return (true, "Password changed successfully");
        else
      return (false, "Failed to update password");
  }
                }
       }
            }
     catch (Exception ex)
    {
    return (false, $"Error changing password: {ex.Message}");
    }
        }

        /// <summary>
 /// Validate password strength
      /// </summary>
  public static (bool IsValid, string Message) ValidatePasswordStrength(string password)
        {
   if (string.IsNullOrWhiteSpace(password))
        return (false, "Password cannot be empty");

     if (password.Length < 6)
  return (false, "Password must be at least 6 characters long");

            if (password.Length > 50)
  return (false, "Password must be less than 50 characters");

            // Check for at least one letter
            bool hasLetter = false;
      bool hasDigit = false;

       foreach (char c in password)
     {
     if (char.IsLetter(c)) hasLetter = true;
  if (char.IsDigit(c)) hasDigit = true;
         }

            if (!hasLetter)
         return (false, "Password must contain at least one letter");

 if (!hasDigit)
   return (false, "Password should contain at least one number (recommended)");
   return (true, "Password is strong");
        }

        /// <summary>
      /// Reset password (for admin use)
        /// </summary>
  public static (bool Success, string Message) ResetPassword(int userId, string newPassword)
     {
            try
          {
 if (string.IsNullOrWhiteSpace(newPassword))
          return (false, "New password cannot be empty");

 if (newPassword.Length < 6)
return (false, "New password must be at least 6 characters long");

       string newPasswordHash = Hashing.HashPassword(newPassword);

         using (var connection = DbConnection.GetConnection())
            {
    connection.Open();

      // Try with updated_at first, fallback to simple update
  try
                {
  string updateQuery = "UPDATE users SET password = @password, updated_at = NOW() WHERE id = @id";
 using (var cmd = new MySqlCommand(updateQuery, connection))
               {
             cmd.Parameters.AddWithValue("@password", newPasswordHash);
         cmd.Parameters.AddWithValue("@id", userId);
       
      int rowsAffected = cmd.ExecuteNonQuery();
  
         if (rowsAffected > 0)
      return (true, "Password reset successfully");
             else
    return (false, "User not found");
 }
          }
       catch (MySqlException ex) when (ex.Number == 1054) // Unknown column
     {
      string updateQuery = "UPDATE users SET password = @password WHERE id = @id";
       using (var cmd = new MySqlCommand(updateQuery, connection))
             {
  cmd.Parameters.AddWithValue("@password", newPasswordHash);
  cmd.Parameters.AddWithValue("@id", userId);
     
         int rowsAffected = cmd.ExecuteNonQuery();
           
   if (rowsAffected > 0)
          return (true, "Password reset successfully");
      else
 return (false, "User not found");
 }
   }
          }
  }
         catch (Exception ex)
  {
       return (false, $"Error resetting password: {ex.Message}");
      }
        }

        /// <summary>
    /// Create user account when adding a student
        /// </summary>
  public static (bool Success, string Message, int? UserId) CreateStudentAccount(string username, string email, string password)
        {
   try
    {
     // Validate inputs
        if (string.IsNullOrWhiteSpace(username))
   return (false, "Username cannot be empty", null);

       if (string.IsNullOrWhiteSpace(email))
          return (false, "Email cannot be empty", null);

       if (string.IsNullOrWhiteSpace(password))
   return (false, "Password cannot be empty", null);

  if (username.Length < 3)
          return (false, "Username must be at least 3 characters long", null);

     // Validate password
  var (isValid, validationMessage) = ValidatePasswordStrength(password);
 if (!isValid)
     return (false, validationMessage, null);

         // Hash password
      string passwordHash = Hashing.HashPassword(password);

       using (var connection = DbConnection.GetConnection())
    {
       connection.Open();

  // Check if username already exists
         string checkQuery = "SELECT COUNT(*) FROM users WHERE username = @username OR email = @email";
         using (var checkCmd = new MySqlCommand(checkQuery, connection))
           {
 checkCmd.Parameters.AddWithValue("@username", username);
         checkCmd.Parameters.AddWithValue("@email", email);
       
      long count = (long)checkCmd.ExecuteScalar();
       if (count > 0)
       return (false, "Username or email already exists", null);
       }

     // Create user account
      string insertQuery = "INSERT INTO users (username, email, password, role) VALUES (@username, @email, @password, 'Student'); SELECT LAST_INSERT_ID();";
   using (var insertCmd = new MySqlCommand(insertQuery, connection))
     {
     insertCmd.Parameters.AddWithValue("@username", username);
    insertCmd.Parameters.AddWithValue("@email", email);
  insertCmd.Parameters.AddWithValue("@password", passwordHash);
      
object result = insertCmd.ExecuteScalar();
      int userId = Convert.ToInt32(result);
     
     return (true, "Student account created successfully", userId);
    }
    }
            }
  catch (MySqlException ex) when (ex.Number == 1062) // Duplicate entry
       {
    return (false, "Username or email already exists", null);
 }
 catch (Exception ex)
            {
       return (false, $"Error creating account: {ex.Message}", null);
 }
 }
  }
}

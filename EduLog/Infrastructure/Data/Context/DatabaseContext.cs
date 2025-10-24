using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace EduLog.Infrastructure.Data.Context
{
    /// <summary>
    /// Database Connection Manager - Singleton Pattern
    /// Thread-safe singleton implementation for database connection management
    /// </summary>
    public sealed class DatabaseContext
  {
   private static readonly Lazy<DatabaseContext> _instance = 
      new Lazy<DatabaseContext>(() => new DatabaseContext());

        private readonly string _connectionString;
        private readonly object _lock = new object();

        // Private constructor ensures singleton
 private DatabaseContext()
     {
        _connectionString = "Server=localhost;Database=edulog_db;Uid=root;Pwd=;Charset=utf8;";
   }

        /// <summary>
        /// Gets the singleton instance of DatabaseContext
        /// </summary>
        public static DatabaseContext Instance => _instance.Value;

        /// <summary>
        /// Gets the connection string
 /// </summary>
        public string ConnectionString => _connectionString;

        /// <summary>
        /// Creates and returns a new database connection
        /// </summary>
  public MySqlConnection GetConnection()
 {
            try
   {
   return new MySqlConnection(_connectionString);
            }
   catch (Exception ex)
   {
   throw new InvalidOperationException(
 $"Failed to create database connection: {ex.Message}", ex);
       }
        }

   /// <summary>
    /// Creates and opens a new database connection
        /// </summary>
 public MySqlConnection GetOpenConnection()
        {
   var connection = GetConnection();
            try
            {
    connection.Open();
         return connection;
   }
         catch
            {
         connection?.Dispose();
        throw;
          }
  }

      /// <summary>
        /// Tests if database connection is valid
        /// </summary>
   public bool TestConnection()
 {
 try
        {
  using (var connection = GetConnection())
   {
 connection.Open();
      return connection.State == ConnectionState.Open;
     }
            }
    catch
    {
  return false;
        }
        }

    /// <summary>
        /// Executes a query and returns the number of affected rows
  /// </summary>
public int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
  {
   lock (_lock)
   {
         using (var connection = GetOpenConnection())
       using (var command = new MySqlCommand(query, connection))
       {
   if (parameters != null)
       {
       command.Parameters.AddRange(parameters);
        }
       return command.ExecuteNonQuery();
   }
 }
    }

        /// <summary>
        /// Executes a query and returns a single value
  /// </summary>
        public object? ExecuteScalar(string query, params MySqlParameter[] parameters)
 {
    lock (_lock)
        {
  using (var connection = GetOpenConnection())
      using (var command = new MySqlCommand(query, connection))
           {
           if (parameters != null)
          {
       command.Parameters.AddRange(parameters);
          }
 return command.ExecuteScalar();
   }
 }
        }

        /// <summary>
   /// Executes a query and returns a data reader
     /// Note: Connection must be managed by caller
        /// </summary>
   public MySqlDataReader ExecuteReader(string query, MySqlConnection connection, params MySqlParameter[] parameters)
    {
  using (var command = new MySqlCommand(query, connection))
    {
if (parameters != null)
    {
        command.Parameters.AddRange(parameters);
    }
   return command.ExecuteReader();
 }
        }
    }
}

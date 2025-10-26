using System;
using System.IO;
using System.Text.Json;

namespace EduLog.Configuration
{
    /// <summary>
    /// Manages application configuration settings
    /// </summary>
    public class ConfigurationManager
    {
    private static ConfigurationManager? _instance;
  private static readonly object _lock = new object();
        
        public DatabaseConfig DatabaseConnection { get; set; } = new();
    public AppConfig AppSettings { get; set; } = new();

        private ConfigurationManager()
   {
       LoadConfiguration();
        }

  /// <summary>
        /// Gets the singleton instance of ConfigurationManager
        /// </summary>
        public static ConfigurationManager Instance
        {
     get
       {
           if (_instance == null)
       {
        lock (_lock)
        {
 if (_instance == null)
   {
    _instance = new ConfigurationManager();
     }
        }
          }
   return _instance;
      }
      }

      /// <summary>
        /// Loads configuration from appsettings.json
        /// </summary>
        private void LoadConfiguration()
        {
   try
            {
 string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
         
  if (File.Exists(configPath))
           {
  string jsonString = File.ReadAllText(configPath);
         var config = JsonSerializer.Deserialize<Configuration>(jsonString, new JsonSerializerOptions
       {
       PropertyNameCaseInsensitive = true
  });

      if (config != null)
         {
             DatabaseConnection = config.DatabaseConnection ?? new DatabaseConfig();
    AppSettings = config.AppSettings ?? new AppConfig();
     }
     }
   else
   {
          // Use default configuration
          SetDefaultConfiguration();
           SaveConfiguration();
       }
    }
        catch (Exception ex)
            {
                Console.WriteLine($"Error loading configuration: {ex.Message}");
    SetDefaultConfiguration();
       }
        }

        /// <summary>
  /// Sets default configuration values
  /// </summary>
        private void SetDefaultConfiguration()
        {
   DatabaseConnection = new DatabaseConfig
            {
  Server = "localhost",
            Port = "3306",
    Database = "edulog_db",
         UserId = "root",
                Password = "",
          ConnectionTimeout = "30"
            };

   AppSettings = new AppConfig
            {
    ApplicationName = "EduLog - Student Attendance System",
   Version = "1.0.0"
            };
   }

  /// <summary>
        /// Saves current configuration to appsettings.json
        /// </summary>
        public void SaveConfiguration()
        {
            try
            {
    string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
       
           var config = new Configuration
            {
 DatabaseConnection = DatabaseConnection,
        AppSettings = AppSettings
   };

        string jsonString = JsonSerializer.Serialize(config, new JsonSerializerOptions
  {
    WriteIndented = true
           });

           File.WriteAllText(configPath, jsonString);
            }
catch (Exception ex)
            {
      Console.WriteLine($"Error saving configuration: {ex.Message}");
            }
 }

        /// <summary>
        /// Gets the MySQL connection string
        /// </summary>
   public string GetConnectionString()
    {
       return $"Server={DatabaseConnection.Server};" +
 $"Port={DatabaseConnection.Port};" +
       $"Database={DatabaseConnection.Database};" +
            $"Uid={DatabaseConnection.UserId};" +
    $"Pwd={DatabaseConnection.Password};" +
                   $"Connection Timeout={DatabaseConnection.ConnectionTimeout}";
      }

        /// <summary>
  /// Tests the database connection
     /// </summary>
        public bool TestConnection(out string errorMessage)
     {
            errorMessage = string.Empty;
     
       try
            {
      using (var connection = new MySql.Data.MySqlClient.MySqlConnection(GetConnectionString()))
         {
  connection.Open();
     return true;
       }
            }
      catch (Exception ex)
            {
   errorMessage = ex.Message;
     return false;
            }
        }
    }

    /// <summary>
    /// Root configuration class
    /// </summary>
    public class Configuration
    {
  public DatabaseConfig DatabaseConnection { get; set; } = new();
  public AppConfig AppSettings { get; set; } = new();
    }

    /// <summary>
    /// Database configuration
    /// </summary>
    public class DatabaseConfig
    {
  public string Server { get; set; } = "localhost";
        public string Port { get; set; } = "3306";
  public string Database { get; set; } = "edulog_db";
        public string UserId { get; set; } = "root";
        public string Password { get; set; } = "";
   public string ConnectionTimeout { get; set; } = "30";
    }

    /// <summary>
    /// Application settings
/// </summary>
    public class AppConfig
    {
        public string ApplicationName { get; set; } = "EduLog";
     public string Version { get; set; } = "1.0.0";
    }
}

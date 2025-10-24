using EduLog.Core.Entities;
using EduLog.Core.Interfaces;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EduLog.Infrastructure.Data.Repositories
{
    /// <summary>
    /// User Repository Implementation
    /// </summary>
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        protected override string GetTableName() => "users";
        protected override string GetSelectQuery() => 
    "SELECT id, username, email, password, role, created_at FROM users";

  protected override User MapFromReader(MySqlDataReader reader)
        {
 return new User
   {
   Id = reader.GetInt32("id"),
        Username = reader.GetString("username"),
       Email = reader.GetString("email"),
        PasswordHash = reader.GetString("password"),
      Role = Enum.Parse<UserRole>(reader.GetString("role")),
        CreatedAt = reader.GetDateTime("created_at")
   };
        }

        public override User? GetById(int id)
    {
    using (var connection = _context.GetOpenConnection())
            {
      var query = $"{GetSelectQuery()} WHERE id = @id";
       using (var command = new MySqlCommand(query, connection))
     {
   command.Parameters.AddWithValue("@id", id);
   using (var reader = command.ExecuteReader())
       {
   return reader.Read() ? MapFromReader(reader) : null;
       }
   }
   }
        }

      public override IEnumerable<User> GetAll()
{
    var users = new List<User>();
   using (var connection = _context.GetOpenConnection())
{
   using (var command = new MySqlCommand(GetSelectQuery(), connection))
   using (var reader = command.ExecuteReader())
       {
   while (reader.Read())
      {
   users.Add(MapFromReader(reader));
 }
       }
            }
  return users;
 }

  public override IEnumerable<User> Find(Expression<Func<User, bool>> predicate)
    {
 // For simplicity, get all and filter in memory
   // In production, convert expression to SQL WHERE clause
    return GetAll().Where(predicate.Compile());
        }

public override void Add(User entity)
    {
            var query = "INSERT INTO users (username, email, password, role) VALUES (@username, @email, @password, @role)";
            _context.ExecuteNonQuery(query,
 new MySqlParameter("@username", entity.Username),
       new MySqlParameter("@email", entity.Email),
  new MySqlParameter("@password", entity.PasswordHash),
     new MySqlParameter("@role", entity.Role.ToString()));
   }

  public override void Update(User entity)
        {
      var query = "UPDATE users SET username = @username, email = @email, password = @password, role = @role WHERE id = @id";
    _context.ExecuteNonQuery(query,
      new MySqlParameter("@username", entity.Username),
new MySqlParameter("@email", entity.Email),
            new MySqlParameter("@password", entity.PasswordHash),
      new MySqlParameter("@role", entity.Role.ToString()),
      new MySqlParameter("@id", entity.Id));
        }

   public override void Remove(User entity)
        {
   var query = "DELETE FROM users WHERE id = @id";
  _context.ExecuteNonQuery(query, new MySqlParameter("@id", entity.Id));
 }

   public User? GetByUsername(string username)
        {
   using (var connection = _context.GetOpenConnection())
          {
     var query = $"{GetSelectQuery()} WHERE username = @username";
 using (var command = new MySqlCommand(query, connection))
       {
       command.Parameters.AddWithValue("@username", username);
using (var reader = command.ExecuteReader())
        {
 return reader.Read() ? MapFromReader(reader) : null;
     }
   }
    }
        }

        public User? GetByEmail(string email)
{
       using (var connection = _context.GetOpenConnection())
            {
       var query = $"{GetSelectQuery()} WHERE email = @email";
     using (var command = new MySqlCommand(query, connection))
   {
     command.Parameters.AddWithValue("@email", email);
       using (var reader = command.ExecuteReader())
         {
      return reader.Read() ? MapFromReader(reader) : null;
       }
   }
  }
  }

        public User? GetByUsernameOrEmail(string identifier)
   {
       using (var connection = _context.GetOpenConnection())
            {
   var query = $"{GetSelectQuery()} WHERE username = @identifier OR email = @identifier";
     using (var command = new MySqlCommand(query, connection))
     {
      command.Parameters.AddWithValue("@identifier", identifier);
   using (var reader = command.ExecuteReader())
   {
     return reader.Read() ? MapFromReader(reader) : null;
}
   }
  }
        }

   public async Task<User?> GetByUsernameAsync(string username) => 
await Task.Run(() => GetByUsername(username));

        public async Task<User?> GetByEmailAsync(string email) => 
   await Task.Run(() => GetByEmail(email));

    public async Task<User?> GetByUsernameOrEmailAsync(string identifier) => 
  await Task.Run(() => GetByUsernameOrEmail(identifier));

  public bool ValidateCredentials(string usernameOrEmail, string passwordHash, UserRole role)
   {
     var user = GetByUsernameOrEmail(usernameOrEmail);
  return user != null && 
    user.PasswordHash.Equals(passwordHash, StringComparison.OrdinalIgnoreCase) &&
        user.Role == role;
        }
    }
}

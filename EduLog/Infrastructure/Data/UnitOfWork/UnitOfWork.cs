using EduLog.Core.Interfaces;
using EduLog.Infrastructure.Data.Context;
using EduLog.Infrastructure.Data.Repositories;
using MySql.Data.MySqlClient;
using System;
using System.Threading.Tasks;

namespace EduLog.Infrastructure.Data.UnitOfWork
{
 /// <summary>
    /// Unit of Work Implementation
    /// Coordinates the work of multiple repositories and maintains transactions
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
   private readonly DatabaseContext _context;
        private MySqlConnection? _connection;
        private MySqlTransaction? _transaction;
     private bool _disposed;

        // Lazy initialization of repositories
     private IUserRepository? _users;
        private IStudentRepository? _students;
        private IAttendanceRepository? _attendances;
        private IGradeRepository? _grades;
     private ICourseRepository? _courses;

        public UnitOfWork()
        {
            _context = DatabaseContext.Instance;
  }

  public IUserRepository Users => _users ??= new UserRepository();
        public IStudentRepository Students => _students ??= new StudentRepository();
        public IAttendanceRepository Attendances => _attendances ??= new AttendanceRepository();
 public IGradeRepository Grades => _grades ??= new GradeRepository();
public ICourseRepository Courses => _courses ??= new CourseRepository();

     /// <summary>
        /// Save all changes made in this unit of work
        /// </summary>
   public int Complete()
        {
 try
     {
       // If transaction exists, commit it
    if (_transaction != null)
      {
      _transaction.Commit();
    return 1; // Success
   }
     return 0;
    }
            catch
   {
              // If commit fails, rollback
      _transaction?.Rollback();
       throw;
     }
        }

   /// <summary>
     /// Async version of Complete
        /// </summary>
     public async Task<int> CompleteAsync()
        {
       return await Task.Run(() => Complete());
     }

     /// <summary>
 /// Begin a new database transaction
 /// </summary>
   public void BeginTransaction()
   {
            if (_connection == null)
  {
      _connection = _context.GetOpenConnection();
            }

   if (_transaction == null)
    {
    _transaction = _connection.BeginTransaction();
   }
        }

   /// <summary>
   /// Commit the current transaction
        /// </summary>
  public void Commit()
 {
 if (_transaction != null)
   {
     _transaction.Commit();
       _transaction.Dispose();
      _transaction = null;
   }
 }

        /// <summary>
        /// Rollback the current transaction
        /// </summary>
   public void Rollback()
     {
  if (_transaction != null)
      {
 _transaction.Rollback();
      _transaction.Dispose();
   _transaction = null;
   }
    }

        /// <summary>
  /// Dispose resources
/// </summary>
        public void Dispose()
        {
   Dispose(true);
   GC.SuppressFinalize(this);
        }

   protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
     {
       if (disposing)
      {
// Dispose managed resources
      _transaction?.Dispose();
     _connection?.Dispose();
       }

      _disposed = true;
   }
        }
    }
}

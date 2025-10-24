using System;
using System.Threading.Tasks;

namespace EduLog.Core.Interfaces
{
  /// <summary>
    /// Unit of Work Pattern Interface
  /// Manages transactions across multiple repositories
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        // Repositories
        IUserRepository Users { get; }
        IStudentRepository Students { get; }
        IAttendanceRepository Attendances { get; }
        IGradeRepository Grades { get; }
ICourseRepository Courses { get; }

        // Transaction management
        int Complete();
  Task<int> CompleteAsync();
        void BeginTransaction();
   void Commit();
        void Rollback();
    }
}

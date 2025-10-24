using EduLog.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EduLog.Core.Interfaces
{
    /// <summary>
    /// User Repository Interface
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
 User? GetByUsername(string username);
   User? GetByEmail(string email);
        User? GetByUsernameOrEmail(string identifier);
  Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameOrEmailAsync(string identifier);
        bool ValidateCredentials(string usernameOrEmail, string passwordHash, UserRole role);
    }

    /// <summary>
    /// Student Repository Interface
    /// </summary>
    public interface IStudentRepository : IRepository<Student>
    {
   Student? GetByUserId(int userId);
   Student? GetByStudentCode(string studentCode);
  Task<Student?> GetByUserIdAsync(int userId);
  Task<Student?> GetByStudentCodeAsync(string studentCode);
        IEnumerable<Student> GetByGender(Gender gender);
   IEnumerable<Student> GetByClass(string className);
        int GetTotalCount();
        int GetCountByGender(Gender gender);
    }

    /// <summary>
    /// Attendance Repository Interface
    /// </summary>
    public interface IAttendanceRepository : IRepository<Attendance>
  {
        IEnumerable<Attendance> GetByStudentId(int studentId);
        IEnumerable<Attendance> GetByDate(System.DateTime date);
        IEnumerable<Attendance> GetByDateRange(System.DateTime startDate, System.DateTime endDate);
        Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Attendance>> GetByDateAsync(System.DateTime date);
int GetCountByStatus(int studentId, AttendanceStatus status);
        double GetAttendanceRate(int studentId);
    }

    /// <summary>
    /// Grade Repository Interface
    /// </summary>
    public interface IGradeRepository : IRepository<Grade>
{
    IEnumerable<Grade> GetByStudentId(int studentId);
        IEnumerable<Grade> GetBySubject(string subject);
        IEnumerable<Grade> GetByStudentAndSubject(int studentId, string subject);
        Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId);
        Task<IEnumerable<Grade>> GetBySubjectAsync(string subject);
   double GetAveragePercentage(int studentId);
     double GetAveragePercentageBySubject(int studentId, string subject);
        IEnumerable<string> GetDistinctSubjects();
    }

    /// <summary>
    /// Course Repository Interface
    /// </summary>
    public interface ICourseRepository : IRepository<Course>
    {
   Course? GetByName(string courseName);
        Task<Course?> GetByNameAsync(string courseName);
     IEnumerable<string> GetCourseNames();
    }
}

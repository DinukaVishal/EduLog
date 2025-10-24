using EduLog.Core.Entities;
using EduLog.Core.Interfaces;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace EduLog.Infrastructure.Data.Repositories
{
    public class StudentRepository : RepositoryBase<Student>, IStudentRepository
    {
        protected override string GetTableName() => "students";
    protected override string GetSelectQuery() => 
  "SELECT id, user_id, first_name, last_name, student_code, class, gender, phone, address, birthdate FROM students";

        protected override Student MapFromReader(MySqlDataReader reader)
   {
       return new Student
   {
      Id = reader.GetInt32("id"),
      UserId = reader.GetInt32("user_id"),
        FirstName = reader.GetString("first_name"),
      LastName = reader.GetString("last_name"),
  StudentCode = reader.GetString("student_code"),
       Class = reader.IsDBNull(reader.GetOrdinal("class")) ? null : reader.GetString("class"),
     Gender = Enum.Parse<Gender>(reader.IsDBNull(reader.GetOrdinal("gender")) ? "Male" : reader.GetString("gender")),
     Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? null : reader.GetString("phone"),
  Address = reader.IsDBNull(reader.GetOrdinal("address")) ? null : reader.GetString("address"),
     Birthdate = reader.IsDBNull(reader.GetOrdinal("birthdate")) ? null : reader.GetDateTime("birthdate")
   };
        }

  public override Student? GetById(int id)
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

   public override IEnumerable<Student> GetAll()
        {
   var students = new List<Student>();
       using (var connection = _context.GetOpenConnection())
   {
    using (var command = new MySqlCommand(GetSelectQuery(), connection))
       using (var reader = command.ExecuteReader())
    {
          while (reader.Read())
   {
students.Add(MapFromReader(reader));
 }
   }
      }
    return students;
   }

        public override IEnumerable<Student> Find(Expression<Func<Student, bool>> predicate)
     {
   return GetAll().Where(predicate.Compile());
   }

        public override void Add(Student entity)
        {
    var query = "INSERT INTO students (user_id, first_name, last_name, student_code, class, gender) VALUES (@user_id, @first_name, @last_name, @student_code, @class, @gender)";
   _context.ExecuteNonQuery(query,
     new MySqlParameter("@user_id", entity.UserId),
   new MySqlParameter("@first_name", entity.FirstName),
     new MySqlParameter("@last_name", entity.LastName),
     new MySqlParameter("@student_code", entity.StudentCode),
  new MySqlParameter("@class", (object?)entity.Class ?? DBNull.Value),
    new MySqlParameter("@gender", entity.Gender.ToString()));
  }

     public override void Update(Student entity)
        {
       var query = "UPDATE students SET first_name = @first_name, last_name = @last_name, class = @class, gender = @gender, phone = @phone, address = @address WHERE id = @id";
   _context.ExecuteNonQuery(query,
     new MySqlParameter("@first_name", entity.FirstName),
    new MySqlParameter("@last_name", entity.LastName),
    new MySqlParameter("@class", (object?)entity.Class ?? DBNull.Value),
      new MySqlParameter("@gender", entity.Gender.ToString()),
  new MySqlParameter("@phone", (object?)entity.Phone ?? DBNull.Value),
new MySqlParameter("@address", (object?)entity.Address ?? DBNull.Value),
   new MySqlParameter("@id", entity.Id));
    }

        public override void Remove(Student entity)
        {
    var query = "DELETE FROM students WHERE id = @id";
   _context.ExecuteNonQuery(query, new MySqlParameter("@id", entity.Id));
        }

     // IStudentRepository specific implementations
  public Student? GetByUserId(int userId)
      {
   using (var connection = _context.GetOpenConnection())
    {
       var query = $"{GetSelectQuery()} WHERE user_id = @user_id";
 using (var command = new MySqlCommand(query, connection))
   {
  command.Parameters.AddWithValue("@user_id", userId);
  using (var reader = command.ExecuteReader())
       {
return reader.Read() ? MapFromReader(reader) : null;
    }
   }
   }
        }

    public Student? GetByStudentCode(string studentCode)
 {
   using (var connection = _context.GetOpenConnection())
      {
       var query = $"{GetSelectQuery()} WHERE student_code = @student_code";
   using (var command = new MySqlCommand(query, connection))
   {
  command.Parameters.AddWithValue("@student_code", studentCode);
    using (var reader = command.ExecuteReader())
 {
       return reader.Read() ? MapFromReader(reader) : null;
  }
      }
      }
 }

        public System.Threading.Tasks.Task<Student?> GetByUserIdAsync(int userId) => 
   System.Threading.Tasks.Task.Run(() => GetByUserId(userId));

     public System.Threading.Tasks.Task<Student?> GetByStudentCodeAsync(string studentCode) => 
       System.Threading.Tasks.Task.Run(() => GetByStudentCode(studentCode));

public IEnumerable<Student> GetByGender(Gender gender)
   {
   return GetAll().Where(s => s.Gender == gender);
   }

  public IEnumerable<Student> GetByClass(string className)
        {
   return GetAll().Where(s => s.Class != null && s.Class.Equals(className, StringComparison.OrdinalIgnoreCase));
  }

     public int GetTotalCount()
   {
   var result = _context.ExecuteScalar("SELECT COUNT(*) FROM students");
   return result != null ? Convert.ToInt32(result) : 0;
        }

  public int GetCountByGender(Gender gender)
        {
   var result = _context.ExecuteScalar("SELECT COUNT(*) FROM students WHERE gender = @gender",
  new MySqlParameter("@gender", gender.ToString()));
   return result != null ? Convert.ToInt32(result) : 0;
        }
}

    public class AttendanceRepository : RepositoryBase<Attendance>, IAttendanceRepository
    {
    protected override string GetTableName() => "attendance";
        protected override string GetSelectQuery() => 
       "SELECT id, student_id, date, status, notes, created_at FROM attendance";

   protected override Attendance MapFromReader(MySqlDataReader reader)
        {
   return new Attendance
  {
   Id = reader.GetInt32("id"),
   StudentId = reader.GetInt32("student_id"),
    Date = reader.GetDateTime("date"),
      Status = Enum.Parse<AttendanceStatus>(reader.GetString("status")),
   Notes = reader.IsDBNull(reader.GetOrdinal("notes")) ? null : reader.GetString("notes"),
       CreatedAt = reader.GetDateTime("created_at")
   };
  }

// Basic CRUD implementations similar to StudentRepository...
        public override Attendance? GetById(int id)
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

  public override IEnumerable<Attendance> GetAll()
     {
            var records = new List<Attendance>();
     using (var connection = _context.GetOpenConnection())
            {
     using (var command = new MySqlCommand(GetSelectQuery(), connection))
   using (var reader = command.ExecuteReader())
  {
while (reader.Read())
       {
      records.Add(MapFromReader(reader));
  }
      }
  }
   return records;
        }

      public override IEnumerable<Attendance> Find(Expression<Func<Attendance, bool>> predicate) => 
   GetAll().Where(predicate.Compile());

     public override void Add(Attendance entity)
        {
       var query = "INSERT INTO attendance (student_id, date, status, notes) VALUES (@student_id, @date, @status, @notes)";
_context.ExecuteNonQuery(query,
    new MySqlParameter("@student_id", entity.StudentId),
   new MySqlParameter("@date", entity.Date),
     new MySqlParameter("@status", entity.Status.ToString()),
      new MySqlParameter("@notes", (object?)entity.Notes ?? DBNull.Value));
  }

   public override void Update(Attendance entity)
  {
            var query = "UPDATE attendance SET status = @status, notes = @notes WHERE id = @id";
    _context.ExecuteNonQuery(query,
   new MySqlParameter("@status", entity.Status.ToString()),
       new MySqlParameter("@notes", (object?)entity.Notes ?? DBNull.Value),
      new MySqlParameter("@id", entity.Id));
        }

        public override void Remove(Attendance entity)
   {
     var query = "DELETE FROM attendance WHERE id = @id";
 _context.ExecuteNonQuery(query, new MySqlParameter("@id", entity.Id));
 }

  // IAttendanceRepository specific implementations
   public IEnumerable<Attendance> GetByStudentId(int studentId)
    {
  return GetAll().Where(a => a.StudentId == studentId);
 }

 public IEnumerable<Attendance> GetByDate(DateTime date)
 {
   return GetAll().Where(a => a.Date.Date == date.Date);
}

        public IEnumerable<Attendance> GetByDateRange(DateTime startDate, DateTime endDate)
        {
   return GetAll().Where(a => a.Date >= startDate && a.Date <= endDate);
}

      public System.Threading.Tasks.Task<IEnumerable<Attendance>> GetByStudentIdAsync(int studentId) => 
       System.Threading.Tasks.Task.Run(() => GetByStudentId(studentId));

        public System.Threading.Tasks.Task<IEnumerable<Attendance>> GetByDateAsync(DateTime date) => 
   System.Threading.Tasks.Task.Run(() => GetByDate(date));

        public int GetCountByStatus(int studentId, AttendanceStatus status)
   {
  return GetByStudentId(studentId).Count(a => a.Status == status);
     }

        public double GetAttendanceRate(int studentId)
 {
   var records = GetByStudentId(studentId).ToList();
       if (!records.Any()) return 0;

   int presentCount = records.Count(a => a.Status == AttendanceStatus.Present);
     return Math.Round((double)presentCount / records.Count * 100, 2);
  }
    }

    public class GradeRepository : RepositoryBase<Grade>, IGradeRepository
{
  protected override string GetTableName() => "grades";
  protected override string GetSelectQuery() => 
   "SELECT id, student_id, subject, grade, max_grade, exam_type, date, created_at FROM grades";

        protected override Grade MapFromReader(MySqlDataReader reader)
  {
     return new Grade
 {
     Id = reader.GetInt32("id"),
StudentId = reader.GetInt32("student_id"),
  Subject = reader.GetString("subject"),
   GradeValue = reader.GetDecimal("grade"),
      MaxGrade = reader.GetDecimal("max_grade"),
      ExamType = reader.IsDBNull(reader.GetOrdinal("exam_type")) ? null : reader.GetString("exam_type"),
    Date = reader.GetDateTime("date"),
    CreatedAt = reader.GetDateTime("created_at")
   };
}

        // Basic CRUD and specific implementations...
        public override Grade? GetById(int id)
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

        public override IEnumerable<Grade> GetAll()
        {
   var grades = new List<Grade>();
  using (var connection = _context.GetOpenConnection())
 {
   using (var command = new MySqlCommand(GetSelectQuery(), connection))
      using (var reader = command.ExecuteReader())
   {
    while (reader.Read())
      {
 grades.Add(MapFromReader(reader));
 }
 }
   }
 return grades;
}

        public override IEnumerable<Grade> Find(Expression<Func<Grade, bool>> predicate) => 
   GetAll().Where(predicate.Compile());

    public override void Add(Grade entity)
     {
   var query = "INSERT INTO grades (student_id, subject, grade, max_grade, exam_type, date) VALUES (@student_id, @subject, @grade, @max_grade, @exam_type, @date)";
   _context.ExecuteNonQuery(query,
    new MySqlParameter("@student_id", entity.StudentId),
      new MySqlParameter("@subject", entity.Subject),
 new MySqlParameter("@grade", entity.GradeValue),
      new MySqlParameter("@max_grade", entity.MaxGrade),
   new MySqlParameter("@exam_type", (object?)entity.ExamType ?? DBNull.Value),
    new MySqlParameter("@date", entity.Date));
        }

    public override void Update(Grade entity)
 {
     var query = "UPDATE grades SET subject = @subject, grade = @grade, max_grade = @max_grade, exam_type = @exam_type WHERE id = @id";
  _context.ExecuteNonQuery(query,
      new MySqlParameter("@subject", entity.Subject),
    new MySqlParameter("@grade", entity.GradeValue),
    new MySqlParameter("@max_grade", entity.MaxGrade),
       new MySqlParameter("@exam_type", (object?)entity.ExamType ?? DBNull.Value),
  new MySqlParameter("@id", entity.Id));
     }

     public override void Remove(Grade entity)
        {
 var query = "DELETE FROM grades WHERE id = @id";
  _context.ExecuteNonQuery(query, new MySqlParameter("@id", entity.Id));
   }

   public IEnumerable<Grade> GetByStudentId(int studentId) => 
   GetAll().Where(g => g.StudentId == studentId);

   public IEnumerable<Grade> GetBySubject(string subject) => 
   GetAll().Where(g => g.Subject.Equals(subject, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<Grade> GetByStudentAndSubject(int studentId, string subject) => 
     GetAll().Where(g => g.StudentId == studentId && g.Subject.Equals(subject, StringComparison.OrdinalIgnoreCase));

  public System.Threading.Tasks.Task<IEnumerable<Grade>> GetByStudentIdAsync(int studentId) => 
   System.Threading.Tasks.Task.Run(() => GetByStudentId(studentId));

        public System.Threading.Tasks.Task<IEnumerable<Grade>> GetBySubjectAsync(string subject) => 
   System.Threading.Tasks.Task.Run(() => GetBySubject(subject));

        public double GetAveragePercentage(int studentId)
        {
   var grades = GetByStudentId(studentId).ToList();
   return grades.Any() ? grades.Average(g => g.Percentage) : 0;
        }

 public double GetAveragePercentageBySubject(int studentId, string subject)
   {
   var grades = GetByStudentAndSubject(studentId, subject).ToList();
   return grades.Any() ? grades.Average(g => g.Percentage) : 0;
        }

        public IEnumerable<string> GetDistinctSubjects() => 
   GetAll().Select(g => g.Subject).Distinct();
    }

    public class CourseRepository : RepositoryBase<Course>, ICourseRepository
    {
        protected override string GetTableName() => "course";
  protected override string GetSelectQuery() => 
   "SELECT id, CourseName, period, description FROM course";

protected override Course MapFromReader(MySqlDataReader reader)
   {
       return new Course
 {
  Id = reader.GetInt32("id"),
   CourseName = reader.GetString("CourseName"),
    Period = reader.GetInt32("period"),
    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description")
      };
        }

   // Basic CRUD implementations...
   public override Course? GetById(int id)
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

   public override IEnumerable<Course> GetAll()
      {
       var courses = new List<Course>();
     using (var connection = _context.GetOpenConnection())
       {
 using (var command = new MySqlCommand(GetSelectQuery(), connection))
     using (var reader = command.ExecuteReader())
      {
  while (reader.Read())
    {
    courses.Add(MapFromReader(reader));
   }
   }
   }
      return courses;
   }

  public override IEnumerable<Course> Find(Expression<Func<Course, bool>> predicate) => 
  GetAll().Where(predicate.Compile());

  public override void Add(Course entity)
  {
   var query = "INSERT INTO course (CourseName, period, description) VALUES (@CourseName, @period, @description)";
   _context.ExecuteNonQuery(query,
  new MySqlParameter("@CourseName", entity.CourseName),
   new MySqlParameter("@period", entity.Period),
   new MySqlParameter("@description", (object?)entity.Description ?? DBNull.Value));
  }

public override void Update(Course entity)
   {
       var query = "UPDATE course SET CourseName = @CourseName, period = @period, description = @description WHERE id = @id";
    _context.ExecuteNonQuery(query,
      new MySqlParameter("@CourseName", entity.CourseName),
    new MySqlParameter("@period", entity.Period),
  new MySqlParameter("@description", (object?)entity.Description ?? DBNull.Value),
    new MySqlParameter("@id", entity.Id));
   }

   public override void Remove(Course entity)
  {
var query = "DELETE FROM course WHERE id = @id";
   _context.ExecuteNonQuery(query, new MySqlParameter("@id", entity.Id));
  }

   public Course? GetByName(string courseName) => 
   GetAll().FirstOrDefault(c => c.CourseName.Equals(courseName, StringComparison.OrdinalIgnoreCase));

        public System.Threading.Tasks.Task<Course?> GetByNameAsync(string courseName) => 
   System.Threading.Tasks.Task.Run(() => GetByName(courseName));

      public IEnumerable<string> GetCourseNames() => 
  GetAll().Select(c => c.CourseName);
    }
}

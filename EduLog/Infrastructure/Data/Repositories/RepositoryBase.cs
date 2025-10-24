using EduLog.Core.Interfaces;
using EduLog.Infrastructure.Data.Context;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EduLog.Infrastructure.Data.Repositories
{
  /// <summary>
    /// Base Repository Implementation
    /// </summary>
    public abstract class RepositoryBase<T> : IRepository<T> where T : class
    {
        protected readonly DatabaseContext _context;

        protected RepositoryBase()
   {
       _context = DatabaseContext.Instance;
        }

// Abstract methods to be implemented by derived classes
     protected abstract T MapFromReader(MySqlDataReader reader);
        protected abstract string GetTableName();
   protected abstract string GetSelectQuery();

     public abstract T? GetById(int id);
   public abstract IEnumerable<T> GetAll();
   public abstract IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        public abstract void Add(T entity);
        public abstract void Update(T entity);
   public abstract void Remove(T entity);

// Default implementations
        public void AddRange(IEnumerable<T> entities)
   {
   foreach (var entity in entities)
            {
    Add(entity);
            }
    }

        public void RemoveRange(IEnumerable<T> entities)
     {
   foreach (var entity in entities)
 {
  Remove(entity);
    }
   }

    public int Count(Expression<Func<T, bool>>? predicate = null)
  {
  var query = $"SELECT COUNT(*) FROM {GetTableName()}";
      var count = _context.ExecuteScalar(query);
      return count != null ? Convert.ToInt32(count) : 0;
   }

   public bool Any(Expression<Func<T, bool>> predicate)
 {
      return Count(predicate) > 0;
  }

   // Async implementations
 public virtual async Task<T?> GetByIdAsync(int id)
        {
   return await Task.Run(() => GetById(id));
   }

  public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
  return await Task.Run(() => GetAll());
        }

 public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
   {
      return await Task.Run(() => Find(predicate));
        }

 public virtual async Task AddAsync(T entity)
     {
  await Task.Run(() => Add(entity));
}

      public virtual async Task AddRangeAsync(IEnumerable<T> entities)
        {
      await Task.Run(() => AddRange(entities));
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
   {
       return await Task.Run(() => Count(predicate));
        }

        public virtual async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
return await Task.Run(() => Any(predicate));
        }
    }
}

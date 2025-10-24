using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EduLog.Core.Interfaces
{
    /// <summary>
    /// Generic Repository Interface
    /// </summary>
    public interface IRepository<T> where T : class
    {
        // Synchronous methods
        T? GetById(int id);
        IEnumerable<T> GetAll();
   IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void AddRange(IEnumerable<T> entities);
        void Update(T entity);
        void Remove(T entity);
   void RemoveRange(IEnumerable<T> entities);
        int Count(Expression<Func<T, bool>>? predicate = null);
   bool Any(Expression<Func<T, bool>> predicate);

        // Asynchronous methods
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
   Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    }
}

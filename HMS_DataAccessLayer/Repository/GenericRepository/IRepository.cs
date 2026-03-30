using HMS_DataAccessLayer.Data;
using HMS_EntityLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HMS_DataAccessLayer.Repository.GenericRepository
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T Get(Expression<Func<T, bool>> filter);
        void Add(T entity);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
        Task<PaginatedList<T>> GetPaginatedAsync(int pageIndex, int pageSize);
    }

    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        public Repository(ApplicationDbContext context)
        {
            _context = context;
        }
        public IEnumerable<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }
        public T Get(Expression<Func<T, bool>> filter)
        {
            return _context.Set<T>().FirstOrDefault(filter);
        }
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
        }
        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
        public void RemoveRange(IEnumerable<T> entities)
        {
            _context.Set<T>().RemoveRange(entities);
        }

        public Task<PaginatedList<T>> GetPaginatedAsync(int pageIndex, int pageSize)
        {
            var query = _context.Set<T>().AsQueryable();

            return PaginatedList<T>.CreateAsync(query, pageIndex, pageSize);
        }
    }
}

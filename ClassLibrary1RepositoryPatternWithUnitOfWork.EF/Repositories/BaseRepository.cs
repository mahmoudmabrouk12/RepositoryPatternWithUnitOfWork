
using ClassLibrary1RepositoryPatternWithUnitOfWork.EF;
using Microsoft.EntityFrameworkCore;
using RepositoryPatternWithUnitOfWork.Core.Const;
using RepositoryPatternWithUnitOfWork.Core.interfaces;
using System.Linq.Expressions;

namespace RepositoryPatternWithUnitOfWork.EF.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly AppDbContext _appDbContext;

        public BaseRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public T Add(T entity)
        {
           _appDbContext.Set<T>().Add(entity);
            
            return entity;
        }

        public IEnumerable<T> AddRange(IEnumerable<T> entities)
        {
            _appDbContext.Set<T>().AddRange( entities);
           
            return entities;
        }

        public T Find(Expression<Func<T, bool>> Match, string[] Includes)
        { 
            IQueryable<T> Query = _appDbContext.Set<T>();
            if(Includes != null)
            {
                foreach (var Include in Includes)
                    Query = Query.Include(Include);
                
            }
            return Query.SingleOrDefault(Match);
        
        
        
        }

        public IReadOnlyList<T> FindAll(Expression<Func<T, bool>> Match, string[] Includes)
        {
            IQueryable<T> Query = _appDbContext.Set<T>();
            if (Includes != null)
            {
                foreach (var Include in Includes)
                    Query = Query.Include(Include);

            }
            return Query.Where(Match).ToList();
        }

        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take,
           Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.OrderByAcsinding)
        {
            IQueryable<T> query = _appDbContext.Set<T>().Where(criteria);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.OrderByAcsinding)
                    query = query.OrderBy(orderBy);
                else
                    query = query.OrderByDescending(orderBy);
            }

            return query.ToList();
        }

        public IReadOnlyList<T> GetAll()
        {
            return _appDbContext.Set<T>().AsNoTracking().ToList();
        }

        public T GetById(int Id)
        {
            return _appDbContext.Set<T>().Find(Id);
           
        }

        public async Task<T> GetByIdAsync(int Id)
        {
            return await _appDbContext.Set<T>().FindAsync(Id);
        }



        public T Update(T entity)
        {
            _appDbContext.Update(entity);
            return entity;
        }

        public void Delete(T entity)
        {
            _appDbContext.Set<T>().Remove(entity);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            _appDbContext.Set<T>().RemoveRange(entities);
        }

        public void Attach(T entity)
        {
            _appDbContext.Set<T>().Attach(entity);
        }

        public void AttachRange(IEnumerable<T> entities)
        {
            _appDbContext.Set<T>().AttachRange(entities);
        }

        public int Count()
        {
            return _appDbContext.Set<T>().Count();
        }

        public int Count(Expression<Func<T, bool>> criteria)
        {
            return _appDbContext.Set<T>().Count(criteria);
        }

        public async Task<int> CountAsync()
        {
            return await _appDbContext.Set<T>().CountAsync();
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> criteria)
        {
            return await _appDbContext.Set<T>().CountAsync(criteria);
        }
    
}
}


using RepositoryPatternWithUnitOfWork.Core.Const;
using System.Linq.Expressions;

namespace RepositoryPatternWithUnitOfWork.Core.interfaces
{
    public interface IBaseRepository<T> where T : class
    {
        public T GetById(int Id);
        public Task<T> GetByIdAsync(int Id);
        public IReadOnlyList<T> GetAll();
        T Find(Expression<Func<T ,  bool >> Match , string [] Includes);
        IReadOnlyList<T> FindAll(Expression<Func<T, bool>> Match, string[] Includes);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? take, int? skip,
             Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.OrderByAcsinding);
        T Add(T entity);
        IEnumerable<T> AddRange(IEnumerable<T> entities);


        T Update(T entity);
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);
        void Attach(T entity);
        void AttachRange(IEnumerable<T> entities);
        int Count();
        int Count(Expression<Func<T, bool>> criteria);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<T, bool>> criteria);
    

}
}

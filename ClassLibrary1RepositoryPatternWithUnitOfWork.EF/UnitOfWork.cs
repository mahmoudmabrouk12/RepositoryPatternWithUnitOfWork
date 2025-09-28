using ClassLibrary1RepositoryPatternWithUnitOfWork.EF;
using RepositoryPatternWithUnitOfWork.Core.interfaces;
using RepositoryPatternWithUnitOfWork.Core.Models;
using RepositoryPatternWithUnitOfWork.EF.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryPatternWithUnitOfWork.EF
{
    public  class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _appDbContext;
        public IBaseRepository<Author> Authores { get; private set; }
        public IBookRepository Books { get; private set; }


        public UnitOfWork(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            Authores = new BaseRepository<Author>(_appDbContext);
            Books = new BookRepository (_appDbContext);



        }


        public int Complete()
        {
            return _appDbContext.SaveChanges();
        }

        public void Dispose()
        {
            _appDbContext.Dispose();
        }
    }
}

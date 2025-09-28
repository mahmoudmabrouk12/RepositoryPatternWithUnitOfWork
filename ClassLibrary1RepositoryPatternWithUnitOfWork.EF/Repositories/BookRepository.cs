using ClassLibrary1RepositoryPatternWithUnitOfWork.EF;
using RepositoryPatternWithUnitOfWork.Core.interfaces;
using RepositoryPatternWithUnitOfWork.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryPatternWithUnitOfWork.EF.Repositories
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        public BookRepository(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public IEnumerable<Book> Special_Method()
        {
            throw new NotImplementedException();
        }
    }
}

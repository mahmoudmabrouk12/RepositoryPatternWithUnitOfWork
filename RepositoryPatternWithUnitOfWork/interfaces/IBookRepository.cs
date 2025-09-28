using RepositoryPatternWithUnitOfWork.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryPatternWithUnitOfWork.Core.interfaces
{
    public interface IBookRepository : IBaseRepository<Book>
    {
        IEnumerable<Book> Special_Method();
    }
}

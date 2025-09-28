using RepositoryPatternWithUnitOfWork.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace RepositoryPatternWithUnitOfWork.Core.interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        public IBaseRepository<Author > Authores { get; }
        public IBookRepository  Books { get; }

        int Complete();
    }
}

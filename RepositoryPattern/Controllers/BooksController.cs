using Microsoft.AspNetCore.Mvc;
using RepositoryPatternWithUnitOfWork.Core.Const;
using RepositoryPatternWithUnitOfWork.Core.interfaces;
using RepositoryPatternWithUnitOfWork.Core.Models;

namespace RepositoryPatternWithUnitOfWork.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public BooksController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("Get-By-Id/{Id}")]
        public IActionResult Get(int Id)
        {

            return Ok(_unitOfWork.Books.GetById(Id));

        }
        [HttpGet("Find")]
        public IActionResult Find()
        {

            return Ok(_unitOfWork.Books.Find( m=>m.AuthorId == 1 , new[] {"Author"}));

        }
        [HttpGet("FindAll")]
        public IActionResult FindAll()
        {

            return Ok(_unitOfWork.Books.Find(m => m.Title=="The Alchemist – Paulo Coelho", new[] { "Author" }));

        }

        [HttpGet("GetOrderd")]
        public IActionResult GetOrderd()
        {

            return Ok(_unitOfWork.Books.FindAll(m => m.AuthorId == 1,null , null ,b=>b.Id, orderByDirection: OrderBy.OrderByDecsinding));

        }



        [HttpPost("Add")]
        public IActionResult Add()
        {
            var book = _unitOfWork.Books.Add(new Book { AuthorId = 1, Title = "iiiiiiiiiiiii" });
            _unitOfWork.Complete();
            return Ok(book);

        }

    }

}

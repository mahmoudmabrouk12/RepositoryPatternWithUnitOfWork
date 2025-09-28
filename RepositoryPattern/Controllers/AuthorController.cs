using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RepositoryPatternWithUnitOfWork.Core.interfaces;
using RepositoryPatternWithUnitOfWork.Core.Models;

namespace RepositoryPatternWithUnitOfWork.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthorController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Get(int Id)
        {
            
            return Ok(_unitOfWork.Authores.GetById(Id));

        }

        [HttpGet("Get-By-Id/{Id}")]
        public async Task<IActionResult> GetByIdAsync(int Id) 
        {
            return Ok(await _unitOfWork.Authores.GetByIdAsync(Id));
        }
        [HttpGet("Get-All")]
        public IActionResult Getall()
        {
            return Ok(_unitOfWork.Authores.GetAll());
        }

    }
}

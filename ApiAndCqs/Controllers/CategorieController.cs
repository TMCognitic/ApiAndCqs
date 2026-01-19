using ApiAndCqs.Domain.Commands;
using ApiAndCqs.Domain.Entities;
using ApiAndCqs.Domain.Queries;
using ApiAndCqs.Domain.Repositories;
using ApiAndCqs.Dtos;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Tools.Cqs.Results;

namespace ApiAndCqs.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategorieController : ControllerBase
    {
        private readonly ICategorieRepository _repository;

        public CategorieController(ICategorieRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            CqsResult<IEnumerable<Categorie>> cqsResult = _repository.Execute(new GetCategorieQuery());

            if (cqsResult.IsFailure)
                return BadRequest(cqsResult);

            return Ok(cqsResult);
        }

        [HttpGet("id")]
        public IActionResult Get(int id)
        {
            CqsResult<Categorie> cqsResult = _repository.Execute(new GetCategorieByIdQuery(id));

            if (cqsResult.IsFailure)
                return BadRequest(cqsResult);

            return Ok(cqsResult);
        }


        [HttpPost]
        public IActionResult Post(CreerCategorieDto dto)
        {
            CqsResult cqsResult = _repository.Execute(new CreerCategorieCommand(dto.Nom));

            if(cqsResult.IsFailure)
                return BadRequest(cqsResult);

            return Ok(cqsResult);
        }
    }
}

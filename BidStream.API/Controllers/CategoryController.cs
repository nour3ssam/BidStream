using BidStream.Application.Features.Categories.Commands.CreateCategory;
using BidStream.Application.Features.Categories.Commands.DeleteCategory;
using BidStream.Application.Features.Categories.Commands.UpdateCategory;
using BidStream.Application.Features.Categories.Queries.GetAllCategories;
using BidStream.Application.Features.Categories.Queries.GetCategoryById;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BidStream.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<GetAllCategoriesQueryResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetAllCategoriesQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GetCategoryByIdQueryResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery { Id = id }, cancellationToken);
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreateCategoryCommandResponse>> Create([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken)
        {
            return await _mediator.Send(command, cancellationToken);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UpdateCategoryCommandResponse>> Update(int id, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
        {
            if (command.Id != 0 && command.Id != id)
            {
                return BadRequest();
            }

            command.Id = id;
            var result = await _mediator.Send(command, cancellationToken);
            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _mediator.Send(new DeleteCategoryCommand { Id = id }, cancellationToken);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

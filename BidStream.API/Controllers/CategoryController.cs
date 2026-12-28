using BidStream.Application.Features.Categories.Commands.CreateCategory;
using BidStream.Application.Features.Categories.Commands.DeleteCategory;
using BidStream.Application.Features.Categories.Commands.UpdateCategory;
using BidStream.Application.Features.Categories.Queries.GetAllCategories;
using BidStream.Application.Features.Categories.Queries.GetCategoryById;
using BidStream.Application.Responses;
using MediatR;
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
        public async Task<ActionResult<BaseResponse<List<GetAllCategoriesQueryResponse>>>> GetAll(CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new GetAllCategoriesQuery(), cancellationToken);
            return StatusCode(response.Meta.Code, response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BaseResponse<GetCategoryByIdQueryResponse>>> GetById(int id, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new GetCategoryByIdQuery { Id = id }, cancellationToken);
            return StatusCode(response.Meta.Code, response);
        }

        [HttpPost]
        public async Task<ActionResult<BaseResponse<CreateCategoryCommandResponse>>> Create([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(command, cancellationToken);
            return StatusCode(response.Meta.Code, response);
        }

        [HttpPut]
        public async Task<ActionResult<BaseResponse<UpdateCategoryCommandResponse>>> Update([FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(command, cancellationToken);
            return StatusCode(response.Meta.Code, response);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<BaseResponse<bool>>> Delete(int id, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(new DeleteCategoryCommand { Id = id }, cancellationToken);
            return StatusCode(response.Meta.Code, response);
        }
    }
}

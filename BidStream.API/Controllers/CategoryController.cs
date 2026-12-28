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
    [Route("api/categories")]
    public class CategoryController : ApiControllerBase
    {
        private readonly IMediator _mediator;
        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<BaseResponse<List<GetAllCategoriesQueryResponse>>>> GetAll(CancellationToken cancellationToken)
        {
            return await HandleResponse(await _mediator.Send(new GetAllCategoriesQuery(), cancellationToken));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BaseResponse<GetCategoryByIdQueryResponse>>> GetById([FromRoute] int id, CancellationToken cancellationToken)
        {
            return await HandleResponse(await _mediator.Send(new GetCategoryByIdQuery { Id = id }, cancellationToken));
        }

        [HttpPost]
        public async Task<ActionResult<BaseResponse<CreateCategoryCommandResponse>>> Create([FromBody] CreateCategoryCommand command, CancellationToken cancellationToken)
        {
            return await HandleResponse(await _mediator.Send(command, cancellationToken));
        }

        [HttpPut]
        public async Task<ActionResult<BaseResponse<UpdateCategoryCommandResponse>>> Update([FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
        {
            return await HandleResponse(await _mediator.Send(command, cancellationToken));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<BaseResponse<bool>>> Delete([FromRoute] int id, CancellationToken cancellationToken)
        {
            return await HandleResponse(await _mediator.Send(new DeleteCategoryCommand { Id = id }, cancellationToken));
        }
    }
}

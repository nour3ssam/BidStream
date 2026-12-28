using BidStream.Application.Interfaces.Repositories;
using BidStream.Application.Responses;
using Mapster;
using MediatR;
using System.Net;

namespace BidStream.Application.Features.Categories.Queries.GetCategoryById
{
    public class GetCategoryByIdQuery : IRequest<BaseResponse<GetCategoryByIdQueryResponse>>
    {
        public int Id { get; set; }
    }

    internal class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, BaseResponse<GetCategoryByIdQueryResponse>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetCategoryByIdQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<BaseResponse<GetCategoryByIdQueryResponse>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);
            if (category is null)
            {
                return BaseResponse<GetCategoryByIdQueryResponse>.Failure($"Category with id {request.Id} was not found.", HttpStatusCode.NotFound);
            }

            var response = category.Adapt<GetCategoryByIdQueryResponse>();
            return BaseResponse<GetCategoryByIdQueryResponse>.Success(response, "Category retrieved successfully.");
        }
    }
}

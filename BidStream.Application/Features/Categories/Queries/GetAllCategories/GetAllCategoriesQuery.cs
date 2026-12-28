using BidStream.Application.Interfaces.Repositories;
using BidStream.Application.Responses;
using Mapster;
using MediatR;

namespace BidStream.Application.Features.Categories.Queries.GetAllCategories
{
    public class GetAllCategoriesQuery : IRequest<BaseResponse<List<GetAllCategoriesQueryResponse>>>
    {
    }

    internal class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, BaseResponse<List<GetAllCategoriesQueryResponse>>>
    {
        private readonly ICategoryRepository _categoryRepository;

        public GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<BaseResponse<List<GetAllCategoriesQueryResponse>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllAsync(cancellationToken: cancellationToken);
            var response = categories.Adapt<List<GetAllCategoriesQueryResponse>>();
            return BaseResponse<List<GetAllCategoriesQueryResponse>>.Success(response, "Categories retrieved successfully.");
        }
    }
}

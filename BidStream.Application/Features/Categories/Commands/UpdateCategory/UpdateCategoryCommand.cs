using BidStream.Application.Interfaces;
using BidStream.Application.Interfaces.Repositories;
using BidStream.Application.Responses;
using Mapster;
using MediatR;
using System.Net;

namespace BidStream.Application.Features.Categories.Commands.UpdateCategory
{
    public class UpdateCategoryCommand : IRequest<BaseResponse<UpdateCategoryCommandResponse>>
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }

    internal class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, BaseResponse<UpdateCategoryCommandResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryRepository _categoryRepository;

        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse<UpdateCategoryCommandResponse>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);
            if (category is null)
            {
                return BaseResponse<UpdateCategoryCommandResponse>.Failure($"Category with id {request.Id} was not found.", HttpStatusCode.NotFound);
            }

            request.Adapt(category);
            category.UpdatedAt = DateTime.UtcNow;

            _categoryRepository.Update(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = category.Adapt<UpdateCategoryCommandResponse>();
            return BaseResponse<UpdateCategoryCommandResponse>.Success(response, "Category updated successfully.");
        }
    }
}

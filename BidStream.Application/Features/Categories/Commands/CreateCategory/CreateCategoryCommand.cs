using BidStream.Application.Interfaces;
using BidStream.Application.Interfaces.Repositories;
using BidStream.Application.Responses;
using BidStream.Domain.Entities;
using Mapster;
using MediatR;
using System.Net;

namespace BidStream.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommand : IRequest<BaseResponse<CreateCategoryCommandResponse>>
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
    internal class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, BaseResponse<CreateCategoryCommandResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryRepository _categoryRepository;
        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
        {
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<BaseResponse<CreateCategoryCommandResponse>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = request.Adapt<Category>();
            _categoryRepository.Add(category);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var response = category.Adapt<CreateCategoryCommandResponse>();
            return BaseResponse<CreateCategoryCommandResponse>.Success(response, "Category created successfully.", HttpStatusCode.Created);
        }
    }
}

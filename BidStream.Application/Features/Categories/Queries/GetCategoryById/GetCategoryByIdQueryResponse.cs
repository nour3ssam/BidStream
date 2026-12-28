namespace BidStream.Application.Features.Categories.Queries.GetCategoryById
{
    public class GetCategoryByIdQueryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}

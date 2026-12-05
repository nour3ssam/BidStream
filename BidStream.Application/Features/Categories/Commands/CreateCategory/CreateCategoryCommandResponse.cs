using System;
using System.Collections.Generic;
using System.Text;

namespace BidStream.Application.Features.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandResponse
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}

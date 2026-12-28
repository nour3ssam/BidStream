using BidStream.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BidStream.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ApiControllerBase : ControllerBase
    {
        protected Task<ActionResult<BaseResponse<T>>> HandleResponse<T>(BaseResponse<T> result)
        {
            return Task.FromResult<ActionResult<BaseResponse<T>>>(
                StatusCode(result.Meta.Code, result));
        }
    }
}

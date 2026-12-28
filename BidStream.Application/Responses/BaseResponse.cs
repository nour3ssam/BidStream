using FluentValidation.Results;
using System.Net;

namespace BidStream.Application.Responses
{
    public class BaseResponse<T>
    {
        public ResponseMeta Meta { get; set; } = new();

        public T? Data { get; set; }

        public ResponseCache? Cache { get; set; }

        public ResponseError? Error { get; set; }

        public static BaseResponse<T> Success(
            T? data = default,
            string? message = null,
            HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            return new()
            {
                Data = data,
                Meta = new ResponseMeta
                {
                    Code = (int)statusCode,
                    Success = true,
                    Message = message ?? string.Empty,
                    Timestamp = DateTime.UtcNow
                }
            };
        }

        public static BaseResponse<T> Failure(
            string message,
            HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            return new()
            {
                Meta = new ResponseMeta
                {
                    Code = (int)statusCode,
                    Success = false,
                    Message = message,
                    Timestamp = DateTime.UtcNow
                }
            };
        }

        public static BaseResponse<T> Failure(
            string message,
            T data,
            HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            return new()
            {
                Data = data,
                Meta = new ResponseMeta
                {
                    Code = (int)statusCode,
                    Success = false,
                    Message = message,
                    Timestamp = DateTime.UtcNow
                }
            };
        }

        public static BaseResponse<T> FailureWithErrors(
            string message,
            Dictionary<string, List<string>> errors,
            HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        {
            return new()
            {
                Meta = new ResponseMeta
                {
                    Code = (int)statusCode,
                    Success = false,
                    Message = message,
                    Timestamp = DateTime.UtcNow
                },
                Error = new ResponseError
                {
                    Errors = errors
                }
            };
        }

        public static BaseResponse<T> ValidationFailure(
            IEnumerable<ValidationFailure> errors,
            string? message = null)
        {
            return new()
            {
                Meta = new ResponseMeta
                {
                    Code = (int)HttpStatusCode.UnprocessableEntity,
                    Success = false,
                    Message = message ?? "Validation failed",
                    Timestamp = DateTime.UtcNow
                },
                Error = new ResponseError
                {
                    Errors = errors.GetErrorsDictionary()
                }
            };
        }
    }

    public class ResponseMeta
    {
        public int Code { get; set; }

        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class ResponseCache
    {
        public ResponseGeneralCache? General { get; set; }

        public ResponsePersonalCache? Personal { get; set; }
    }

    public class ResponseGeneralCache
    {
        public Dictionary<string, ResponseCacheState> Items { get; set; } = [];
    }

    public class ResponsePersonalCache
    {
        public Dictionary<string, ResponseCacheState> Items { get; set; } = [];
    }

    public class ResponseCacheState
    {
        public int LastVersion { get; set; }

        public string LastAction { get; set; } = string.Empty;
    }

    public class ResponseError
    {
        public Dictionary<string, List<string>>? Errors { get; set; }
    }

    internal static class ValidationFailureExtensions
    {
        public static Dictionary<string, List<string>> GetErrorsDictionary(this IEnumerable<ValidationFailure> errors)
        {
            return errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).Distinct().ToList());
        }
    }
}

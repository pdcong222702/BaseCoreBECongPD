using FluentValidation;
using FluentValidation.Results;
using System.Net;

namespace BaseApplication.Exceptions
{
    public static class ErrorCtr
    {
        public static IEnumerable<ValidationFailure> ErrorBuilder(ErrorCode code, string message)
        {
            return new List<ValidationFailure>
            {
                new ValidationFailure
                {
                    ErrorCode = String.Format("Err{0}",code),
                    ErrorMessage = message
                }
            };
        }
        public static ErrorInfo ExtractErrorInfo(Exception ex)
        {
            if (ex is not ValidationException)
            {
                return new ErrorInfo
                {
                    errorCode = HttpStatusCode.InternalServerError,
                    errors = ex.Message,
                };
            }
            var errorInfo = (ValidationException)ex;
            return new ErrorInfo
            {
                errorCode = HttpStatusCode.BadRequest,
                errors = errorInfo.Errors,
                description = string.Join(',', errorInfo.Errors.Select(x => x.ErrorMessage).ToList())
            };
        }
    }

    public class ErrorInfo
    {
        public HttpStatusCode errorCode { set; get; }
        public dynamic errors { set; get; }
        public string description { set; get; }
    }
}

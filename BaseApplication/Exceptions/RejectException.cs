using FluentValidation;
using FluentValidation.Results;

namespace BaseApplication.Exceptions
{
    public class RejectException : ValidationException
    {
        public RejectException() : base(ErrorCtr.ErrorBuilder(ErrorCode.Unhandled, "Có lỗi đã xảy ra trong quá trình thực hiện!"))
        {

        }
        public RejectException(ErrorCode code, string message) : base(ErrorCtr.ErrorBuilder(code, message))
        {

        }
        public RejectException(IEnumerable<ValidationFailure> errors) : base(errors)
        {

        }
        public RejectException(string message, IEnumerable<ValidationFailure> errors) : base(message, errors)
        {
        }
    }
}

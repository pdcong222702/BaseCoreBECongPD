using FluentValidation;
using FluentValidation.Results;

namespace BaseApplication.Exceptions
{
    public class NotFoundException : ValidationException
    {
        public NotFoundException() : base(ErrorCtr.ErrorBuilder(ErrorCode.NotFound, "Dữ liệu không có trong hệ thống. Vui lòng kiểm tra lại thông tin!"))
        {

        }
        public NotFoundException(ErrorCode code, string message) : base(ErrorCtr.ErrorBuilder(code, message))
        {

        }
        public NotFoundException(IEnumerable<ValidationFailure> errors) : base(errors)
        {

        }
        public NotFoundException(string message, IEnumerable<ValidationFailure> errors) : base(message, errors)
        {
        }
    }
}

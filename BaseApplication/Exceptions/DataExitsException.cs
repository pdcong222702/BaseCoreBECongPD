using FluentValidation;
using FluentValidation.Results;

namespace BaseApplication.Exceptions
{
    public class DataExitsException : ValidationException
    {
        public DataExitsException() : base(ErrorCtr.ErrorBuilder(ErrorCode.DataExits, "Dữ liệu đã có. Vui lòng kiểm tra lại thông tin"))
        {

        }
        public DataExitsException(ErrorCode code, string message) : base(ErrorCtr.ErrorBuilder(code, message))
        {

        }
        public DataExitsException(IEnumerable<ValidationFailure> errors) : base(errors)
        {

        }
        public DataExitsException(string message, IEnumerable<ValidationFailure> errors) : base(message, errors)
        {
        }
    }
}

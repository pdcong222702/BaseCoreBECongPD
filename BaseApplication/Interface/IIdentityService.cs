using BaseApplication.DTO;

namespace BaseApplication.Interface
{
    public interface IIdentityService
    {
        CurrentUserDTO? CurrentUser { get; }
    }
}

using BaseApplication.DTO;
using BaseApplication.Interface;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace BaseApi.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public IdentityService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public CurrentUserDTO? CurrentUser
        {
            get
            {
                var currentUser = new CurrentUserDTO
                {
                    tai_khoan = "anonymous"
                };

                try
                {
                    var jwt = _httpContextAccessor.HttpContext?.Request.Headers.FirstOrDefault(x => x.Key == "Authorization").Value.ToString().Replace("Bearer ", "");
                    var userDecode = string.IsNullOrEmpty(jwt) ? null : new JwtSecurityTokenHandler().ReadJwtToken(jwt);

                    if(userDecode is not null)
                    {
                        var id = userDecode.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                        currentUser.id = id is not null ? Guid.Parse(id) : null;
                        currentUser.tai_khoan = userDecode.Claims.FirstOrDefault(c => c.Type == "tai_khoan")?.Value;
                        currentUser.ten = userDecode.Claims.FirstOrDefault(c => c.Type == "ten")?.Value;
                    }
                }
                catch
                {
                }

                return currentUser;
            }
        }
    }
}

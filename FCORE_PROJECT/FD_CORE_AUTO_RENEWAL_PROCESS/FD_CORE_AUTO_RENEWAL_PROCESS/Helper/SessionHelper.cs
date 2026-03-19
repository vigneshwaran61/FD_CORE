using Microsoft.AspNetCore.Http;

namespace FD_CORE_AUTO_RENEWAL_PROCESS.Helper
{
    public class SessionHelper
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void getValue(string mykey)
        {
            HttpContext httpContext = _httpContextAccessor.HttpContext;
            byte[] testvalue = httpContext.Session.Get(mykey);
        }
    }
}

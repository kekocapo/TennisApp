namespace TennisApp.UI.Services
{
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.AspNetCore.Authentication.Cookies;
    using Microsoft.AspNetCore.Http;
    using TennisApp.UI.Interfaces;


    public class AccessTokenProvider : IAccessTokenProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccessTokenProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string?> GetAccessToken()
        {
            var context = _httpContextAccessor.HttpContext;

            if (context == null)
                return null;

            // Make sure you're authenticating against the same scheme you used in your login setup
            var authenticateResult = await context.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (!authenticateResult.Succeeded || authenticateResult?.Properties == null)
                return null;

            var accessToken = authenticateResult.Properties.GetTokenValue("access_token");
            return accessToken;
        }
    }

}

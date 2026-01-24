using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace GreenSite.Services.Authentication
{
    public class CustomAuthenticationService
    {
        private ClaimsPrincipal _currentUser = new ClaimsPrincipal(new ClaimsIdentity());

        public ClaimsPrincipal CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                UserChanged?.Invoke(_currentUser);
            }
        }

        public void SetUserSilently(ClaimsPrincipal user)
        {
            _currentUser = user;
        }

        public event Action<ClaimsPrincipal>? UserChanged;
    }


}

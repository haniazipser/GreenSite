
using Microsoft.AspNetCore.Components;
using System.Security.Claims;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
{
    private readonly CustomAuthenticationService _authService;
    private readonly PersistentComponentState _persistentState;
    private readonly PersistingComponentStateSubscription _subscription;

    public CustomAuthenticationStateProvider(
        CustomAuthenticationService authService,
        PersistentComponentState persistentState)
    {
        _authService = authService;
        _persistentState = persistentState;

        _authService.UserChanged += OnUserChanged;

       
        _subscription = persistentState.RegisterOnPersisting(OnPersistingAsync);

        
        if (persistentState.TryTakeFromJson<UserInfo>("AuthenticationState", out var userInfo) &&
            userInfo is not null &&
            userInfo.Claims.Count > 0)
        {
           
            var identity = new ClaimsIdentity(
                userInfo.Claims.Select(c => new Claim(c.Type, c.Value)),
                "CustomAuth");
            var user = new ClaimsPrincipal(identity);

  
            _authService.SetUserSilently(user);
        }
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(_authService.CurrentUser));
    }

    private void OnUserChanged(ClaimsPrincipal newUser)
    {
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(newUser)));
    }

    private Task OnPersistingAsync()
    {
       
        if (_authService.CurrentUser.Identity?.IsAuthenticated == true)
        {
            var userInfo = new UserInfo
            {
                Claims = _authService.CurrentUser.Claims
                    .Select(c => new ClaimInfo { Type = c.Type, Value = c.Value })
                    .ToList()
            };
            _persistentState.PersistAsJson("AuthenticationState", userInfo);
        }
        else
        {
          
            _persistentState.PersistAsJson<UserInfo?>("AuthenticationState", null);
        }
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _subscription.Dispose();
        _authService.UserChanged -= OnUserChanged;
    }

    private class UserInfo
    {
        public List<ClaimInfo> Claims { get; set; } = new();
    }

    private class ClaimInfo
    {
        public string Type { get; set; } = "";
        public string Value { get; set; } = "";
    }
}

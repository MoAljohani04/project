using System.Net.Http.Headers;
using PCStoreBlazor.Models;

namespace PCStoreBlazor
{
    public class UserSession
    {
        private readonly HttpClient _http;

        public UserSession(HttpClient http)
        {
            _http = http;
        }

        public string Token { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public bool IsLoggedIn => Token != null;
        public bool IsAdmin => Role == "Admin";
        public event Action OnChange;

        public void SignIn(LoginResult result)
        {
            Token = result.Token;
            UserId = result.Id;
            Name = result.Name;
            Role = result.Role;
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
            OnChange?.Invoke();
        }

        public void SignOut()
        {
            Token = null;
            UserId = 0;
            Name = null;
            Role = null;
            _http.DefaultRequestHeaders.Authorization = null;
            OnChange?.Invoke();
        }
    }
}

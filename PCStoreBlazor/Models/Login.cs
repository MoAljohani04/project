namespace PCStoreBlazor.Models
{
    public class Login
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginResult
    {
        public string Token { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
    }

    public class BuyRequest
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
    }
}

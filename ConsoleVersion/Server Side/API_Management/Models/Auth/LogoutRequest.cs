namespace API_Management.Models.Auth
{
    public class LogoutRequest
    {
        public string RefreshToken { get; set; }
        public string UserName { get; set; }
        
    }
}

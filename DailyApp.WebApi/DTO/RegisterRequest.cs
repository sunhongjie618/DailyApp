namespace DailyApp.WebApi.DTO
{
    public class RegisterRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string UserPassword { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
    }
}

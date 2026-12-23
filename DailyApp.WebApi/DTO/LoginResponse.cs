namespace DailyApp.WebApi.DTO
{
    public class LoginResponse
    {
        public long UserId { get; set; }
        public string Result { get; set; }

        public string UserEmail { get; set; }
        public string UserName { get; set; }
    }
}

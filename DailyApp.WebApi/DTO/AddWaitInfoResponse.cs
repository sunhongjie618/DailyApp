namespace DailyApp.WebApi.DTO
{
    public class AddWaitInfoResponse
    {
        public int WaitId { get; set; }
        public string Result { get; set; }
        public DateTime CreateTime { get; set; } = DateTime.Now;
    }
}

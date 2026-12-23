namespace DailyApp.WebApi.DTO
{
    public class StatWaitIDTO
    {
        public int TotalCount { get; set; }
        public int FinishCount { get; set; }
        public string FinishPercent { get {
                if (TotalCount == 0)
                {
                    return "0.00%";
                }
                return (FinishCount * 100.00 / TotalCount).ToString("f2") + "%";
            }
        }
    }
}

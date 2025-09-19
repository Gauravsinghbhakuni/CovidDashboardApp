namespace CovidDashboardApp.Models
{
    public class CovidStatsModel
    {
        public string Country { get; set; }
        public long Cases { get; set; }
        public long Recovered { get; set; }
        public long Deaths { get; set; }
        public long TodayCases { get; set; }
        public long TodayDeaths { get; set; }
        public long Active { get; set; }
    }
}

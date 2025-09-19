using System.Web.Mvc;
using System.Net;
using CovidDashboardApp.Models;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;

namespace CovidDashboardApp.Controllers
{
    public class CovidController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetGlobalStats()
        {
            string url = "https://disease.sh/v3/covid-19/all";
            using (WebClient wc = new WebClient())
            {
                var json = wc.DownloadString(url);
                var data = JObject.Parse(json);
                var stats = new CovidStatsModel
                {
                    Cases = long.Parse(data["cases"].ToString()),
                    Recovered = long.Parse(data["recovered"].ToString()),
                    Deaths = long.Parse(data["deaths"].ToString()),
                    TodayCases = long.Parse(data["todayCases"].ToString()),
                    TodayDeaths = long.Parse(data["todayDeaths"].ToString()),
                    Active = long.Parse(data["active"].ToString())
                };
                return Json(stats, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetCountryStats(string country)
        {
            string url = $"https://disease.sh/v3/covid-19/countries/{country}";
            using (WebClient wc = new WebClient())
            {
                try
                {
                    var json = wc.DownloadString(url);
                    var data = JObject.Parse(json);
                    var stats = new CovidStatsModel
                    {
                        Country = data["country"].ToString(),
                        Cases = long.Parse(data["cases"].ToString()),
                        Recovered = long.Parse(data["recovered"].ToString()),
                        Deaths = long.Parse(data["deaths"].ToString()),
                        TodayCases = long.Parse(data["todayCases"].ToString()),
                        TodayDeaths = long.Parse(data["todayDeaths"].ToString()),
                        Active = long.Parse(data["active"].ToString())
                    };
                    return Json(stats, JsonRequestBehavior.AllowGet);
                }
                catch
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public JsonResult GetCountryTrend(string country)
        {
            string url = $"https://disease.sh/v3/covid-19/historical/{country}?lastdays=30";
            using (WebClient wc = new WebClient())
            {
                try
                {
                    var json = wc.DownloadString(url);
                    var data = JObject.Parse(json)["timeline"];

                    var dates = data["cases"].ToObject<Dictionary<string, long>>().Keys.ToArray();
                    var cases = data["cases"].ToObject<Dictionary<string, long>>().Values.ToArray();
                    var deaths = data["deaths"].ToObject<Dictionary<string, long>>().Values.ToArray();
                    var recovered = data["recovered"].ToObject<Dictionary<string, long>>().Values.ToArray();

                    return Json(new { dates, cases, deaths, recovered }, JsonRequestBehavior.AllowGet);
                }
                catch
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
            }
        }
    }
}

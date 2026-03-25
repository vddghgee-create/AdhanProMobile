namespace AdhanProMobile.Models;

public class PrayerTimes
{
    public DateTime Fajr { get; set; }
    public DateTime Sunrise { get; set; }
    public DateTime Dhuhr { get; set; }
    public DateTime Asr { get; set; }
    public DateTime Maghrib { get; set; }
    public DateTime Isha { get; set; }

    public Dictionary<string, DateTime> GetAllTimes()
    {
        return new Dictionary<string, DateTime>
        {
            ["الفجر"] = Fajr,
            ["الشروق"] = Sunrise,
            ["الظهر"] = Dhuhr,
            ["العصر"] = Asr,
            ["المغرب"] = Maghrib,
            ["العشاء"] = Isha
        };
    }
}
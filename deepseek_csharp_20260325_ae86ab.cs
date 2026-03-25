using AdhanProMobile.Models;

namespace AdhanProMobile.Services;

public class PrayerTimeCalculator
{
    private readonly Settings _settings;

    public PrayerTimeCalculator(Settings settings)
    {
        _settings = settings;
    }

    public PrayerTimes GetTodayTimes()
    {
        return GetTimes(DateTime.Today);
    }

    public PrayerTimes GetTimes(DateTime date)
    {
        var times = new PrayerTimes();

        double latitude = _settings.Latitude;
        double longitude = _settings.Longitude;
        int timezone = _settings.Timezone;

        double julianDate = GetJulianDate(date);
        double solarNoon = GetSolarNoon(longitude, timezone);

        double fajrAngle = GetFajrAngle();
        double ishaAngle = GetIshaAngle();

        times.Fajr = CalculatePrayerTime(date, solarNoon, fajrAngle, true);
        times.Sunrise = CalculateSunrise(date, solarNoon);
        times.Dhuhr = CalculateDhuhr(date, solarNoon);
        times.Asr = CalculateAsr(date, solarNoon, latitude);
        times.Maghrib = CalculateMaghrib(date, solarNoon);
        times.Isha = CalculatePrayerTime(date, solarNoon, ishaAngle, false);

        times.Fajr = times.Fajr.AddMinutes(_settings.FajrCorrection);
        times.Dhuhr = times.Dhuhr.AddMinutes(_settings.DhuhrCorrection);
        times.Asr = times.Asr.AddMinutes(_settings.AsrCorrection);
        times.Maghrib = times.Maghrib.AddMinutes(_settings.MaghribCorrection);
        times.Isha = times.Isha.AddMinutes(_settings.IshaCorrection);

        return times;
    }

    private double GetJulianDate(DateTime date)
    {
        return (date - new DateTime(2000, 1, 1)).TotalDays + 2451545.0;
    }

    private double GetSolarNoon(double longitude, int timezone)
    {
        return 12.0 + (timezone - longitude / 15.0);
    }

    private DateTime CalculatePrayerTime(DateTime date, double solarNoon, double angle, bool isMorning)
    {
        double t = solarNoon;
        if (isMorning)
            t -= GetTimeAngle(angle) / 60.0;
        else
            t += GetTimeAngle(angle) / 60.0;

        int hour = (int)t;
        int minute = (int)((t - hour) * 60);
        return new DateTime(date.Year, date.Month, date.Day, hour, minute, 0);
    }

    private double GetTimeAngle(double angle) => angle / 15.0;

    private DateTime CalculateSunrise(DateTime date, double solarNoon)
    {
        return CalculatePrayerTime(date, solarNoon, GetSunriseAngle(), true);
    }

    private DateTime CalculateDhuhr(DateTime date, double solarNoon)
    {
        int hour = (int)solarNoon;
        int minute = (int)((solarNoon - hour) * 60);
        return new DateTime(date.Year, date.Month, date.Day, hour, minute, 0);
    }

    private DateTime CalculateAsr(DateTime date, double solarNoon, double latitude)
    {
        double shadowLength = 1.0;
        double asrAngle = Math.Atan(1.0 / (shadowLength + Math.Tan(Math.Abs(latitude) * Math.PI / 180.0))) * 180.0 / Math.PI;
        return CalculatePrayerTime(date, solarNoon, asrAngle, false);
    }

    private DateTime CalculateMaghrib(DateTime date, double solarNoon)
    {
        return CalculatePrayerTime(date, solarNoon, GetSunsetAngle(), false);
    }

    private double GetFajrAngle()
    {
        return _settings.CalculationMethod switch
        {
            CalculationMethod.UmmAlQura => 18.5,
            CalculationMethod.Egyptian => 19.5,
            CalculationMethod.MuslimWorldLeague => 18.0,
            _ => 18.0
        };
    }

    private double GetIshaAngle()
    {
        return _settings.CalculationMethod switch
        {
            CalculationMethod.UmmAlQura => 90,
            CalculationMethod.Egyptian => 17.5,
            CalculationMethod.MuslimWorldLeague => 17.0,
            _ => 18.0
        };
    }

    private double GetSunriseAngle() => 0.8333;
    private double GetSunsetAngle() => 0.8333;
}
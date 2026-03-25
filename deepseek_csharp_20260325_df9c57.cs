using AdhanProMobile.Models;
using System.Timers;

namespace AdhanProMobile.Services;

public class BackgroundPrayerService : IDisposable
{
    private readonly PrayerTimeCalculator _calculator;
    private readonly AudioPlayer _audioPlayer;
    private readonly Settings _settings;
    private Timer? _timer;
    private DateTime _nextPrayerTime;
    private DateTime _nextIqamahTime;
    private bool _isPlaying;

    public event EventHandler<PrayerEventArgs>? PrayerStarted;

    public BackgroundPrayerService(Settings settings)
    {
        _settings = settings;
        _calculator = new PrayerTimeCalculator(settings);
        _audioPlayer = new AudioPlayer();
        UpdateNextPrayerTimes();
        StartTimer();
    }

    private void StartTimer()
    {
        _timer = new Timer(1000);
        _timer.Elapsed += CheckPrayerTime;
        _timer.Start();
    }

    private void CheckPrayerTime(object? sender, ElapsedEventArgs e)
    {
        var now = DateTime.Now;
        if (!_isPlaying && now >= _nextPrayerTime && now <= _nextPrayerTime.AddSeconds(3))
        {
            PlayAdhan();
        }

        if (!_isPlaying && now >= _nextIqamahTime && now <= _nextIqamahTime.AddSeconds(3))
        {
            PlayIqamah();
        }
    }

    private async void PlayAdhan()
    {
        _isPlaying = true;
        string prayerName = GetCurrentPrayerName();
        await _audioPlayer.PlayAsync("adhan_default.mp3"); // يمكن تخصيص الملف حسب الصلاة
        PrayerStarted?.Invoke(this, new PrayerEventArgs(prayerName, "أذان"));
        _nextIqamahTime = _nextPrayerTime.AddMinutes(_settings.IqamahDelay);

        // انتظار انتهاء الأذان قبل السماح بتشغيل آخر
        await Task.Delay(TimeSpan.FromSeconds(_settings.AdhanDuration));
        _isPlaying = false;
    }

    private async void PlayIqamah()
    {
        await _audioPlayer.PlayAsync("iqamah_default.mp3");
        PrayerStarted?.Invoke(this, new PrayerEventArgs(GetCurrentPrayerName(), "إقامة"));
    }

    private string GetCurrentPrayerName()
    {
        var times = _calculator.GetTodayTimes();
        if (_nextPrayerTime.TimeOfDay == times.Fajr.TimeOfDay) return "الفجر";
        if (_nextPrayerTime.TimeOfDay == times.Dhuhr.TimeOfDay) return "الظهر";
        if (_nextPrayerTime.TimeOfDay == times.Asr.TimeOfDay) return "العصر";
        if (_nextPrayerTime.TimeOfDay == times.Maghrib.TimeOfDay) return "المغرب";
        if (_nextPrayerTime.TimeOfDay == times.Isha.TimeOfDay) return "العشاء";
        return "الصلاة";
    }

    private void UpdateNextPrayerTimes()
    {
        var times = _calculator.GetTodayTimes();
        var now = DateTime.Now;

        if (now.TimeOfDay < times.Fajr.TimeOfDay)
            _nextPrayerTime = times.Fajr;
        else if (now.TimeOfDay < times.Dhuhr.TimeOfDay)
            _nextPrayerTime = times.Dhuhr;
        else if (now.TimeOfDay < times.Asr.TimeOfDay)
            _nextPrayerTime = times.Asr;
        else if (now.TimeOfDay < times.Maghrib.TimeOfDay)
            _nextPrayerTime = times.Maghrib;
        else if (now.TimeOfDay < times.Isha.TimeOfDay)
            _nextPrayerTime = times.Isha;
        else
            _nextPrayerTime = times.Fajr.AddDays(1);

        _nextIqamahTime = _nextPrayerTime.AddMinutes(_settings.IqamahDelay);
    }

    public void Refresh()
    {
        UpdateNextPrayerTimes();
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _audioPlayer?.Dispose();
    }
}

public class PrayerEventArgs : EventArgs
{
    public string PrayerName { get; }
    public string PrayerType { get; }
    public PrayerEventArgs(string prayerName, string prayerType)
    {
        PrayerName = prayerName;
        PrayerType = prayerType;
    }
}
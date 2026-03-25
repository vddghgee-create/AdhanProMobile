using AdhanProMobile.Models;
using AdhanProMobile.Services;
using Microsoft.Maui.Controls;
using System.Timers;

namespace AdhanProMobile;

public partial class MainPage : ContentPage
{
    private Settings _settings;
    private PrayerTimeCalculator _calculator;
    private AudioPlayer _audioPlayer;
    private BackgroundPrayerService? _backgroundService;
    private Timer? _uiTimer;

    public MainPage()
    {
        InitializeComponent();
        LoadSettings();
        StartUITimer();
        UpdatePrayerTimes();
        StartBackgroundService();
    }

    private void LoadSettings()
    {
        _settings = Settings.Load();
        _calculator = new PrayerTimeCalculator(_settings);
        _audioPlayer = new AudioPlayer();
    }

    private void StartBackgroundService()
    {
        _backgroundService = new BackgroundPrayerService(_settings);
        _backgroundService.PrayerStarted += OnPrayerStarted;
    }

    private void StartUITimer()
    {
        _uiTimer = new Timer(1000);
        _uiTimer.Elapsed += OnUITick;
        _uiTimer.Start();
    }

    private void OnUITick(object? sender, ElapsedEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            LblCurrentTime.Text = DateTime.Now.ToString("HH:mm:ss");
            UpdateNextPrayerInfo();
        });
    }

    private void UpdateNextPrayerInfo()
    {
        var times = _calculator.GetTodayTimes();
        var now = DateTime.Now;
        DateTime nextTime = DateTime.MaxValue;
        string nextName = "";

        foreach (var prayer in times.GetAllTimes())
        {
            if (prayer.Value > now && prayer.Value < nextTime)
            {
                nextTime = prayer.Value;
                nextName = prayer.Key;
            }
        }

        if (nextTime != DateTime.MaxValue)
        {
            LblNextPrayer.Text = nextName;
            var remaining = nextTime - now;
            LblTimeRemaining.Text = $"{remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";
        }
        else
        {
            LblNextPrayer.Text = "لا توجد صلوات اليوم";
            LblTimeRemaining.Text = "00:00:00";
        }
    }

    private void UpdatePrayerTimes()
    {
        var times = _calculator.GetTodayTimes();
        var prayers = times.GetAllTimes();
        var items = new List<PrayerTimeItem>();
        foreach (var p in prayers)
        {
            items.Add(new PrayerTimeItem { Name = p.Key, Time = p.Value.ToString("HH:mm") });
        }
        PrayerTimesList.ItemsSource = items;
    }

    private async void OnTestAdhanClicked(object? sender, EventArgs e)
    {
        await _audioPlayer.PlayAsync("adhan_default.mp3");
    }

    private async void OnSettingsClicked(object? sender, EventArgs e)
    {
        // يمكن إنشاء صفحة إعدادات منفصلة
        await DisplayAlert("الإعدادات", "سيتم إضافتها لاحقاً", "حسناً");
    }

    private void OnPrayerStarted(object? sender, PrayerEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await DisplayAlert(e.PrayerType, $"تم تشغيل {e.PrayerType} صلاة {e.PrayerName}", "حسناً");
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _uiTimer?.Dispose();
        _backgroundService?.Dispose();
        _audioPlayer?.Dispose();
    }
}

public class PrayerTimeItem
{
    public string Name { get; set; } = "";
    public string Time { get; set; } = "";
}
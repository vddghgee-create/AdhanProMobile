using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using AdhanProMobile.Services;
using AdhanProMobile.Models;

namespace AdhanProMobile;

[Service]
public class AdhanBackgroundService : Service
{
    private const int NOTIFICATION_ID = 1001;
    private const string CHANNEL_ID = "adhan_channel";
    private BackgroundPrayerService? _prayerService;
    private Settings _settings = null!;

    public override void OnCreate()
    {
        base.OnCreate();
        _settings = Settings.Load();
        CreateNotificationChannel();
        StartForeground(NOTIFICATION_ID, CreateNotification());
        _prayerService = new BackgroundPrayerService(_settings);
    }

    private void CreateNotificationChannel()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channel = new NotificationChannel(CHANNEL_ID, "خدمة الأذان", NotificationImportance.Low);
            var manager = GetSystemService(NotificationService) as NotificationManager;
            manager?.CreateNotificationChannel(channel);
        }
    }

    private Notification CreateNotification()
    {
        var intent = new Intent(this, typeof(MainActivity));
        var pendingIntent = PendingIntent.GetActivity(this, 0, intent, PendingIntentFlags.Immutable);
        return new NotificationCompat.Builder(this, CHANNEL_ID)
            .SetContentTitle("نظام الأذان")
            .SetContentText("يعمل في الخلفية...")
            .SetSmallIcon(Resource.Drawable.appicon)
            .SetContentIntent(pendingIntent)
            .SetOngoing(true)
            .Build();
    }

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        return StartCommandResult.Sticky;
    }

    public override IBinder? OnBind(Intent? intent) => null;

    public override void OnDestroy()
    {
        _prayerService?.Dispose();
        base.OnDestroy();
    }
}
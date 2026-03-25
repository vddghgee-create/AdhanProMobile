using Android.Media;
using Microsoft.Maui.Storage;

namespace AdhanProMobile.Services;

public class AudioPlayer : IDisposable
{
    private MediaPlayer? _mediaPlayer;
    private bool _isPlaying;

    public bool IsPlaying => _isPlaying;

    public async Task PlayAsync(string fileName)
    {
        try
        {
            Stop();

            // ملفات الصوت توضع في Resources/Raw/ مع Build Action = MauiAsset
            using var stream = await FileSystem.OpenAppPackageFileAsync($"Resources/Raw/{fileName}");
            _mediaPlayer = new MediaPlayer();
            await _mediaPlayer.SetDataSourceAsync(stream);
            _mediaPlayer.Prepare();
            _mediaPlayer.Start();
            _isPlaying = true;

            _mediaPlayer.Completion += (s, e) =>
            {
                _isPlaying = false;
                _mediaPlayer?.Dispose();
                _mediaPlayer = null;
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطأ في تشغيل الصوت: {ex.Message}");
        }
    }

    public void Stop()
    {
        _mediaPlayer?.Stop();
        _mediaPlayer?.Dispose();
        _mediaPlayer = null;
        _isPlaying = false;
    }

    public void Dispose()
    {
        Stop();
    }
}
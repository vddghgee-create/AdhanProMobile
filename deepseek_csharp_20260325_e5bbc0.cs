using System.Text.Json;

namespace AdhanProMobile.Models;

public class Settings
{
    public string City { get; set; } = "مكة المكرمة";
    public double Latitude { get; set; } = 21.4225;
    public double Longitude { get; set; } = 39.8262;
    public int Timezone { get; set; } = 3;
    public CalculationMethod CalculationMethod { get; set; } = CalculationMethod.UmmAlQura;
    public int IqamahDelay { get; set; } = 15;
    public int AdhanDuration { get; set; } = 180;
    public float Volume { get; set; } = 0.8f;
    public bool ShowNotifications { get; set; } = true;

    public int FajrCorrection { get; set; } = 0;
    public int DhuhrCorrection { get; set; } = 0;
    public int AsrCorrection { get; set; } = 0;
    public int MaghribCorrection { get; set; } = 0;
    public int IshaCorrection { get; set; } = 0;

    private static string SettingsPath => Path.Combine(FileSystem.AppDataDirectory, "settings.json");

    public static Settings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
            }
        }
        catch { }
        return new Settings();
    }

    public void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch { }
    }
}

public enum CalculationMethod
{
    UmmAlQura,
    Egyptian,
    MuslimWorldLeague,
    Custom
}
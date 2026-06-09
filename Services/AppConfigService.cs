using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ResonanceVault.Services;

public class AppConfig
{
    public HashSet<string> FavoritePaths { get; set; } = new HashSet<string>();
    public HashSet<string> ScannedDirectories { get; set; } = new HashSet<string>();
}

public class AppConfigService
{
    private readonly string _configFilePath = "appconfig.json";

    public void SaveConfig(AppConfig config)
    {
        var json = JsonSerializer.Serialize(config);
        File.WriteAllText(_configFilePath, json);
    }

    public AppConfig LoadConfig()
    {
        if (!File.Exists(_configFilePath))
        {
            return new AppConfig();
        }

        var json = File.ReadAllText(_configFilePath);
        var loadedConfig = JsonSerializer.Deserialize<AppConfig>(json);

        return loadedConfig ?? new AppConfig();
    }
}
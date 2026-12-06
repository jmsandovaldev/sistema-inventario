using System.IO;
using System.Text.Json;

namespace VentasSiul.Escritorio.Helpers
{
    public static class AppSettings
    {
        private static string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "VentasSiul",
            "settings.json"
        );

        public static void Save(string token, string usuario)
        {
            var settings = new { Token = token, Usuario = usuario };
            var json = JsonSerializer.Serialize(settings);

            var directory = Path.GetDirectoryName(SettingsPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(SettingsPath, json);
        }

        public static (string Token, string Usuario) Load()
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var settings = JsonSerializer.Deserialize<SettingsData>(json);
                return (settings?.Token ?? "", settings?.Usuario ?? "");
            }
            return ("", "");
        }

        private class SettingsData
        {
            public string Token { get; set; } = "";
            public string Usuario { get; set; } = "";
        }
    }
}
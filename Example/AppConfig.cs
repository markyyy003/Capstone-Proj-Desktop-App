using System;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Example.Forms
{
    public class AppConfig
    {
        public string Password { get; set; } = "";

        public static AppConfig LoadConfig(string filePath = "config.json")
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    return JsonSerializer.Deserialize<AppConfig>(json);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading config: {ex.Message}", "Error");
            }

            return new AppConfig(); // Return empty config if file doesn't exist or error
        }

        public static void SaveConfig(AppConfig config, string filePath = "config.json")
        {
            try
            {
                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving config: {ex.Message}", "Error");
            }
        }
    }
}
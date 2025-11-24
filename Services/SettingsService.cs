using InspireToStart.Models;
using System;
using System.IO;
using System.Text.Json;

namespace InspireToStart.Services
{
    public class SettingsService
    {
        private readonly string SettingsFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");
        public AppSettings CurrentSettings { get; private set; }

        public SettingsService()
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            if (File.Exists(SettingsFileName))
            {
                try
                {
                    string json = File.ReadAllText(SettingsFileName);
                    CurrentSettings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
                catch
                {
                    CurrentSettings = new AppSettings();
                }
            }
            else
            {
                CurrentSettings = new AppSettings();
                SaveSettings();
            }
        }

        public void SaveSettings()
        {
            try
            {
                string json = JsonSerializer.Serialize(CurrentSettings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SettingsFileName, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        public bool ValidatePasscode(string input)
        {
            return input == CurrentSettings.TeacherPasscode;
        }

        public void UpdatePasscode(string newPasscode)
        {
            CurrentSettings.TeacherPasscode = newPasscode;
            SaveSettings();
        }

        public void SetLockScreenEnabled(bool enabled)
        {
            CurrentSettings.IsLockScreenEnabled = enabled;
            SaveSettings();
        }
    }
}

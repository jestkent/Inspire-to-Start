using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.Reflection;

namespace InspireToStart.Services
{
    public class StartupService
    {
        private const string AppName = "InspireToStart";
        private const string RunKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        public bool IsStartupEnabled()
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false);
                return key?.GetValue(AppName) != null;
            }
            catch
            {
                return false;
            }
        }

        public void SetStartup(bool enable)
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
                if (key == null) return;

                if (enable)
                {
                    string? exePath = Process.GetCurrentProcess().MainModule?.FileName;
                    // If running as a dll (dotnet run), this might be the dotnet.exe. 
                    // In a published single-file app, it should be the exe.
                    // For development, we might want to point to the exe in bin/Debug...
                    // But usually Process.GetCurrentProcess().MainModule.FileName gives the executable path.
                    
                    if (!string.IsNullOrEmpty(exePath))
                    {
                         // Ensure we are pointing to the .exe, specifically for the published app.
                         // If debugging, this might be tricky, but for the final app it works.
                         if (exePath.EndsWith(".dll"))
                         {
                             exePath = exePath.Replace(".dll", ".exe");
                         }
                         
                        key.SetValue(AppName, $"\"{exePath}\"");
                    }
                }
                else
                {
                    key.DeleteValue(AppName, false);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting startup registry: {ex.Message}");
            }
        }
    }
}

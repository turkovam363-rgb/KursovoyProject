using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using Курсовой_проект.Models;

namespace Курсовой_проект.Services
{
    public static class SettingsService
    {
        private static readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

        public static GameSettings Current { get; private set; } = new GameSettings();

        public static void Load()
        {
            if (!File.Exists(_filePath)) return;

            try
            {
                string json = File.ReadAllText(_filePath);
                Current = JsonSerializer.Deserialize<GameSettings>(json) ?? new GameSettings();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка загрузки настроек: {ex.Message}");
                Current = new GameSettings();
            }
        }

        public static void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка сохранения настроек: {ex.Message}");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Data.Sqlite;
using Курсовой_проект.Models;

namespace Курсовой_проект.Services
{
    public class SqliteDialogueRepository : IDialogueRepository
    {
        private static string NormalizeAssetPath(string rawPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
            {
                return string.Empty;
            }

            string trimmed = rawPath.Trim().Replace('\\', '/');

            if (trimmed.StartsWith("pack://", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            if (trimmed.StartsWith("/"))
            {
                trimmed = trimmed.TrimStart('/');
            }

            if (!trimmed.StartsWith("изображения и спрайты/", StringComparison.OrdinalIgnoreCase))
            {
                trimmed = $"изображения и спрайты/{trimmed}";
            }

            return $"pack://application:,,,/{trimmed}";
        }

        public List<DialogueStep> GetStoryContent()
        {
            var story = new List<DialogueStep>();
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "бд", "sweetcandies.db");

            if (!File.Exists(dbPath))
            {
                Debug.WriteLine($"База данных не найдена: {dbPath}");
                return story;
            }

            try
            {
                string connectionString = $"Data Source={dbPath}";
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    var command = connection.CreateCommand();
                    command.CommandText = @"
                        SELECT d.Id, c.Name, d.Text, d.BackgroundPath, d.MusicPath, d.SpritePath, d.PortraitPath
                        FROM Dialogues d
                        LEFT JOIN Characters c ON d.CharacterId = c.Id
                        ORDER BY d.Id";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int dbId = reader.IsDBNull(0) ? story.Count + 1 : reader.GetInt32(0);
                            string text = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                            bool isChapter = text.StartsWith("АКТ 1", StringComparison.OrdinalIgnoreCase)
                                || text.StartsWith("АКТ 2", StringComparison.OrdinalIgnoreCase)
                                || text.StartsWith("АКТ II", StringComparison.OrdinalIgnoreCase)
                                || text.StartsWith("АКТ 3", StringComparison.OrdinalIgnoreCase)
                                || text.StartsWith("АКТ III", StringComparison.OrdinalIgnoreCase);

                            string rawBg = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                            string rawMusic = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);
                            string rawSprite = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
                            string rawPortrait = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);

                            story.Add(new DialogueStep
                            {
                                Id = dbId,
                                CharacterName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                Text = text,
                                BackgroundPath = NormalizeAssetPath(rawBg),
                                MusicPath = rawMusic,
                                SpritePath = NormalizeAssetPath(rawSprite),
                                PortraitPath = NormalizeAssetPath(rawPortrait),
                                IsChapterTitle = isChapter
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка чтения сценария из БД: {ex.Message}");
            }

            return story;
        }
    }
}
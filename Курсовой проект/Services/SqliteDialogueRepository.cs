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
                        SELECT c.Name, d.Text, d.BackgroundPath, d.MusicPath, d.SpritePath, d.PortraitPath
                        FROM Dialogues d
                        LEFT JOIN Characters c ON d.CharacterId = c.Id
                        ORDER BY d.Id";

                    using (var reader = command.ExecuteReader())
                    {
                        int idCounter = 1;
                        while (reader.Read())
                        {
                            string text = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                            bool isChapter = text.StartsWith("АКТ 1", StringComparison.OrdinalIgnoreCase);

                            story.Add(new DialogueStep
                            {
                                Id = idCounter++,
                                CharacterName = reader.IsDBNull(0) ? string.Empty : reader.GetString(0),
                                Text = text,
                                BackgroundPath = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                MusicPath = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                SpritePath = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                PortraitPath = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using game_for_final.m2.Shared.Models;

namespace game_for_final.m2.Shared.Services
{
    public class ScoreService
    {
        private readonly string _filePath;

        private readonly List<ScoreEntry> _scores = new();

        public ScoreService(string dataFolder)
        {
            // make the new folder if it wasnt already made
            string servicesFolder = Path.Combine(dataFolder, "Services");
            if (!Directory.Exists(servicesFolder))
                Directory.CreateDirectory(servicesFolder);

            _filePath = Path.Combine(servicesFolder, "scores.json");

            if (!File.Exists(_filePath))
                File.WriteAllText(_filePath, "[]");

            LoadScores();
        }

        // Returns the top 10 scores
        public List<ScoreEntry> TopScores => _scores
            .OrderByDescending(s => s.Score)
            .Take(10)
            .ToList();

        // Finds the scores
        private void LoadScores()
        {
            try
            {
                var json = File.ReadAllText(_filePath);
                var list = JsonSerializer.Deserialize<List<ScoreEntry>>(json);

                if (list != null)
                    _scores.AddRange(list);
            }
            catch
            {
                // ignores error
            }
        }

        // save current score list to disk
        private void SaveScores()
        {
            try
            {
                var json = JsonSerializer.Serialize(
                    _scores,
                    new JsonSerializerOptions { WriteIndented = true }
                );

                File.WriteAllText(_filePath, json);
            }
            catch
            {
                // ignore errors
            }
        }

        // adds the score 
        public void AddScore(string playerName, int score)
        {
            _scores.Add(new ScoreEntry
            {
                PlayerName = playerName,
                Score = score
            });

            SaveScores();
        }

        public string GetRuntimePath() => _filePath;
    }
}



//completely rewritten by hand because it felt weird having code not written by me in my final

//this took longer than it should have
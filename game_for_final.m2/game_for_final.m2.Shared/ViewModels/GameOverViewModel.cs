using System.Collections.Generic;
using System.Linq;
using game_for_final.m2.Shared.Models;
using game_for_final.m2.Shared.Services;

namespace game_for_final.m2.Shared.ViewModels
{
    public class GameOverViewModel
    {
        private readonly GameState _gameState;
        private readonly ScoreService _scoreService;

        // Properties for the page
        public string PlayerName => _gameState?.PlayerName ?? "Unknown";
        public int Score => _gameState?.Score ?? 0;

        public List<ScoreEntry> TopScores => _scoreService?.TopScores ?? new List<ScoreEntry>();

        public GameOverViewModel(GameState gameState, ScoreService scoreService)
        {
            _gameState = gameState;
            _scoreService = scoreService;

            // Add last score to JSON
            if (_gameState != null && _scoreService != null)
                _scoreService.AddScore(_gameState.PlayerName, _gameState.Score);
        }

        // Helper: returns true if the score belongs to the current player
        public bool IsCurrentPlayer(ScoreEntry entry)
        {
            return entry.PlayerName == PlayerName && entry.Score == Score;
        }
    }
}

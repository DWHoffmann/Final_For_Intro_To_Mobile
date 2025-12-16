using game_for_final.m2.Shared.Models;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace game_for_final.m2.Shared.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly GameState _gameState;
        private readonly NavigationManager _nav;
        private readonly Random _random = new Random();

        public int Score
        {
            get => _gameState.Score;
            set
            {
                _gameState.Score = value;
                OnPropertyChanged(nameof(Score));
            }
        }

        public ObservableCollection<Ball> Balls { get; set; } = new();
        public bool BallVisible => Balls.Any();
        public int BallX { get; set; }
        public int BallY { get; set; }

        public string TopColor => _gameState.TopColor;
        public string BottomColor => _gameState.BottomColor;

        private const int BallSize = 50;

        private const int BallDurationMs = 2000;

        private bool _isRunning;

        private int _spawnDelayMs = 1500;

        private const int MinSpawnDelayMs = 300;

        public GameViewModel(GameState gameState, NavigationManager nav)
        {
            _gameState = gameState;
            _nav = nav;
        }

        public async Task StartAsync()
        {
            _isRunning = true;

            while (_isRunning)
            {
                SpawnBall();

                await Task.Delay(_spawnDelayMs);

                _spawnDelayMs = Math.Max(
                    MinSpawnDelayMs,
                    (int)(_spawnDelayMs * 0.9) //this took way to much tuning to make the game not impossible
                );
            }
        }

        private void SpawnBall()
        {
            int width = 800;
            int height = 600;

            BallX = _random.Next(0, Math.Max(1, width - BallSize));
            BallY = _random.Next(0, Math.Max(1, height - BallSize));

            var ball = new Ball { X = BallX, Y = BallY };
            Balls.Add(ball);
            OnPropertyChanged(nameof(BallVisible));

            _ = Task.Run(async () =>
            {
                await Task.Delay(BallDurationMs);

                if (Balls.Contains(ball))
                {
                    _isRunning = false;
                    await Task.Delay(50);
                    _nav.NavigateTo("/gameover"); //oof
                }

                Balls.Remove(ball);
                OnPropertyChanged(nameof(BallVisible));
            });
        }

        public void ClickBall()
        {
            if (!_isRunning) return;

            Score++;
            Balls.Clear();
            OnPropertyChanged(nameof(BallVisible));
        }

        private void OnPropertyChanged(string propName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }

    public class Ball
    {
        public int X { get; set; }
        public int Y { get; set; }
    }
}

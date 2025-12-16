using System;
using System.Collections.Generic;
using System.Text;

namespace game_for_final.m2.Shared.Models
{
    public class GameState
    {
        public string PlayerName { get; set; } = string.Empty;
        public int Score { get; set; } = 0;
        public bool IsRunning { get; set; } = false;
        public string TopColor { get; set; } = "#ff9a9e"; //starting colors
        public string BottomColor { get; set; } = "#fad0c4";
    }
}

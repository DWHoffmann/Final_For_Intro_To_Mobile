using game_for_final.m2.Shared.Models;

namespace game_for_final.m2.Shared.ViewModels
{
    public class StartViewModel : ViewModelBase
    {
        private string _playerName = string.Empty;
        public string PlayerName
        {
            get => _playerName;
            set
            {
                if (SetProperty(ref _playerName, value))
                {
                    // Notify that CanStart changed whenever PlayerName changes
                    OnPropertyChanged(nameof(CanStart));
                }
            }
        }

        public bool CanStart => !string.IsNullOrWhiteSpace(PlayerName);
    }
}

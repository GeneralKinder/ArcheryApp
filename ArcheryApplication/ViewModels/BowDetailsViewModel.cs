using ArcheryApplication.Models;
using ArcheryApplication.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ArcheryApplication.ViewModels
{
    [QueryProperty(nameof(BowId), "BowId")]
    public class BowDetailsViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseServices _db;

        public event PropertyChangedEventHandler PropertyChanged;

        private int _bowId;
        public int BowId
        {
            get => _bowId;
            set
            {
                _bowId = value;
                OnPropertyChanged();
                LoadBow();
            }
        }

        private Bow _bow;
        public Bow Bow
        {
            get => _bow;
            set
            {
                _bow = value;
                OnPropertyChanged();
            }
        }
        public string DescriptionShort
        {
            get
            {
                if (Bow == null || string.IsNullOrWhiteSpace(Bow.Description))
                    return "";

                return IsExpanded ? Bow.Description : GetShortText(Bow.Description);
            }
        }

        private bool _isExpanded = false;
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                _isExpanded = value;
                OnPropertyChanged(nameof(DescriptionShort));
                OnPropertyChanged(nameof(ToggleDescriptionText));
            }
        }

        public string ToggleDescriptionText => IsExpanded ? "Згорнути" : "Читати більше";

        public ICommand ToggleDescriptionCommand { get; }
        public ICommand EditCommand { get; }

        public ICommand DeleteCommand { get; }

        public BowDetailsViewModel()
        {
            _db = new DatabaseServices();

            ToggleDescriptionCommand = new Command(() =>
            {
                IsExpanded = !IsExpanded;
            });

            EditCommand = new Command(() =>
            {
                Shell.Current.GoToAsync($"EditBowPage?BowId={BowId}");
            });

            DeleteCommand = new Command(async () =>
            {
                var confirm = await Shell.Current.DisplayAlert(
                    "Підтвердження",
                    "Видалити цей лук?",
                    "Так",
                    "Ні"
                );
                if (!confirm)
                    return;

                var bowToDelete = Bow;
                _db.DeleteBow(bowToDelete);
                await Shell.Current.GoToAsync("..");
            });
        }

        private void LoadBow()
        {
            Bow = _db.GetBowById(BowId);
            OnPropertyChanged(nameof(DescriptionShort));
            OnPropertyChanged(nameof(Bow));
        }

        private string GetShortText(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            var max = 60;
            return text.Length <= max ? text : text.Substring(0, max) + "...";
        }

        private void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

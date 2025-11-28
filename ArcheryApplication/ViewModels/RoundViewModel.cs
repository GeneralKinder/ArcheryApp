using ArcheryApplication.Models;
using ArcheryApplication.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ArcheryApplication.ViewModels
{
    [QueryProperty(nameof(RoundId), "RoundId")]
    public class RoundViewModel : BaseViewModel
    {
        private readonly DatabaseServices _db;

        private int _roundId;
        public int RoundId
        {
            get => _roundId;
            set
            {
                _roundId = value;
                LoadRound();
            }
        }

        private Round _currentRound;
        public Round CurrentRound
        {
            get => _currentRound;
            set => SetProperty(ref _currentRound, value);
        }

        private ObservableCollection<int?> _shots;
        public ObservableCollection<int?> Shots
        {
            get => _shots;
            set => SetProperty(ref _shots, value);
        }

        private int _selectedShotIndex = 0;
        public int SelectedShotIndex
        {
            get => _selectedShotIndex;
            set => SetProperty(ref _selectedShotIndex, value);
        }

        public ICommand AddScoreCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }

        public RoundViewModel(DatabaseServices db)
        {
            _db = db;
            AddScoreCommand = new Command<string>(AddScore);
            DeleteCommand = new Command(DeleteScore);
            SaveCommand = new Command(async () => await SaveRound());
        }

        private void LoadRound()
        {
            CurrentRound = _db.GetRoundById(RoundId);

            Shots = new ObservableCollection<int?>();

            Shots.Add(CurrentRound.Shot1 == 0 ? null : CurrentRound.Shot1);
            Shots.Add(CurrentRound.Shot2 == 0 ? null : CurrentRound.Shot2);
            Shots.Add(CurrentRound.Shot3 == 0 ? null : CurrentRound.Shot3);

            if (CurrentRound.ArrowsCount == 6)
            {
                Shots.Add(CurrentRound.Shot4 == 0 ? null : CurrentRound.Shot4);
                Shots.Add(CurrentRound.Shot5 == 0 ? null : CurrentRound.Shot5);
                Shots.Add(CurrentRound.Shot6 == 0 ? null : CurrentRound.Shot6);
            }

            SelectedShotIndex = 0;
        }

        private void AddScore(string val)
        {
            if (SelectedShotIndex < 0 || SelectedShotIndex >= Shots.Count)
                return;

            int? score = null;

            if (val == "X")
                score = 10;
            else if (val == "M")
                score = 0;
            else
                score = int.Parse(val);

            Shots[SelectedShotIndex] = score;

            Shots = new ObservableCollection<int?>(Shots);

            if (SelectedShotIndex < Shots.Count - 1 &&
                Shots[SelectedShotIndex + 1] == null)
            {
                SelectedShotIndex++;
            }
        }

        private void DeleteScore()
        {
            if (SelectedShotIndex < 0 || SelectedShotIndex >= Shots.Count)
                return;

            Shots[SelectedShotIndex] = null;

            Shots = new ObservableCollection<int?>(Shots);

            if (SelectedShotIndex > 0)
                SelectedShotIndex--;
        }

        private async Task SaveRound()
        {
            CurrentRound.Shot1 = Shots[0] ?? 0;
            CurrentRound.Shot2 = Shots[1] ?? 0;
            CurrentRound.Shot3 = Shots[2] ?? 0;

            if (Shots.Count == 6)
            {
                CurrentRound.Shot4 = Shots[3] ?? 0;
                CurrentRound.Shot5 = Shots[4] ?? 0;
                CurrentRound.Shot6 = Shots[5] ?? 0;
            }

            CurrentRound.SumScore = Shots.Sum(x => x ?? 0);

            _db.SaveRound(CurrentRound);

            await Shell.Current.GoToAsync("..");
        }
    }
}

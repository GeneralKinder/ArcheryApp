using ArcheryApplication.Models;
using ArcheryApplication.Services;
using ArcheryApplication.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
//using Windows.Graphics.Printing;

namespace ArcheryApplication.ViewModels
{
    [QueryProperty(nameof(TrainingId), "trainingId")]
    public class TrainingDetailsViewModel : BaseViewModel
    {
        private readonly DatabaseServices _db;

        private int _trainingId;
        public int TrainingId
        {
            get => _trainingId;
            set
            {
                _trainingId = value;

                _ = LoadTrainingAsync();
            }
        }

        private Training _training;
        public Training Training
        {
            get => _training;
            set => SetProperty(ref _training, value);
        }

        private ObservableCollection<Round> _rounds;
        public ObservableCollection<Round> Rounds
        {
            get => _rounds;
            set => SetProperty(ref _rounds, value);
        }

        private int _totalScore;
        public int TotalScore
        {
            get => _totalScore;
            set => SetProperty(ref _totalScore, value);
        }

        private int _maxTotalScore;
        public int MaxTotalScore
        {
            get => _maxTotalScore;
            set => SetProperty(ref _maxTotalScore, value);
        }

        public ICommand OpenRoundCommand { get; }

        public ICommand DeleteTrainingCommand { get; }

        public TrainingDetailsViewModel(DatabaseServices db)
        {
            _db = db;
         
            OpenRoundCommand = new Command<Round>(async (round) => await OpenRoundAsync(round));

            DeleteTrainingCommand = new Command(async () =>
            {
                var confirm = await Shell.Current.DisplayAlert(
                    "Підтвердження",
                    "Видалити це тренування?",
                    "Так",
                    "Ні"
                );
                if (!confirm)
                    return;

                var trainingToDelete = Training;
                _db.DeleteTraining(trainingToDelete);
                await Shell.Current.GoToAsync("..");
            });

        }

        public async Task RefreshAsync()
        {
            if (Training != null)
            {
                await LoadRoundsAsync();
            }
        }

        private async Task LoadTrainingAsync()
        {
            var training = _db.GetTrainingById(TrainingId);

            if (training == null) return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Training = training;
                MaxTotalScore = Training.RoundsCount * Training.ShotsPerRound * 10;
            });

            await LoadRoundsAsync();
        }

        private async Task LoadRoundsAsync()
        {
            var roundsList = _db.GetRoundsForTraining(TrainingId);

            int total = 0;
            foreach (var r in roundsList) total += r.SumScore;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Rounds = new ObservableCollection<Round>(roundsList);
                TotalScore = total;
                Training.TotalScore = total;
            });
        }

        private async Task OpenRoundAsync(Round round)
        {
            if (round == null) return;

            await Shell.Current.GoToAsync($"{nameof(RoundPage)}?RoundId={round.Id}");
        }



    }
}

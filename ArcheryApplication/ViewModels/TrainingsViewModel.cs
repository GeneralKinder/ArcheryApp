using ArcheryApplication.Models;
using ArcheryApplication.Services;
using ArcheryApplication.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ArcheryApplication.ViewModels
{
    public class TrainingsViewModel : BaseViewModel
    {
        private readonly DatabaseServices _db;

        public ObservableCollection<Training> Trainings { get; } = new();

        public ICommand LoadDataCommand { get; }
        public ICommand OpenTrainingCommand { get; }
        public ICommand AddTrainingCommand { get; }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private Training _selectedTraining;
        public Training SelectedTraining
        {
            get => _selectedTraining;
            set => SetProperty(ref _selectedTraining, value);
        }

        public TrainingsViewModel(DatabaseServices db)
        {
            _db = db;

            LoadDataCommand = new Command(async () => await LoadTrainingsAsync());

            OpenTrainingCommand = new Command<Training>(async (t) => await OpenTrainingAsync(t));

            AddTrainingCommand = new Command(async () => await AddTrainingAsync());
        }

        public async Task LoadTrainingsAsync()
        {
            if (IsBusy) return; 

            try
            {
                IsBusy = true;

                List<Training> trainingList = await Task.Run(() =>
                {
                    var list = _db.GetTrainings();
                    foreach (var t in list)
                    {
                        var rounds = _db.GetRoundsForTraining(t.Id);
                        t.TotalScore = rounds.Sum(r => r.SumScore);
                        t.MaxTotalScore = t.RoundsCount * t.ShotsPerRound * 10;
                    }
                    return list;
                });

                Trainings.Clear();
                foreach (var t in trainingList)
                {
                    Trainings.Add(t);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
                await Shell.Current.DisplayAlert("Помилка", "Не вдалося завантажити дані", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OpenTrainingAsync(Training training)
        {

            if (training == null) return;

            await Shell.Current.GoToAsync($"{nameof(TrainingDetailsPage)}?trainingId={training.Id}");
        }

        private async Task AddTrainingAsync()
        {
            await Shell.Current.GoToAsync(nameof(CreateTrainingPage));
        }
    }
}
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

        // Колекція для UI
        public ObservableCollection<Training> Trainings { get; } = new();

        // Команди
        public ICommand LoadDataCommand { get; }
        public ICommand OpenTrainingCommand { get; }
        public ICommand AddTrainingCommand { get; }

        // Властивість для індикатора завантаження (ActivityIndicator)
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        // Ми прибираємо логіку з SelectedTraining. Вона тут більше не потрібна для навігації.
        private Training _selectedTraining;
        public Training SelectedTraining
        {
            get => _selectedTraining;
            set => SetProperty(ref _selectedTraining, value);
        }

        public TrainingsViewModel(DatabaseServices db)
        {
            _db = db;

            // Ініціалізуємо команди. Зверни увагу: конструктор тепер легкий і швидкий!
            LoadDataCommand = new Command(async () => await LoadTrainingsAsync());

            // Використовуємо Command<T>, щоб приймати об'єкт при кліку
            OpenTrainingCommand = new Command<Training>(async (t) => await OpenTrainingAsync(t));

            AddTrainingCommand = new Command(async () => await AddTrainingAsync());
        }

        // Метод тепер асинхронний (Task)
        public async Task LoadTrainingsAsync()
        {
            if (IsBusy) return; // Захист від подвійного запуску

            try
            {
                IsBusy = true;

                // Імітація асинхронності, якщо твій _db синхронний.
                // В ідеалі, перепиши _db на використання await _context.Trainings.ToListAsync()
                List<Training> trainingList = await Task.Run(() =>
                {
                    var list = _db.GetTrainings();
                    // Вирішення проблеми N+1:
                    // Краще це робити одним SQL запитом (JOIN), але поки залишимо так, 
                    // загорнувши в Task.Run, щоб не блокувати UI.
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
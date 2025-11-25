using ArcheryApplication.Models;
using ArcheryApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ArcheryApplication.ViewModels
{
    public class CreateTrainingViewModel
    {
        public string Distance { get; set; }

        public string TargetSize { get; set; }

        public string RoundsCount { get; set; }

        public List<int> ShotsOptions { get; } = new() { 3, 6 };

        public int SelectedShotsOption { get; set; }

        private readonly DatabaseServices _db;

        public ICommand CreateTrainingCommand { get; }

        public CreateTrainingViewModel(DatabaseServices db)
        {
            _db= db;

            CreateTrainingCommand = new Command(async () => await CreateTraining());

            
        }

        private async Task CreateTraining()
        {
            if (string.IsNullOrWhiteSpace(Distance))
            {
                await Application.Current.MainPage.DisplayAlert("Помилка","Введість дистанцію","Ок");
                return;
            }

            if (string.IsNullOrWhiteSpace(TargetSize))
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Введість ррозмір мішені", "Ок");
                return;
            }

            if (string.IsNullOrWhiteSpace(RoundsCount))
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Введість кількість серій", "Ок");
                return;
            }

            if (!int.TryParse(TargetSize, out int parsedTargetSize))
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Розмір мішені має бути числом", "Ок");
                return;
            }

            if (!int.TryParse(Distance, out int parsedDistance))
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Дистанція має бути числом", "Ок");
                return;
            }

            if (!int.TryParse(RoundsCount, out int parsedRoundsCount))
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Кількість серій має бути числом", "Ок");
                return;
            }

           if (parsedDistance <= 0)
           {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Дистанція не може бути від'ємна чи рівна 0", "Ок");
                return;
           }

            if (parsedTargetSize <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Розмір мішені не може бути від'ємним чи рівним 0", "Ок");
                return;
            }

            if (parsedRoundsCount <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Кількість серій не може бути від'ємною чи рівна 0", "Ок");
                return;
            }

            if (SelectedShotsOption == 0)
            {
                await Application.Current.MainPage.DisplayAlert("Помилка", "Оберіть кількість стріл у серії (3 або 6).", "Ок");
                return;
            }


            Training newTraining = new Training
            {
                Distance = parsedDistance,
                TargetSize = parsedTargetSize,
                RoundsCount = parsedRoundsCount,
                TotalScore = 0,
                MaxTotalScore = 0,
                ShotsPerRound = SelectedShotsOption

            };

            _db.CreateTraining(newTraining);

            await Shell.Current.GoToAsync($"TrainingDetailsPage?trainingId={newTraining.Id}");



        }
    }
}

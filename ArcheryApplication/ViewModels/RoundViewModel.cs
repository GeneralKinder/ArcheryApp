using ArcheryApplication.Models;
using ArcheryApplication.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        private Round _round;
        public Round CurrentRound 
        {
            get => _round;
            set => SetProperty(ref _round, value);
        }

        private int _currentShotIndex = 1; // Починаємо з першої стріли
        public ICommand AddScoreCommand { get; }
        public ICommand SaveCommand { get; }

        public ICommand DeleteCommand { get; }

        public RoundViewModel(DatabaseServices db)
        { 
            _db = db;

            AddScoreCommand = new Command<string>((scoreStr) =>
            {
                // 1. Перетворюємо текст у число (якщо "M" або "X", треба обробити)
                int score = 0;
                if (scoreStr == "X") score = 10;
                else if (scoreStr == "M") score = 0;
                else int.TryParse(scoreStr, out score);

                // 2. Записуємо у відповідну клітинку
                switch (_currentShotIndex)
                {
                    case 1: CurrentRound.Shot1 = score; break;
                    case 2: CurrentRound.Shot2 = score; break;
                    case 3: CurrentRound.Shot3 = score; break;
                    case 4: CurrentRound.Shot4 = score; break;
                    case 5: CurrentRound.Shot5 = score; break;
                    case 6: CurrentRound.Shot6 = score; break;
                }

                // 3. Оновлюємо UI (повідомляємо, що об'єкт змінився)
                // Це трохи "брудний" хак, але найпростіший для MVP:
                // Ми просто "пересмикуємо" об'єкт, щоб XAML побачив зміни в Shot1..Shot6
                var temp = CurrentRound;
                CurrentRound = null;
                CurrentRound = temp;

                // 4. Переходимо до наступної стріли (якщо не дійшли до ліміту)
                if (_currentShotIndex < CurrentRound.ArrowsCount)
                {
                    _currentShotIndex++;
                }
            });

            SaveCommand = new Command(async () =>
            {
                _db.SaveRound(CurrentRound); // Зберігаємо в БД
                await Shell.Current.GoToAsync(".."); // Повертаємось назад
            });

            DeleteCommand = new Command(() =>
            {
                // Якщо ми ще нічого не ввели (індекс 1) і там 0, то нічого не робимо.
                // Але якщо ми на індексі 2, то треба повернутись на 1 і стерти.

                if (_currentShotIndex > 1)
                {
                    _currentShotIndex--; // Крок назад
                }

                // Очищаємо поточну клітинку (записуємо 0)
                switch (_currentShotIndex)
                {
                    case 1: CurrentRound.Shot1 = 0; break;
                    case 2: CurrentRound.Shot2 = 0; break;
                    case 3: CurrentRound.Shot3 = 0; break;
                    case 4: CurrentRound.Shot4 = 0; break;
                    case 5: CurrentRound.Shot5 = 0; break;
                    case 6: CurrentRound.Shot6 = 0; break;
                }

                // Оновлюємо UI (наш трюк з пересмикуванням)
                var temp = CurrentRound;
                CurrentRound = null;
                CurrentRound = temp;
            });

        }

        private void LoadRound() 
        {
            CurrentRound = _db.GetRoundById(RoundId);
        }

    }
}

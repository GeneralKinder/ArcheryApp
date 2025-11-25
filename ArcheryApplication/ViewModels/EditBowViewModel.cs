using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using ArcheryApplication.Models;
using ArcheryApplication.Services;
using System.Windows.Input;


namespace ArcheryApplication.ViewModels
{
    [QueryProperty(nameof(BowId), "BowId")]
    public class EditBowViewModel : BaseViewModel
    {
        private DatabaseServices _db;
        private int _id;
        private string _name;
        private string _description;
        private string _brand;
        private string _drawWeight;
        private string _braceHeight;
        private string _tiller;
        private string _limbs;
        private string _sight;
        private int _bowId;

        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }
        public string Name 
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }
        public string Brand
        {
            get => _brand;
            set => SetProperty(ref _brand, value);
        }
        public string DrawWeight
        {
            get => _drawWeight;
            set => SetProperty(ref _drawWeight, value);
        }
        public string BraceHeight
        {
            get => _braceHeight;
            set => SetProperty(ref _braceHeight, value);
        }
        public string Tiller
        {
            get => _tiller;
            set => SetProperty(ref _tiller, value);
        }
        public string Limbs
        {
            get => _limbs;
            set => SetProperty(ref _limbs, value);
        }
        public string Sight
        {
            get => _sight;
            set => SetProperty(ref _sight, value);
        }
        public int BowId 
        {
            get 
            {
                return _bowId; 
            }
            set 
            {
                if (SetProperty(ref _bowId, value)) 
                {
                    LoadBow();
                } 
            } 
        }

        public ICommand SaveCommand { get; private set; }

        public EditBowViewModel(DatabaseServices databaseServices)
        {
            _db = databaseServices;
            SaveCommand = new Command(OnSave);
        }
        private void LoadBow() 
        {
            var bow = _db.GetBowById(BowId);
            if (bow == null) 
            {
                return;
            }

            Id = bow.Id;

            Name = bow.Name;
            Description = bow.Description;
            Brand = bow.Brand;
            DrawWeight = bow.DrawWeight;
            BraceHeight = bow.BraceHeight;
            Tiller = bow.Tiller;
            Limbs = bow.Limbs;
            Sight = bow.Sight;

        }

        private async void OnSave() 
        {
            var updateBow = new Bow 
            {
                Id = Id,
                Name = Name,
                Description = Description,
                Brand = Brand,
                DrawWeight = DrawWeight,
                BraceHeight = BraceHeight,
                Tiller = Tiller,
                Limbs = Limbs,
                Sight = Sight
            };

            _db.SaveBow(updateBow);
            await Shell.Current.DisplayAlert("Готово", "Зміни збережені", "Ок");
            await Shell.Current.GoToAsync("..");

        }
    }
}

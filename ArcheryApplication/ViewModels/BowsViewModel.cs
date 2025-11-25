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

namespace ArcheryApplication.ViewModels
{
    public class BowsViewModel : BaseViewModel
    {
        private ObservableCollection<Bow> _bows;
        private DatabaseServices _db;
        public ICommand EditBowCommand { get; private set; }
        public ICommand MakeCurrentBowCommand { get; private set; }
        public ICommand OpenDetailsCommand { get; }
        public ICommand AddBowCommand { get; }


        public ObservableCollection<Bow> Bows{ 
            get 
            { 
                return _bows;
            }
            set
            {
                SetProperty(ref _bows, value);
            }
        }

        public BowsViewModel(DatabaseServices databaseServices, EditBowPage editPage)
        {
            _db = databaseServices;
            Bows = new ObservableCollection<Bow>();
            LoadBows();
            EditBowCommand = new Command<Bow>(OnEditBow);
            
            OpenDetailsCommand = new Command<int>(async (bowId) =>
            {
                await Shell.Current.GoToAsync($"BowDetailsPage?BowId={bowId}");
            });
            AddBowCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("EditBowPage");
            });

            MakeCurrentBowCommand = new Command<Bow>(OnMakeCurrentBow);


        }
        private void LoadBows()
        {
            Bows.Clear();
            var bowsFromDb = _db.GetBows();
            foreach(var bow in bowsFromDb)
            {
                Bows.Add(bow); 
            }
        }

        private async void OnEditBow(Bow selectedBow)
        {
            if(selectedBow == null)
            {
                return;
            }
            await Shell.Current.GoToAsync($"{nameof(EditBowPage)}?BowId={selectedBow.Id}");
        }

        public void Refresh()
        {
            LoadBows();
        }

        private void OnMakeCurrentBow(Bow Bow)
        {
            _db.SetCurrentBow(Bow);
            LoadBows();
        }
    }
}

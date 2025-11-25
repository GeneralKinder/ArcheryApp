using ArcheryApplication.Models;
//using CloudKit;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
//using Windows.ApplicationModel.VoiceCommands;

namespace ArcheryApplication.Services
{
    public class DatabaseServices
    {
        private SQLiteConnection _connection;
        public DatabaseServices() 
        {
            // назва бази даних
            string dbName = "newArchery.db";

            //шлях до файлу де буде зберігатись база даних
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, dbName);

            // створення бази даних
            _connection = new SQLiteConnection(dbPath);

        }

        public void Init()
        {
            _connection.CreateTable<Bow>();
            _connection.CreateTable<Training>();
            _connection.CreateTable<Round>();

            var colums = _connection.GetTableInfo("Bow");
            if (!colums.Any(c => c.Name == "IsCurrent")) 
            {
                _connection.Execute("ALTER TABLE Bow ADD COLUMN IsCurrent INTEGER NOT NULL DEFAULT 0");
            }
        }

        // BOW
        public List<Bow> GetBows() => _connection.Table<Bow>().ToList();
        public Bow GetBowById(int id) => _connection.Get<Bow>(id);
        public int SaveBow(Bow bow) => bow.Id == 0 ? _connection.Insert(bow) : _connection.Update(bow);
        public int DeleteBow(Bow bow) => _connection.Delete(bow);


        public bool SetCurrentBow(Bow bow)
        {
            int bowid = bow.Id;
            List<Bow> allBows = GetBows();
            for(int i = 0; i < allBows.Count; i++)
            {
                if (allBows[i].IsCurrent)
                {
                    allBows[i].IsCurrent = false;
                    SaveBow(allBows[i]);
                }
            }
            bow.IsCurrent = true;
            SaveBow(bow);
            return true;
        }

        // TRAINING

        public List<Training> GetTrainings() => _connection.Table<Training>().OrderByDescending(t => t.StartTime).ToList();

        public Training GetTrainingById(int id) => _connection.Get<Training>(id);

        public int SaveTraining(Training training) => _connection.Update(training);

        public void CreateTraining(Training training)
        {
            _connection.Insert(training);

            var rounds = new List<Round>();
            for (int i = 1; i <= training.RoundsCount; i++)
            {
                rounds.Add(new Round
                {
                    TrainingId = training.Id,
                    RoundNumber = i,
                    ArrowsCount = training.ShotsPerRound,
                    SumScore = 0
                });
            }
            _connection.InsertAll(rounds);
        }

        public void DeleteTraining(Training training)
        {
            var rounds = GetRoundsForTraining(training.Id);
            foreach (var round in rounds) _connection.Delete(round);
            _connection.Delete(training);

        }

        // ROUNDS

        public List<Round> GetRoundsForTraining(int trainingId)
        {
            return _connection.Table<Round>()
                              .Where(r => r.TrainingId == trainingId)
                              .OrderBy(r => r.RoundNumber)
                              .ToList();
        }

        public Round GetRoundById(int id) => _connection.Get<Round>(id);

        public int SaveRound(Round round)
        {
            var list = new List<int> { round.Shot1, round.Shot2, round.Shot3 };
            if (round.ArrowsCount > 3)
            {
                list.Add(round.Shot4);
                list.Add(round.Shot5);
                list.Add(round.Shot6);
            }
            round.SumScore = list.Sum();

            return _connection.Update(round);
        }
    }
}

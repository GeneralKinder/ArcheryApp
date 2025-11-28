using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArcheryApplication.Models
{
    [Table ("Rounds")]
    public class Round
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // зовнішній ключ який вказує до якого тренування належить ця серія

        ObservableCollection<int?> Shots;

        [Indexed]
        public int TrainingId { get; set; }

        //порядковий номер серії в тренуванні(1,2,3....)
        public int RoundNumber { get; set; }

        //кількість стріл у серії (зазвичай 3 або 6 за серію)
        public int ArrowsCount { get; set; }

        public int Shot1 { get; set; }
        public int Shot2 { get; set; }
        public int Shot3 { get; set; }
        public int Shot4 { get; set; }
        public int Shot5 { get; set; }
        public int Shot6 { get; set; }
        public int SumScore { get; set; }

        [Ignore]
        public string DisplayScore 
        {
            get
            {
                var shots = new List<int> { Shot1, Shot2, Shot3 };
                if(ArrowsCount > 3)
                {
                    shots.Add(Shot4);
                    shots.Add(Shot5);
                    shots.Add(Shot6);
                }

                string shotsStr = string.Join(", ", shots);
                return $"{shotsStr} | Сума: {SumScore}";

            }
        }

        [Ignore]
        public List<int> ShotList 
        {
            get
            {
                var list = new List<int> { Shot1, Shot2, Shot3 };
                if (ArrowsCount > 3) { list.Add(Shot4); list.Add(Shot5); list.Add(Shot6); }
                return list;
            }
        }


    }
}

using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArcheryApplication.Models
{
    [Table ("Trainings")]

    public class Training
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int Distance { get; set; }
        public int TargetSize { get; set; }
        public int RoundsCount { get; set; } // номер серії
        public int ShotsPerRound { get; set; }
        public DateTime StartTime { get; set; } = DateTime.Now; //дата та час початку тренування
       public DateTime? EndTime { get; set; } // дата та час завершення тренування
        public string Notes { get; set; } // нотатки до тренування 

        public int BowId { get; set; } // на майбутнє пов'язувати тренування з певним луком

        [Ignore]
        public int TotalScore { get; set; }

        public int MaxTotalScore { get; set; }



    }
}

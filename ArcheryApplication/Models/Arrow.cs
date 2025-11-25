using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArcheryApplication.Models
{
    [Table("Arrow")]
    public class Arrow
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string? Name { get; set; } = ""; // назва стріли
        public int MaxArrowNumber { get; set; } = 12; // максимальний номер стріли 
        public string? Length { get; set; } = ""; // довжина стріли
        public string? Material { get; set; } = ""; // матеріал стріли 
        public string? Spine { get; set; } = ""; // спайн стріли (міра жорскості)
        public string? Weight { get; set; } = ""; // вага стріли
        public string? TipWeight { get; set; } = ""; // накінечник стріли
        public string? Vanes { get; set; } = ""; // пір'я стріли
        public string? Nock { get; set; } = ""; // хвостовик
        public string? Comment { get; set; } = ""; // примітка (нотатка для стріли)

        public byte[]? Thumbnail { get; set; } // збереження картинки стріли
    }
}

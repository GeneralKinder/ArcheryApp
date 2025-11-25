using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArcheryApplication.Models
{
    [Table("Bow")]
    public class Bow
    {
         [PrimaryKey, AutoIncrement]
         public int Id { get; set; }

         public string? Name { get; set; } = ""; // Назва лука
         public string? Brand { get; set; } = ""; // Виробник
         public string? Size { get; set; } = ""; // Розмір (довжина лука)
         public string? BraceHeight { get; set; } = ""; // База лука
         public string? Tiller { get; set; } = ""; // Тіллер
         public string? Limbs { get; set; } = ""; // Плечі Лука
         public string? Sight { get; set; } = ""; // Приціл
         public string? DrawWeight { get; set; } = ""; // Сила натягу лука
         public string? Stabilizer { get; set; } = ""; // Система стабілізації
         public string? Clicker { get; set; } = ""; // Клікер
         public string? Button { get; set; } = ""; // Плунжер
         public string? String { get; set; } = ""; // Тятива
         public string? NockingPoint { get; set; } = ""; // Гніздо 
         public string? ArrowRest { get; set; } = ""; // Поличка
         public string? RestHorizontalPosition { get; set; } = ""; // Горизонтальне положення полички
         public string? RestVerticalPosition { get; set; } = ""; // Вертикальне положення полички
         public string? RestStiffness { get; set; } = ""; // Жорсткість полички
         public string? Description { get; set; } = ""; // примітка (нотатка для лука)
         public byte[]? Thumbnail { get; set; } // збереження картинки лука

         public bool IsCurrent {  get; set; }
    }
}

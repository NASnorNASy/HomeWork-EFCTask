using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace EFCTask.Models
{
    internal class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public int DurationMinutes { get; set; }
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }
    }
}

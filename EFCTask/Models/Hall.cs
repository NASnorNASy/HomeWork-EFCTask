using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCTask.Models
{
    internal class Hall
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SeatsCount { get; set; }
    }
}

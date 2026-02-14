using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string? Image { get; set; }

        public bool IsAvailable { get; set; } = true;
        public Category Category { get; set; } = null!;

        public int catid { get; set; }



    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Domain.Entities;

namespace Library.Domain
{
    public class Category
    {
        [Key]
        public int catId {  get; set; }
        public string catName { get; set; }
        public string discription { get; set; }
        public int numofBooks { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();



    }
}

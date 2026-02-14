using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Domain
{
    public class Notification
        {
            public int Id { get; set; }
            public int UserId { get; set; }   
            public string Message { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; } = DateTime.Now;
            public bool IsRead { get; set; } = false;
        }
    

}

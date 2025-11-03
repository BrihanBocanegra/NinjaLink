using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ninjaLink_backEnd.Models
{
    public class linkinformation
    {
        public string link { get; set; }
        public string userid { get; set; }
        public string expires { get; set; }
    }
    public class cutlink
    {
        public Guid id { get; set; }
        public string llink { get; set; }
        public string slink { get; set; }
    }
}

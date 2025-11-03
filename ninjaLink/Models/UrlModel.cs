using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ninjaLink.Models
{
    public class UrlModel
    {
        public Guid Id { get; set; }
        public string UrlToRedirect { get; set; }
        public string UrlSubDomain { get; set; }
    }
}

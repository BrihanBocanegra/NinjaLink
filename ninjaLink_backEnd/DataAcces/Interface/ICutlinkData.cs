using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ninjaLink_backEnd.Models;

namespace ninjaLink_backEnd.DataAccess.Interface
{
    public interface ICutlinkData
    {
        cutlink AssingSubDomainUrl(linkinformation linkinformation);

    }
}

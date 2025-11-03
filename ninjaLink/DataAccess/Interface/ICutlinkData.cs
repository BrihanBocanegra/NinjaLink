using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ninjaLink.Models;

namespace ninjaLink.DataAccess.Interface
{
    public interface ICutlinkData
    {
        UrlModel AssingSubDomainUrl(string valUrlToRedirect);
        UrlModel GetUrlToRedirect(string valSubDomainUrl);
    }
}

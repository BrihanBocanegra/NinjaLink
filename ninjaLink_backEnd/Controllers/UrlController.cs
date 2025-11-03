using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ninjaLink_backEnd.Models;
using ninjaLink_backEnd.DataAccess.Interface;
using ninjaLink_backEnd.DataAccess.Implementation;
using ninjaLink_backEnd.Helpers;

namespace ninjaLink_backEnd.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UrlController : Controller
    {
        [HttpPost]
        public IActionResult AssingSubDomainUrl([FromBody]linkinformation valObjectUrl)
        {
            try
            {
                ICutlinkData vUrlData = new CutlinkData();
                Uri vUriResult;
                if (!Utils.ValidHttpURL(valObjectUrl.link, out vUriResult))
                {
                    return Json(new { content = "1", message = "El Formato de Url es incorrecto" });
                }
                cutlink vUrlResponse = vUrlData.AssingSubDomainUrl(valObjectUrl);

                if (vUrlResponse != null)
                {

                    return Json(new { content = "1", message = vUrlResponse });
                }

            }
            catch (Exception vEx)
            {
                return Json(new { content = "1", message = "Error: " + vEx.Message });
            }
            return Json(new { content = "1", message = "No existen dominios disponibles" });
        }
    }
}
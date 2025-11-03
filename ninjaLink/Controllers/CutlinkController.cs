using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ninjaLink.Models;
using ninjaLink.DataAccess.Interface;
using ninjaLink.DataAccess.Implementation;
using ninjaLink.Helpers;
using System.Diagnostics;

namespace ninjaLink.Controllers
{
    public class CutlinkController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AssingSubDomainUrl([FromBody]UrlModel valObjectUrl)
        {
            try
            {
                ICutlinkData vUrlData = new CutlinkData();
                Uri vUriResult;
                if (!Utils.ValidHttpURL(valObjectUrl.UrlToRedirect, out vUriResult))
                {
                    return Json(new { content = "1", message = "El Formato de Url es incorrecto" });
                }
                UrlModel vUrlResponse = vUrlData.AssingSubDomainUrl(vUriResult?.AbsoluteUri);

                if (vUrlResponse != null)
                {

                    return Json(new { content = "1", message = vUrlResponse.UrlSubDomain });
                }

            }
            catch (Exception vEx)
            {
                return Json(new { content = "1", message = "Error: " + vEx.Message });
            }
            return Json(new { content = "1", message = "No existen dominios disponibles" });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using ninjaLink.DataAccess.Interface;
using ninjaLink.Models;
using ninjaLink.Helpers;
using System.Data.SqlClient;

namespace ninjaLink.DataAccess.Implementation
{
    public class CutlinkData : ICutlinkData
    {
        public UrlModel AssingSubDomainUrl(string valUrlToRedirect)
        {
            UrlModel vResult = null;
            DataTable vDatainTable = new DataTable();
            SQLToolsLibrary vSqlTools = new SQLToolsLibrary();
            try
            {
                List<SqlParameter> vParameterList = new List<SqlParameter>();
                vParameterList.Add(new SqlParameter("@UrlToRedirect", valUrlToRedirect));
                vDatainTable = vSqlTools.ExcecuteSelectWithStoreProcedure(vParameterList, "sp_Update_ByUrlToRedirect");
                List<UrlModel> vData = DataTableToList(vDatainTable);
                if (vData != null && vData.Count == 1)
                {
                    vResult = vData.FirstOrDefault();
                }
            }
            catch (Exception vEx)
            {
                string vMessage = vEx.Message;
                vResult = null;
            }
            return vResult;
        }

        public UrlModel GetUrlToRedirect(string valSubDomainUrl)
        {
            UrlModel vResult = null;
            DataTable vDatainTable = new DataTable();
            SQLToolsLibrary vSqlTools = new SQLToolsLibrary();
            try
            {
                List<SqlParameter> vParameterList = new List<SqlParameter>();
                vParameterList.Add(new SqlParameter("@UrlSubDomain", valSubDomainUrl));
                vDatainTable = vSqlTools.ExcecuteSelectWithStoreProcedure(vParameterList, "sp_Select_Url_ByUrlSubDomain");
                List<UrlModel> vData = DataTableToList(vDatainTable);
                if (vData != null && vData.Count == 1)
                {
                    vResult = vData.FirstOrDefault();
                }

            }
            catch (Exception vEx)
            {
                string vMessage = vEx.Message;
                vResult = null;
            }
            return vResult;
        }

        public List<UrlModel> DataTableToList(DataTable table)
        {

            List<UrlModel> vResult = new List<UrlModel>();
            try
            {
                foreach (DataRow row in table.Rows)
                {
                    UrlModel vUser = new UrlModel
                    {
                        Id = Guid.Parse(Convert.ToString(row["STRID"])),
                        UrlSubDomain = Convert.ToString(row["STRURLSUBDOMAIN"]),
                        UrlToRedirect = Convert.ToString(row["STRURLTOREDIRECT"])
                    };
                    vResult.Add(vUser);
                }
            }
            catch (Exception vEx)
            {
                string vMessage = vEx.Message;
                vResult = new List<UrlModel>();
            }
            return vResult;
        }
    }
}

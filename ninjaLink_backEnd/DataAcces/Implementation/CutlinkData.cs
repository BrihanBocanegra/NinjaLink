using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using ninjaLink_backEnd.DataAccess.Interface;
using ninjaLink_backEnd.Models;
using ninjaLink_backEnd.Helpers;
using System.Data.SqlClient;

namespace ninjaLink_backEnd.DataAccess.Implementation
{
    public class CutlinkData : ICutlinkData
    {
        public cutlink AssingSubDomainUrl(linkinformation linkinformation)
        {
            cutlink vResult = null;
            DataTable vDatainTable = new DataTable();
            SQLToolsLibrary vSqlTools = new SQLToolsLibrary();
            try
            {
                List<SqlParameter> vParameterList = new List<SqlParameter>();
                vParameterList.Add(new SqlParameter("@urldestination", linkinformation.link));
                vParameterList.Add(new SqlParameter("@userid", linkinformation.userid));
                vParameterList.Add(new SqlParameter("@expires_on", linkinformation.expires));
                vDatainTable = vSqlTools.ExcecuteSelectWithStoreProcedure(vParameterList, "sp_getCutLink");
                List<cutlink> vData = DataTableToList(vDatainTable);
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

        public List<cutlink> DataTableToList(DataTable table)
        {
            List<cutlink> vResult = new List<cutlink>();
            try
            {
                foreach (DataRow row in table.Rows)
                {
                    cutlink vUser = new cutlink
                    {
                        id = Guid.Parse(Convert.ToString(row["id"])),
                        llink = Convert.ToString(row["link"]),
                        slink = Convert.ToString(row["cutlink"])
                    };
                    vResult.Add(vUser);
                }
            }
            catch (Exception vEx)
            {
                string vMessage = vEx.Message;
                vResult = new List<cutlink>();
            }
            return vResult;
        }
    }
}

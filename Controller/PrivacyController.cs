using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MIS.Controller
{
    public class PrivacyController
    {
        private static clsFunction dbFunction = new clsFunction();
        private static clsAPI dbAPI = new clsAPI();

        // ROLES
        public int RoleID { get; set; }
        public string Description { get; set; }
        public string DateCreated { get; set; }
        public int isActive { get; set; }
        public string privacy_preset { get; set; }

        // USERS

        public static class Roles
        {
            public static List<PrivacyController> getRoleList()
            {
                List<PrivacyController> ParticularRolesList = new List<PrivacyController>();

                dbAPI.ExecuteAPI("GET", "View", "Particular-Roles Roles-List", "", "Advance Detail", "", "ViewAdvanceDetail");

                if (!clsGlobalVariables.isAPIResponseOK || dbAPI.isNoRecordFound())
                {
                    return ParticularRolesList;
                }

                for (int i = 0; i < clsArray.ID.Length; i++)
                {
                    JObject role_info = JObject.Parse(clsArray.detail_info[i]);

                    ParticularRolesList.Add(new PrivacyController
                    {
                        RoleID = int.Parse(clsArray.ID[i]),
                        Description = (string)role_info["Description"],
                        DateCreated = (string)role_info["DateCreated"],

                        isActive = (int)role_info["isActive"],
                        privacy_preset = role_info["privacy_preset"].ToString()
                    });
                }

                return ParticularRolesList;
            }

            public static bool InsertRole(string pDescription, string pPreset)
            {
                string parsedPreset = pPreset.Replace("\"", "\\\"");
                string pSQL = " ('" + pDescription + "', 1, '" + parsedPreset + "') ";

                dbAPI.ExecuteAPI("POST", "Insert", "", "", "Particular-Roles Insert-Role", pSQL, "InsertMaintenanceMaster");

                return clsGlobalVariables.isAPIResponseOK;
            }

            public static bool UpdateRole(int pID, string pDescription, string pPreset)
            {
                string pSearchValue = pID + clsDefines.gPipe + pDescription + clsDefines.gPipe + pPreset;

                dbAPI.ExecuteAPI("PUT", "Update", "Particular-Roles Update-Role", pSearchValue, "", "", "UpdateCollectionDetail");

                return clsGlobalVariables.isAPIResponseOK;
            }

            // RAIDEN: ListView controls
            public static string BuildPreset(ListView lvwPrivacy)
            {
                string[] PresetRights = { "isView", "isAdd", "isUpdate", "isDelete", "isPrint" };
                JArray rRows = new JArray();

                foreach (ListViewItem item in lvwPrivacy.Items)
                {
                    if (!item.Checked)
                    {
                        continue;
                    }

                    JObject row = new JObject { ["PrivacyID"] = int.Parse(item.SubItems[1].Text) };
                    for (int i = 0; i < PresetRights.Length; i++)
                    {
                        bool isGranted = item.SubItems[4 + i].Text == clsFunction.sYes;
                        row[PresetRights[i]] = isGranted ? 1 : 0;
                    }

                    rRows.Add(row);
                }

                return rRows.ToString();
            }

            public static void ApplyPreset(ListView lvwPrivacy, string pPreset)
            {
                string[] PresetRights = { "isView", "isAdd", "isUpdate", "isDelete", "isPrint" };

                if (string.IsNullOrWhiteSpace(pPreset))
                {
                    pPreset = "[]";
                }

                JArray rRows = JArray.Parse(pPreset);

                foreach (ListViewItem item in lvwPrivacy.Items)
                {
                    int privacyID = int.Parse(item.SubItems[1].Text);

                    JToken row = null;
                    foreach (JToken presetRow in rRows)
                    {
                        if ((int)presetRow["PrivacyID"] == privacyID)
                        {
                            row = presetRow;
                            break;
                        }
                    }

                    item.Checked = row != null;

                    for (int i = 0; i < PresetRights.Length; i++)
                    {
                        bool isGranted = row != null && (int)row[PresetRights[i]] == 1;
                        item.SubItems[4 + i].Text = isGranted ? clsFunction.sYes : clsFunction.sNo;
                    }
                }
            }
        }

        public class Users
        {

        }
    }
}

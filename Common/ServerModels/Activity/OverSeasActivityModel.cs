using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class OverSeasActivityTable
    {
        public int MainType { get; private set; }
        public int SubType { get; private set; }
        public DateTime ActivityStart { get; private set; }
        public DateTime ActivityEnd { get; private set; }
        public DateTime TabShowEnd { get; private set; }

        public OverSeasActivityTable(Data data)
        {
            MainType = data.GetInt("MainType");
            SubType = data.GetInt("SubType");

            string activityStart = data.GetString("ActivityStart");
            if (!string.IsNullOrEmpty(activityStart))
            {
                ActivityStart = DateTime.Parse(activityStart);
            }
            string activityEnd = data.GetString("ActivityEnd");
            if (!string.IsNullOrEmpty(activityEnd))
            {
                ActivityEnd = DateTime.Parse(activityEnd);
            }
            string tabShowEnd = data.GetString("TabShowEnd");
            if (!string.IsNullOrEmpty(tabShowEnd))
            {
                TabShowEnd = DateTime.Parse(tabShowEnd);
            }
            //else
            //{
            //    StartTime = DateTime.MinValue;
            //}
        }
    }
}

using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class DrawRatioChangeModel
    {
        public int Id { get; set; }
        public int Type { get; set; }

        public DateTime Begin { get; set; }
        public DateTime End { get; set; }

        public int ChangeId { get; set; }
        public DrawRatioChangeModel(Data data)
        {
            Id = data.ID;
            Type = data.GetInt("Type");
            ChangeId = data.GetInt("ChangeId");

            string beginString = data.GetString("BeginTime");
            if (!string.IsNullOrEmpty(beginString))
            {
                Begin = DateTime.Parse(beginString);
            }
            string endString = data.GetString("EndTime");
            if (!string.IsNullOrEmpty(endString))
            {
                End = DateTime.Parse(endString);
            }
        }


        public bool CheckOpen(DateTime time)
        {
            //有日期，先判断开服日期是否有
            if (Begin == DateTime.MinValue || End == DateTime.MinValue)
            {
                //没有说明是永久
                return true;
            }
            else
            {
                //没有说明是没有特殊
                if (Begin <= time && time <= End)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
    }
}

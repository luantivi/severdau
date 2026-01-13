using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class HeroTitleModel
    {
        /// <summary>
        /// 等级
        /// </summary>
        public int Level { get; set; }
        /// <summary>
        /// 总天赋点
        /// </summary>
        public int TotalTalent { get; set; }
        /// <summary>
        /// 当前等级属性
        /// </summary>
        public Dictionary<int, int> BaseNature = new Dictionary<int, int>();
        /// <summary>
        /// 总属性
        /// </summary>
        public Dictionary<int, int> TotalNature = new Dictionary<int, int>();

        public HeroTitleModel(Data data)
        {
            Level = data.ID;
            TotalTalent = data.GetInt("Talent");

            string natureString = data.GetString("Nature");
            AddNature(natureString);
        }

        private void AddNature(string natureString)
        {
            BaseNature.Clear();
            TotalNature.Clear();
            if (!string.IsNullOrEmpty(natureString))
            {
                string[] natureArray = CommonUtility.StringSplit.GetArray("|", natureString);
                foreach (var natureItem in natureArray)
                {
                    string[] score = CommonUtility.StringSplit.GetArray(":", natureItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    BaseNature[key] = value;
                }
                TotalNature = BaseNature;
            }
        }

        public void AddNature(Dictionary<int, int> nature)
        {
            foreach (var item in nature)
            {
                if (TotalNature.ContainsKey(item.Key))
                {
                    TotalNature[item.Key] += item.Value;
                }
                else
                {
                    TotalNature.Add(item.Key, item.Value);
                }
            }
        }

        public void AddTalent(int talent)
        {
            TotalTalent += talent;
        }
    }
}

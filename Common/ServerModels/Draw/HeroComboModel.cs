using DataProperty;
using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class HeroComboModel
    {
        public int Id { get; set; }
        public int Steps { get; set; }
        public int Group { get; set; }
        public List<int> Member = new List<int>();
        public Dictionary<int, int> NatureRatio = new Dictionary<int, int>();

        public HeroComboModel(Data data)
        {
            Id = data.ID;
            Steps = data.GetInt("Steps");
            Group = data.GetInt("Group");
            string memberString = data.GetString("Member");
            AddMember(memberString);

            string natureRatioString = data.GetString("NatureRatio");
            AddRatio(natureRatioString);
        }

        private void AddMember(string memberString)
        {
            Member.Clear();
            if (!string.IsNullOrEmpty(memberString))
            {
                string[] memberArray = CommonUtility.StringSplit.GetArray("|", memberString);
                foreach (var memberItem in memberArray)
                {
                    int heroId = int.Parse(memberItem);
                    Member.Add(heroId);
                }
            }
        }

        private void AddRatio(string ratioString)
        {
            NatureRatio.Clear();
            if (!string.IsNullOrEmpty(ratioString))
            {
                string[] ratioArray = CommonUtility.StringSplit.GetArray("|", ratioString);
                foreach (var ratioItem in ratioArray)
                {
                    string[] score = CommonUtility.StringSplit.GetArray(":", ratioItem);
                    int key = int.Parse(score[0]);
                    int value = int.Parse(score[1]);
                    NatureRatio[key] = value;
                }
            }
        }

    }
}

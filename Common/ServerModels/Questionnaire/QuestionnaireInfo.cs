using EnumerateUtility;
using EnumerateUtility.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    //用来存储所有的问卷信息
    public class QuestionnaireInfo
    {
        public int Id;

        private Dictionary<int, QuestionInfo> questions = new Dictionary<int, QuestionInfo>();

        public Dictionary<int, QuestionInfo> Questions
        {
            get { return questions; }
            set { questions = value; }
        }

        private int limitLevel;

        public int LimitLevel
        {
            get { return limitLevel; }
            set { limitLevel = value; }
        }

        private int limitDate;

        public int LimitDate
        {
            get { return limitDate; }
            set { limitDate = value; }
        }

        public string Reward { get; set; }

        public void Add(QuestionInfo info)
        {
            Questions.Add(info.QuestionId, info);
        }

        
    }

}

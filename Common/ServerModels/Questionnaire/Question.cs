using EnumerateUtility;
using EnumerateUtility.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    //此类只用于分析和数据校验后的封装
    public class Question
    {
        public int Id;
        public int QuestionnaireId;
        public List<int> Answers = new List<int>();
        private string input;
        public QuestionType Type;

        public string Input
        {
            get { return input; }
            set { input = value.Replace("|" ,"").Replace("_","").Replace("-",""); }
        }


    }
}

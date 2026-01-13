using EnumerateUtility;
using EnumerateUtility.Questionnaire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    //用来存储所有的问题信息
    public class QuestionInfo
    {
        public QuestionType Type;
        public int QuestionId;
        public int QuestionnaireId;
        public bool HasInput = false;
        public int OptionCount = 0;

        private string[] options=null;

        public string[] Options
        {
            get { return options; }
            set { options = value; }
        }

        public void LoadOptions(string optionString)
        {
            string[] param = optionString.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
            Options = param;
            OptionCount = param.Count();
        }

    }
}

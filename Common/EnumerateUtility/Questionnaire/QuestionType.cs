using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EnumerateUtility.Questionnaire
{
    public enum QuestionType
    {
        None=0,
        //正常
        Normal=1,
        //跳转
        Jump=2,
        //图片
        Pictrue=3,
        //多选
        Multi=4,
        //矩阵
        Matrix=5,
        //这里指只有input的情况否则按照其他情况
        Input=6,
        //手机号
        Telephone=7,
    }
}

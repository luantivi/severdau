using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ChangeNameResult
    {
        public int Uid = 0;
        public int Diamond = 0;
        // 1 成功
        // -1 钻石不足
        // -2 名字重复
        public string OldName = "";
        public string NewName = "";
        public int Result = 0;
    }
}

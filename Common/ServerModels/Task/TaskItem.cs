using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TaskItem
    {
        public int Id { get; set; }
        public int ParamType { get; set; }
        public int CurNum { get; set; }
        public int ParamNum { get; set; }
        public int Time { get; set; }
        //public bool IsFinish { get; set; }
        public int MainType { get; set; }
    }
}

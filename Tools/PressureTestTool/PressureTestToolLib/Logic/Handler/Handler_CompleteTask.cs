using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Handler_CompleteTask :AbstractHandler
    {
        public override void Run()
        {
            owner?.CompleteTask(int.Parse(paramList[0]), int.Parse(paramList[1]));
        }
    }

    class Handler_DoTaskContinously : AbstractHandler
    {
        public override void Run()
        {
            owner?.DoTaskContinously();
        }
    }
}

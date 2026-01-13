using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Handler_Chat : AbstractHandler
    {
        public override void Run()
        {
            owner?.Chat(paramList);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Handle_Rechage : AbstractHandler
    {
        public override void Run()
        {
            owner?.Recharge(paramList);
        }
    }
}

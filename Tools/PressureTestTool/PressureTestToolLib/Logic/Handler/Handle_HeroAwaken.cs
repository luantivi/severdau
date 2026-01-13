using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Handle_HeroAwaken : AbstractHandler
    {
        public override void Run()
        {
            owner?.HeroAwaken(int.Parse(paramList[0]));
        }
    }
}

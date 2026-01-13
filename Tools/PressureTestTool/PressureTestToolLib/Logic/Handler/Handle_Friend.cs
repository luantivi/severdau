using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PressureTestToolLib
{
    class Handler_SearchFriend : AbstractHandler
    {
        public override void Run()
        {
            owner?.SearchFriend();
        }
    }

    class Handler_AddFriend : AbstractHandler
    {
        public override void Run()
        {
            owner?.AddFriend();
        }
    }
}

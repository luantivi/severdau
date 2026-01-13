using EnumerateUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonUtility
{
    public abstract class Polygon
    {
        public PolygonType PolygonType = PolygonType.None;

        public abstract bool InPolygon(Vec2 vec);

    }
}

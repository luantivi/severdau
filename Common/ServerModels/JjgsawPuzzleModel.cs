using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class JjgsawPuzzleModel
    {
        public int Type { get; private set; }
        public int Index { get; private set; }
        public int Extra { get; private set; }

        public JjgsawPuzzleModel(Data data)
        {
            Type = data.GetInt("Type");
            Index = data.GetInt("Index");
            Extra = data.GetInt("Extra");
        }
    }
}

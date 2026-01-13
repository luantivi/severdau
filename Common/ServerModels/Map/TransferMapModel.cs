using CommonUtility;
using DataProperty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class TransferMapModel
    {
        public int MapId
        { get; private set; }

        public float BeginPosX
        { get; private set; }

        public float BeginPosY
        { get; private set; }

        public Vec2 BeginPos
        { get; private set; }

        public TransferMapModel(Data data)
        {
            MapId = data.ID;
            BeginPosX = data.GetFloat("BeginPosX");
            BeginPosY = data.GetFloat("BeginPosY");
            BeginPos = new Vec2(BeginPosX, BeginPosY);
        }
    }
}

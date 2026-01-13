using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class EnterMapInfo
    {
        /// <summary>
        /// 要进入地图ID
        /// </summary>
        public int MapId { get; private set; }
        /// <summary>
        /// 要进入的线
        /// </summary>
        public int Channel { get; private set; }
        /// <summary>
        /// 进入地图初始坐标
        /// </summary>
        public Vec2 Position { get; private set; }

        public bool NeedAnim { get; private set; }

        public void SetPosition(Vec2 pos)
        {
            Position = new Vec2(pos);
        }

        public void SetInfo(int id, int channel, Vec2 position)
        {
            MapId = id;
            Channel = channel;
            Position = new Vec2(position);
        }

        public void SetMapInfo(int mapId, int channel)
        {
            MapId = mapId;
            Channel = channel;
        }
      
        public bool Valid()
        {
            return MapId != 0 && Channel != 0;
        }

        public void SetNeedAnim()
        {
            NeedAnim = true;
        }

        public void ClearAnimInfo()
        {
            NeedAnim = false;
        }
    }
}

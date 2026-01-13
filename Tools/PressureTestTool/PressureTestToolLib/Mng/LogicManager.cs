using System.Collections.Generic;

namespace PressureTestToolLib
{
    public class LogicManager
    {
        private Dictionary<LogicType, AbstractHandler> requesters = new Dictionary<LogicType, AbstractHandler>();

        public void Init()
        {
            AddHandler(LogicType.Login, new Handle_Login());
            AddHandler(LogicType.Move, new Handle_Move());
            AddHandler(LogicType.Dungeon, new Handle_Dungeon());
            AddHandler(LogicType.ChangeState, new Handle_State());
            AddHandler(LogicType.ChangeMap, new Handler_ChangeMap());
            AddHandler(LogicType.Arena, new Handle_Arena());
            AddHandler(LogicType.HeroLevelUp, new Handle_HeroLevelUp());
            AddHandler(LogicType.HeroAwaken, new Handle_HeroAwaken());
            AddHandler(LogicType.HeroOp, new Handle_HeroOp());
            AddHandler(LogicType.Task, new Handler_CompleteTask());
            AddHandler(LogicType.Chat, new Handler_Chat());
            AddHandler(LogicType.Recharge, new Handle_Rechage());
            AddHandler(LogicType.DoTaskContinously, new Handler_DoTaskContinously());
            AddHandler(LogicType.DrawHero, new Handler_DrawHero());
            AddHandler(LogicType.SearchFriend, new Handler_SearchFriend());
            AddHandler(LogicType.AddFriend, new Handler_AddFriend());
        }

        private void AddHandler(LogicType type, AbstractHandler request)
        {
            if (!requesters.ContainsKey(type))
            {
                requesters.Add(type, request);
            }
        }

        public AbstractHandler GetHandler(LogicType type)
        {
            AbstractHandler request = null;
            requesters.TryGetValue(type, out request);
            return request;
        }


        private AbstractHandler RemoveHandler(LogicType type)
        {
            AbstractHandler request = null;
            if (requesters.TryGetValue(type, out request))
            {
                requesters.Remove(type);
            }
            else
            {
                return null;
            }
            return request;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScriptFighting
{
    public class SkillEffectHandlerFactory
    {
        private static Dictionary<string, DefaultSkillEffectHandler> handlerList = new Dictionary<string, DefaultSkillEffectHandler>();

        public static DefaultSkillEffectHandler GetSkillEffectHandler(string name)
        {
            DefaultSkillEffectHandler handler = null;
            if (!handlerList.TryGetValue(name, out handler))
            {
                handler = CreateSkillEffectHandler(name);
                if (handler != null)
                {
                    handlerList.Add(name, handler);
                }
            }
            return handler;
        }

        private static DefaultSkillEffectHandler CreateSkillEffectHandler(string name)
        { 
            
            DefaultSkillEffectHandler handler = null;
            switch (name)
            { 
                default:
                    handler = new DefaultSkillEffectHandler();
                    break;
            }
            return handler;
        }
    }
}

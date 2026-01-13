using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScriptFighting
{
    public class SkillDamage
    {
        public int Damage;
        public bool Critical; // 是否暴击
        public bool Dodge; // 闪避

        public void Reset()
        {
            Damage = 0;
            Critical = false;
            Dodge = false;
        }
    }
}

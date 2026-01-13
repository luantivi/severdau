using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptInterfaces
{
    public interface ITaskWrapper : IBaseScript
    {
        int GetGroupId(Dictionary<int, int> groups);
        int GetEmailId(List<int> emailIds);
        int CheckCode(string emailIds);
    }
}

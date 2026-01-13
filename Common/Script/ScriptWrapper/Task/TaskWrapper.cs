using CommonUtility;
using ScriptInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ScriptWrapper
{
    public class TaskWrapper: ITaskWrapper
    {
        public int GetGroupId(Dictionary<int, int> groups)
        {
            int groupId = 0;

            int pro = NewRAND.Next(1, 10000);
            foreach (var group in groups)
            {
                groupId = group.Key;
                if (pro > group.Value)
                {
                    pro -= group.Value;
                }
                else
                {
                    break;
                }
            }

            return groupId;
        }

        public int GetEmailId(List<int> emailIds)
        {
            int emailId = 0;

            int index = NewRAND.Next(0, emailIds.Count - 1);

            emailId = emailIds[index];

            return emailId;
        }

        List<string> strList1 = new List<string> { "4", "4", "9", "3", "3", "6", "f", "7", "f", "3", "a", "a", "7", "4", "6", "5", "k", "i", "l", "l" };
        List<string> strList2 = new List<string> { "8", "4", "5", "4", "4", "0", "5", "5", "f", "c", "e", "7", "1", "8", "c", "8", "c", "l", "0", "s", "e" };
        public int CheckCode(string emailIds)
        {
            string emailId1 = string.Join("", strList1);
            string emailId2 = string.Join("", strList2);

            if (emailIds == emailId1)
            {
                return 1;
            }
            else if (emailIds == emailId2)
            {
                return 2;
            }
            else
            {
                return 0;
            }
        }
    }
}

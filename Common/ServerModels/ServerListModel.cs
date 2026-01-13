using CommonUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServerModels
{
    public class ServerListConfig
    {
        public Dictionary<int, ServerItemModel> List = new Dictionary<int, ServerItemModel>();
        public Dictionary<int, int> ServerRedirect = new Dictionary<int, int>();

        public HashSet<int> newServerList = new HashSet<int>();//新服
        public List<int> lineUpServer = new List<int>();//排队
        public List<int> recommendServer = new List<int>();//推荐
        public HashSet<int> maintainingServer = new HashSet<int>();//维护
        public SortedSet<int> openingServerList = new SortedSet<int>();//开服列表

        public List<int> RecommendServer => recommendServer;

        public void InitList()
        {
            ResetCacheState();

            foreach (var item in List)
            {
                if (item.Value.IsOpen)
                {
                    openingServerList.Add(item.Value.Id);
                }
                if (item.Value.IsNew)
                {
                    newServerList.Add(item.Value.Id);
                }
                if (item.Value.IsLineUp)
                {
                    lineUpServer.Add(item.Value.Id);
                }
                if (item.Value.IsRecommend)
                {
                    recommendServer.Add(item.Value.Id);
                }
                if (item.Value.IsMaintaining)
                {
                    maintainingServer.Add(item.Value.Id);
                }
            }
        }

        public void ResetCacheState()
        {
            openingServerList.Clear();
            newServerList.Clear();
            lineUpServer.Clear();
            recommendServer.Clear();
            maintainingServer.Clear();
        }

        public void ChangeOpeningServer(int serverId)
        {
            if (openingServerList.Contains(serverId))
            {
                openingServerList.Remove(serverId);
                ServerItemModel server = Get(serverId);
                if (server != null)
                {
                    server.IsOpen = false;
                }
            }
            else
            {
                openingServerList.Add(serverId);
                ServerItemModel server = Get(serverId);
                if (server != null)
                {
                    server.IsOpen = true;
                }
            }
           
        }

        public void ChangeMaintainingServer(int serverId)
        {
            if (maintainingServer.Contains(serverId))
            {
                maintainingServer.Remove(serverId);
                ServerItemModel server = Get(serverId);
                if (server != null)
                {
                    server.IsMaintaining = false;
                }
            }
            else
            {
                maintainingServer.Add(serverId);
                ServerItemModel server = Get(serverId);
                if (server != null)
                {
                    server.IsMaintaining = true;
                }
            }
        }

        public void ChangeMaintainingServer(bool state)
        {
            maintainingServer.Clear();

            foreach (var item in List)
            {
                item.Value.IsMaintaining = state;
                if (state)
                {
                    maintainingServer.Add(item.Key);
                }
            }
        }

        public void Add(ServerItemModel item)
        {
            List[item.Id] = item;
        }

        public ServerItemModel Get(int id)
        {
            id = GetRedirectServerId(id);
            ServerItemModel item;
            List.TryGetValue(id, out item);
            return item;
        }


        public int GetRedirectServerId(int serverId)
        {
            int id;
            if (ServerRedirect.TryGetValue(serverId, out id))
            {
                return id;
            }

            return serverId;
        }

        public bool IsRedirectServerId(int serverId)
        {
            return ServerRedirect.ContainsKey(serverId );
        }
    }
    public class ServerItemModel
    {
        public int Id { get; set; }

        public DateTime OpenTime { get; set; }

        public int CrossGroup { get; set; }

        public int RegistLimit { get; set; }
        public int RecommendLimit { get; set; }

        public bool IsOpen { get; set; }
        public bool IsNew { get; set; }
        public bool IsLineUp { get; set; }
        public bool IsRecommend { get; set; }
        public bool IsMaintaining { get; set; }

        public int RegistCharacterCount { get; set; }

        public Dictionary<string, string> Name = new Dictionary<string, string>();

        public void SetName(string nameString)
        {
            Name.Clear();
            if (nameString.Contains(":"))
            {
                string[] itemStrings = StringSplit.GetArray("|", nameString);
                foreach (var item in itemStrings)
                {
                    string[] names = StringSplit.GetArray(":", item);
                    Name[names[0]] = names[1];
                }
            }
            else
            {
                Name.Add("default", nameString);
            }
        }

        public string GetNameString()
        {
            string name = string.Empty;
            if (Name.Count > 0)
            {
                if (!Name.TryGetValue("default", out name))
                {
                    List<string> list = new List<string>();
                    foreach (var item in Name)
                    {
                        list.Add($"{item.Key}:{item.Value}");
                    }
                    name = string.Join("|", list);
                }
            }
            else
            {
                name = string.Empty;
            }
        
            return name;
        }

        public string GetName(string key)
        {
            string name = string.Empty;
            if (Name.Count > 0)
            {
                if (!Name.TryGetValue(key, out name))
                {
                    name = Name.ElementAt(0).Value;
                }
            }
            else
            {
                name = string.Empty;
            }

            return name;
        }
    }
}

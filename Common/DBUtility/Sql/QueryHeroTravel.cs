using CommonUtility;
using ServerModels.Travel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DBUtility
{
    public class QueryLoadTravelHero : AbstractDBQuery
    {
        private int uid;
        public Dictionary<int, TravelHeroItem> heroList = new Dictionary<int, TravelHeroItem>();

        public QueryLoadTravelHero(int uid)
        {
            this.uid = uid;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"SELECT `heroId`,`startTime`,`level`,`affinity`,`travel`,`card`,`slot`,`shop`,`buy`,`soulBoneList`  FROM `hero_travel` WHERE `uid` = @uid ;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);

            try
            {
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    TravelHeroItem info = new TravelHeroItem();

                    info.Id = reader.GetInt32(0);
                    info.StartTime = reader.GetInt32(1);
                    info.Level = reader.GetInt32(2);
                    info.Affinity = reader.GetInt32(3);
                    info.InitTravelEvent(reader.GetString(4));

                    string cardInfo = reader.GetString(5);
                    if (!string.IsNullOrEmpty(cardInfo))
                    {
                        string[] cardInfoList = StringSplit.GetArray("|", cardInfo);
                        foreach (var cardInfoItem in cardInfoList)
                        {
                            string[] cardItem = StringSplit.GetArray(":", cardInfoItem);
                            TravelCardItem card = new TravelCardItem();
                            card.Id = int.Parse(cardItem[0]);
                            if (cardItem.Length > 1)
                            {
                                card.Level = int.Parse(cardItem[1]);
                                card.Exp = int.Parse(cardItem[2]);
                            }
                            info.CardList[card.Id] = card;
                        }
                        //info.CardList = cardInfo.Split('|').ToList().ConvertAll(x => int.Parse(x));
                    }

                    info.Slot = reader.GetInt32(6);

                    string shopInfo = reader.GetString(7);
                    if (!string.IsNullOrEmpty(shopInfo))
                    {
                        info.ShopItemList = shopInfo.Split('|').ToList().ConvertAll(x => int.Parse(x));
                    }
                    string buyInfo = reader.GetString(8);
                    if (!string.IsNullOrEmpty(buyInfo))
                    {
                        info.BuyList = buyInfo.Split('|').ToList().ConvertAll(x => int.Parse(x));
                    }

                    info.InitSoulBoneList(reader.GetString(9));
                    heroList.Add(info.Id, info);
                }
                m_result = 1;
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
            return true;
        }

    }

    public class QueryInsertTravelHero : AbstractDBQuery
    {
        private int uid;
        private TravelHeroItem heroInfo;

        public QueryInsertTravelHero(int uid, TravelHeroItem info)
        {
            this.uid = uid;
            heroInfo = info;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"Insert into `hero_travel`(`uid`,`heroId`,`startTime`,`level`,`affinity`,`travel`,`card`,`slot`) 
                                                   VALUES (@uid, @heroId, @startTime, @level, @affinity, @travel,@card,@slot);";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroInfo.Id);
            cmd.Parameters.AddWithValue("@startTime", heroInfo.StartTime);
            cmd.Parameters.AddWithValue("@level", heroInfo.Level);
            cmd.Parameters.AddWithValue("@affinity", heroInfo.Affinity);
            cmd.Parameters.AddWithValue("@travel", heroInfo.GetTravelEventString());

            List<string> cardList = new List<string>();
            foreach (var item in heroInfo.CardList)
            {
                cardList.Add($"{item.Value.Id}:{item.Value.Level}:{item.Value.Exp}");
            }
            cmd.Parameters.AddWithValue("@card", string.Join("|", cardList));
            cmd.Parameters.AddWithValue("@slot", heroInfo.Slot);
            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
            return true;
        }

    }

    public class QueryUpdateTravelHero : AbstractDBQuery
    {
        private int uid;
        private TravelHeroItem heroInfo;

        public QueryUpdateTravelHero(int uid, TravelHeroItem info)
        {
            this.uid = uid;
            heroInfo = info;
        }

        public override bool Execute()
        {
            m_result = 0;
            cmd.Parameters.Clear();

            cmd.CommandText = @"update `hero_travel` set `startTime`=@startTime,`level`=@level,`affinity`=@affinity,`travel`=@travel,`card`=@card,`slot`=@slot,
                                        `shop`=@shop,`buy`=@buy,`soulBoneList`=@soulBoneList WHERE `uid`=@uid and `heroId`=@heroId;";
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@uid", uid);
            cmd.Parameters.AddWithValue("@heroId", heroInfo.Id);

            cmd.Parameters.AddWithValue("@startTime", heroInfo.StartTime);
            cmd.Parameters.AddWithValue("@level", heroInfo.Level);
            cmd.Parameters.AddWithValue("@affinity", heroInfo.Affinity);
            cmd.Parameters.AddWithValue("@travel", heroInfo.GetTravelEventString());
            List<string> cardList = new List<string>();
            foreach (var item in heroInfo.CardList)
            {
                cardList.Add($"{item.Value.Id}:{item.Value.Level}:{item.Value.Exp}");
            }
            cmd.Parameters.AddWithValue("@card", string.Join("|", cardList));
            cmd.Parameters.AddWithValue("@slot", heroInfo.Slot);

            cmd.Parameters.AddWithValue("@shop", string.Join("|", heroInfo.ShopItemList));
            cmd.Parameters.AddWithValue("@buy", string.Join("|", heroInfo.BuyList));
            cmd.Parameters.AddWithValue("@soulBoneList", heroInfo.GetSoulBoneStr());
            try
            {
                m_result = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                m_result = -1;
                ErrorText = ErrorLogText(e);
                return false;
            }
            finally
            {
                if (reader != null)
                {
                    reader.Close();
                }
            }
            return true;
        }

    }
}

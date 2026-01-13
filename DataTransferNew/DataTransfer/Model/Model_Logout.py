#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer
class Model_Logout(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT NOT NULL DEFAULT '0',
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         name VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverId INT NOT NULL DEFAULT '0',
                         logoutIp VARCHAR(256) NOT NULL DEFAULT '',
                         onlineTime INT NOT NULL DEFAULT '0',
                         vipLevel INT NOT NULL DEFAULT '0',
                         level INT NOT NULL DEFAULT '0',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         extendId VARCHAR(256) NOT NULL DEFAULT '',
                         diamond INT NOT NULL DEFAULT '0',
                         gold INT NOT NULL DEFAULT '0',
                         exp INT NOT NULL DEFAULT '0',
                         friendlyHeart INT NOT NULL DEFAULT '0',
                         sotoCoin INT NOT NULL DEFAULT '0',
                         resonanceCrystal INT NOT NULL DEFAULT '0',
                         shellCoin INT NOT NULL DEFAULT '0',
                         dateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
            user_id = str(items[0])
            account_id=str(items[1])
            #name
            device_id=str(items[3])
            channel=str(items[4])
            server_id = str(items[5])
            logout_ip=str(items[6])
            online_time=str(items[7])
            vip_level = str(items[8])
            level=str(items[9])
            sdkUuid=str(items[10])
            extend_id=str(items[11])
            diamond=str(items[12])
            gold=str(items[13])

            friendlyHeart=str(items[15])
            sotoCoin=str(items[16])
            resonanceCrystal=str(items[17])
            shellCoin=str(items[18])
            LogoutDate=str(items[19]).replace("\r","").replace("\n","")

            #sa =TGAnalytics(consumer)
            sa=consumer
            socalledAccount_id = server_id+ '_' + channel+'_'+user_id
            expire_time = LogoutDate
            d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
            #time_sec_float = time.mktime(d.timetuple())
            properties = {
               'user_id' :socalledAccount_id,
               'account_id' : account_id,
               'device_id':device_id,
               'channel':channel,
               'server_id':server_id,
               'logout_ip':logout_ip,
               'vip_level':int(vip_level),
               'level':int(level),
               'online_time':int(online_time),
               'uuid':sdkUuid,
               'extend_id':extend_id,
               'gold':int(gold),
               'diamond':int(diamond),
               'friendlyHeart':int(friendlyHeart),
               'sotoCoin':int(sotoCoin),
               'resonanceCrystal':int(resonanceCrystal),
               'shellCoin':int(shellCoin),
               '#time' :d
               }
            sa.track(account_id=socalledAccount_id,event_name='logout',properties= properties)
            userProerties={
                'vip_level':int(vip_level),
                'level':int(level)
                }
            sa.user_set(account_id = socalledAccount_id, properties = userProerties)
            #sa.track(distinct_id, 'Logout', properties)
            #sa.close()
            return 1
        except Exception as e:
            Log.error("Logout error code: %s"%(str(e)))
            if '10060' in str(str(e)):
              return 10060
            else:
              return -1

        
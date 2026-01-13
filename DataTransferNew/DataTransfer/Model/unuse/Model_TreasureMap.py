#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_TreasureMap(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        #sql = '''create table if not exists '''+tablename+'''(
        #                 Id INT PRIMARY KEY AUTO_INCREMENT,
        #                 userCount INT,
        #                 accountCount INT,
        #                 deviceCount INT,
        #                 channel VARCHAR(256) NOT NULL DEFAULT '',
        #                 serverID INT,
        #                 CurDate TIMESTAMP,
        #                 KEY idx_serverId (serverID)
        #                 )'''
        sql = ''
        return sql
        
    def getInsertSql(self,tablename):
        #sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s)'''
        sql = ''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
            user_id = str(items[0])
            #level = int(items[5])
            account_id = str(items[2])
            device_id=str(items[3])
            channel=str(items[4])
            server_id=str(items[5])
            level = int(items[6])
            map_state = int(items[7])
            blood = int(items[8])
            quantity = int(items[9])
            sdkUuid = str(items[10])

            Date = str(items[11]).replace("\r","").replace("\n","")
            sa=consumer
            socalledAccount_id = server_id+ '_' + channel+'_'+user_id
            expire_time = Date
            d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")

            properties = {
            'user_id' : user_id,
            'account_id':account_id,
            'device_id':device_id,
            'channel':channel,
            'server_id':server_id,
            'level':level,
            'map_state':map_state,
            'blood':blood,
            'quantity':quantity,
            'uuid':sdkUuid,
            '#time':d
            }
            sa.track(account_id=socalledAccount_id,event_name='treasure_map',properties= properties)
            #sa.close()
            return 1
        except Exception as e:
            Log.error("Online error code: %s"%(str(e)))
            if '10060' in str(str(e)):
              return 10060
            else:
              return -1


    
#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_God(object):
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
            level = int(items[1])
            account_id = str(items[2])
            device_id=str(items[3])
            channel=str(items[4])
            server_id=str(items[5])
            card_id = float(items[6])
            card_level = str(items[7])
            god_id = str(items[8])
            sdkUuid = str(items[9])

            Date = str(items[10]).replace("\r","").replace("\n","")
            sa=consumer
            socalledAccount_id = server_id+ '_' + channel+'_'+user_id
            expire_time = Date
            d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")

            properties = {
            'user_id' : user_id,
            'level':level,
            'account_id':account_id,
            'device_id':device_id,
            'channel':channel,
            'server_id':server_id,
            'card_id':card_id,
            'card_level':card_level,
            'god_id':god_id,
            'uuid':sdkUuid,
            '#time':d
            }
            sa.track(account_id=socalledAccount_id,event_name='god',properties= properties)
            #sa.track(socalledAccount_id, 'Online', properties)
            #sa.close()
            return 1
        except Exception as e:
            Log.error("Online error code: %s"%(str(e)))
            if '10060' in str(str(e)):
              return 10060
            else:
              return -1


    
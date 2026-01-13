#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_GodReplace(object):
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
            god_is_old = str(items[8])
            card_number_old = str(items[9])
            god_id_new = int(items[10])
            card_number_new = int(items[11])
            sdkUuid = str(items[12])

            Date = str(items[13]).replace("\r","").replace("\n","")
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
            'god_id_old':god_id_old,
            'card_number_old':card_number_old,
            'god_id_new':god_id_new,
            'card_number_new':card_number_new,
            'uuid':sdkUuid,
            '#time':d
            }
            sa.track(account_id=socalledAccount_id,event_name='god_replace',properties= properties)
            #sa.track(socalledAccount_id, 'Online', properties)
            #sa.close()
            return 1
        except Exception as e:
            Log.error("Online error code: %s"%(str(e)))
            if '10060' in str(str(e)):
              return 10060
            else:
              return -1


    
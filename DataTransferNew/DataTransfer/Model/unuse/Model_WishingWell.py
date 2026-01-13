#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_WishingWell(object):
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
            #level = int(items[1])
            account_id = str(items[2])
            device_id=str(items[3])
            channel=str(items[4])
            server_id=str(items[5])
            level = int(items[6])
            well_state = int(items[7])
            currency_in = str(items[8])
            currency_out = str(items[9])
            quantity_in = int(items[10])
            quantity_out = int(items[11])
            sdkUuid = str(items[12])

            Date = str(items[13]).replace("\r","").replace("\n","")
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
            'well_state':well_state,
            'currency_in':currency_in,
            'currency_out':currency_out,
            'quantity_in':quantity_in,
            'quantity_out':quantity_out,
            'uuid':sdkUuid,
            '#time':d
            }
            sa.track(account_id=socalledAccount_id,event_name='wishing_well',properties= properties)
            #sa.track(socalledAccount_id, 'Online', properties)
            #sa.close()
            return 1
        except Exception as e:
            Log.error("Online error code: %s"%(str(e)))
            if '10060' in str(str(e)):
              return 10060
            else:
              return -1


    
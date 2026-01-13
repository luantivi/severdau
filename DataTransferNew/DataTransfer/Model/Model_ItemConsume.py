#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_ItemConsume(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT NOT NULL DEFAULT '0',
                         level INT NOT NULL DEFAULT '0',
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverId INT NOT NULL DEFAULT '0',
                         itemType VARCHAR(256) NOT NULL DEFAULT '',
                         consumeType VARCHAR(256) NOT NULL DEFAULT '',
                         moduleId VARCHAR(256) NOT NULL DEFAULT '',
                         count INT NOT NULL DEFAULT '0',
                         currCount INT NOT NULL DEFAULT '0',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         dateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

              
    def sendSSNormal(self,consumer,items):
        try:
           user_id = str(items[0])
           level= str(items[1])
           account_id = str(items[2])
           device_id=str(items[3])
           channel=str(items[4])
           server_id = str(items[5])
           item_type=str(items[6])
           module_id=str(items[7])
           module_2_id=str(items[8])
           soulring_level=str(items[8])
           quantity=str(items[9])
           sdkUuid=str(items[11])
           Date = str(items[12]).replace("\r","").replace("\n","")


           #sa =TGAnalytics(consumer)
           sa=consumer
           socalledAccount_id = server_id+ '_' + channel+'_'+user_id
           expire_time = Date
           d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
           #time_sec_float = time.mktime(d.timetuple())
           properties = {
           'user_id' :socalledAccount_id,
           'level' : int(level),
           'account_id' : account_id,
           'device_id':device_id,
           'channel':channel,
           'server_id':server_id,
           'item_type':item_type,
           'module_id' : module_id,
           'module_2_id' : module_2_id,
           'quantity':int(quantity),
           'uuid':sdkUuid,
           '#time':d
           }
           sa.track(account_id=socalledAccount_id,event_name='item_consume',properties= properties)
           #sa.track(distinct_id, 'Task', properties)
           #sa.close()
           return 1
        except Exception as e:
           Log.error("item_consume error code: %s"%(str(e)))
           if '10060' in str(str(e)):
              return 10060
           else:
              return -1
#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_Checkpoint(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT NOT NULL DEFAULT '0',
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverId INT NOT NULL DEFAULT '0',
                         pointType VARCHAR(256) NOT NULL DEFAULT '',
                         pointId VARCHAR(256) NOT NULL DEFAULT '',
                         pointState INT NOT NULL DEFAULT '0',
                         useSecond INT NOT NULL DEFAULT '0',
                         powerValue INT NOT NULL DEFAULT '0',
                         vipLevel INT NOT NULL DEFAULT '0',
                         level INT NOT NULL DEFAULT '0',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         dateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

              
    def sendSSNormal(self,consumer,items):
        try:
           user_id = str(items[0])
           account_id = str(items[1])
           device_id=str(items[2])
           channel=str(items[3])
           server_id = str(items[4])
           point_type=str(items[5])
           point_id=str(items[6])
           point_state=str(items[7])
           use_second=str(items[8])
           power_value=str(items[9])
           vip_level = str(items[10])
           level=str(items[11])
           sdkUuid=str(items[12])
           Date = str(items[13]).replace("\r","").replace("\n","")
           #sa =TGAnalytics(consumer)
           sa=consumer
           socalledAccount_id = server_id+ '_' + channel+'_'+user_id
           expire_time = Date
           d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
           #time_sec_float = time.mktime(d.timetuple())
           properties = {
           'user_id' :socalledAccount_id,
           'account_id' : account_id,
           'device_id':device_id,
           'channel':channel,
           'server_id':server_id,

           'point_type':point_type,
           'point_id':point_id,
           'point_state':int(point_state),
           'use_second':int(use_second),
           'power_value':int(power_value),
           'vip_level':int(vip_level),
           'level':int(level),
           'uuid':sdkUuid,
           '#time':d
           }
           sa.track(account_id=socalledAccount_id,event_name='checkpoint',properties= properties)
           #sa.track(distinct_id, 'Task', properties)
           #sa.close()
           return 1
        except Exception as e:
           Log.error("checkpoint error code: %s"%(str(e)))
           if '10060' in str(str(e)):
              return 10060
           else:
              return -1
#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_Activity(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT NOT NULL DEFAULT '0',
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverId INT NOT NULL DEFAULT '0',
                         activityType VARCHAR(256) NOT NULL DEFAULT '',
                         activityId VARCHAR(256) NOT NULL DEFAULT '',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         dateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

              
    def sendSSNormal(self,consumer,items):
        try:
           user_id = str(items[0])
           account_id = str(items[1])
           device_id=str(items[2])
           channel=str(items[3])
           server_id = str(items[4])
           activity_type=str(items[5])
           activity_id=str(items[6])
           sdkUuid=str(items[7])
           Date = str(items[8]).replace("\r","").replace("\n","")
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
           'activity_type':activity_type,
           'activity_id':activity_id,
           'uuid':sdkUuid,
           '#time':d
           }
           sa.track(account_id=socalledAccount_id,event_name='activity',properties= properties)
           #sa.track(distinct_id, 'Task', properties)

           return 1
        except Exception as e:
           Log.error("activity error code: %s"%(str(e)))
           if '10060' in str(str(e)):
              return 10060
           else:
              return -1
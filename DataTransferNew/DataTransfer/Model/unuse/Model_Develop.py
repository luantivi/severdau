#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_Develop(object):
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
                         developType VARCHAR(256) NOT NULL DEFAULT '',
                         card_id VARCHAR(256) NOT NULL DEFAULT '',
                         card_level INT NOT NULL DEFAULT '0',
                         targetId VARCHAR(256) NOT NULL DEFAULT '',
                         beforeLevel INT,
                         afterLevel INT,
                         product_id VARCHAR(256) NOT NULL DEFAULT '',
                         quantity INT NOT NULL DEFAULT '0',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         developOrderNum INT,
                         dateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

              
    def sendSSNormal(self,consumer,items):
        try:
           user_id = str(items[0])
           level= str(items[1])
           account_id = str(items[2])
           device_id=str(items[3])
           channel=str(items[4])
           server_id = str(items[5])
           develop_type=str(items[6])
           card_id=str(items[7])
           card_level=str(items[8])
           target_id=str(items[9])
           before_level=str(items[10])
           after_level=str(items[11])
           product_id=str(items[12])
           quantity=str(items[13])
           sdkUuid=str(items[14])
           develop_ordernum=str(items[15])
           Date = str(items[16]).replace("\r","").replace("\n","")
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
           'develop_type':develop_type,
           'card_id' : card_id,
           'card_level' : int(card_level),
           'target_id':target_id,
           'before_level':int(before_level),
           'after_level':int(after_level),
           'product_id':product_id,
           'quantity':int(quantity),
           'uuid':sdkUuid,
           '#time':d
           }
           sa.track(account_id=socalledAccount_id,event_name='develop',properties= properties)
           #sa.track(distinct_id, 'Task', properties)
           #sa.close()
           return 1
        except Exception as e:
           Log.error("develop error code: %s"%(str(e)))
           if '10060' in str(str(e)):
              return 10060
           else:
              return -1
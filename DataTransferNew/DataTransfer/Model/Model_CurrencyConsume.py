#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_CurrencyConsume(object):
    """description of class"""

    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists ''' + tablename + '''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT NOT NULL DEFAULT '0',
                         level INT NOT NULL DEFAULT '0',
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverId INT NOT NULL DEFAULT '0',
                         currencyType VARCHAR(256) NOT NULL DEFAULT '',
                         consumeWay VARCHAR(256) NOT NULL DEFAULT '',
                         moduleId VARCHAR(256) NOT NULL DEFAULT '',
                         count INT NOT NULL DEFAULT '0',
                         currCount INT NOT NULL DEFAULT '0',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         dateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into ''' + tablename + ''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql


    def FormatData(self,tablename,arr):
        sql = '''insert into ''' + tablename + ''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
               user_id = str(items[0])
               level = str(items[1])
               account_id = str(items[2])
               device_id=str(items[3])
               channel=str(items[4])
               server_id = str(items[5])
               currency_type=str(items[6])
               module_id=str(items[7])
               module_2_id=str(items[8])
               quantity=str(items[9])
               #product_id=str(10)
               product_id=str(7)
               sdkUuid=str(items[11])
               date_time = str(items[12]).replace("\r","").replace("\n","")#.replace("_-","_")

               #sa =TGAnalytics(consumer)
               sa=consumer
               socalledAccount_id = server_id+ '_' + channel+'_'+account_id
               expire_time = date_time
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               time_sec_float = time.mktime(d.timetuple())

               properties = {
                'user_id' :socalledAccount_id,
                'level' : int(level),
                'account_id' : account_id,
                'device_id':device_id,
                'channel':channel,
                'server_id':server_id,
                'currency_type':currency_type,
                'module_id':module_id,
                'module_2_id' : module_2_id,
                'quantity':int(quantity),
                'product_id':product_id,
                'uuid':sdkUuid,
                '#time':d
                }
               sa.track(account_id=socalledAccount_id,event_name='currency_consume',properties= properties)
               #sa.track(distinct_id, 'Obtain', properties)
               #sa.close()
               return 1
        except Exception as e:
            Log.error("curency_consume error code: %s" % (str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1
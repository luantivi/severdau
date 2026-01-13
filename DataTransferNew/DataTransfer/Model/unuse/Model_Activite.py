#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_Activite(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
		#//uid|accountName|charName|charLevel|server.MainId|channelName|yyyy-MM-dd HH:mm:ss|IPAddress|exp|ladderScore|birthday|diamond|gold
        #sql = '''create table if not exists '''+tablename+'''(
        #                 id INT PRIMARY KEY AUTO_INCREMENT,
        #                 accountId VARCHAR(100) NOT NULL DEFAULT '',
        #                 deviceId VARCHAR(256) NOT NULL DEFAULT '',
        #                 channel VARCHAR(256) NOT NULL DEFAULT '',
        #                 serverId INT NOT NULL DEFAULT '0',
        #                 packageName VARCHAR(256) NOT NULL DEFAULT '',
        #                 sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
        #                 DateTime TIMESTAMP,
        #                 KEY idx_uid (accountId)
        #                 )'''
        sql =''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
               account_id = str(items[0])
               device_id=str(items[1])
               channel=str(items[2])
               server_id=str(items[3])
               package_name = str(items[4])
               sdkUuid=str(items[5])
               LoginDate=str(items[6]).replace("\r","").replace("\n","")

               #sa =TGAnalytics(consumer)
               sa=consumer
               socalledAccount_id = server_id+ '_' + channel+'_'+account_id
               expire_time = LoginDate
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               #time_sec_float = time.mktime(d.timetuple())
               properties = {
               #'#account_id' : "1000000001",
               'device_id':device_id,
               'channel':channel,
               'server_id':server_id,
               'package_name':package_name,
               'uuid':sdkUuid,
               '#time' :d
               }
               sa.track(account_id="1000000001",event_name='activate',properties= properties)

               properties = {
               '#account_id' : "1000000001",
               'account_id' : socalledAccount_id,
               'device_id':device_id,
               'channel':channel,
               'server_id':server_id,
               'package_name':package_name,
               'uuid':sdkUuid,
               '#time' :d
               }
               sa.track(account_id="1000000001",event_name='registerACT',properties= properties)
               #sa.close()
               return 1
        except Exception as e:
            Log.error("activite error code: %s"%(str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1     
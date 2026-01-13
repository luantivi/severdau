#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_Login(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
		#//uid|accountName|charName|charLevel|server.MainId|channelName|yyyy-MM-dd HH:mm:ss|IPAddress|exp|ladderScore|birthday|diamond|gold
        sql = '''create table if not exists '''+tablename+'''(
                         id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT NOT NULL DEFAULT '0',
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         name VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverId INT NOT NULL DEFAULT '0',
                         loginIp VARCHAR(256) NOT NULL DEFAULT '',
                         vipLevel INT NOT NULL DEFAULT '0',
                         level INT NOT NULL DEFAULT '0',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         diamond INT NOT NULL DEFAULT '0',
                         gold INT NOT NULL DEFAULT '0',
                         exp INT NOT NULL DEFAULT '0',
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
               account_id=str(items[1])
               device_id=str(items[3])
               channel=str(items[4])
               server_id = str(items[5])
               login_ip=str(items[6])
               vip_level = str(items[7])
               level=str(items[8])
               sdkUuid=str(items[9])
               LoginDate=str(items[13]).replace("\r","").replace("\n","")
               package_name ="cmge_package_name_9e75"

               #sa =TGAnalytics(consumer)
               sa=consumer
               socalledAccount_id = server_id+ '_' + channel+'_'+user_id
               expire_time = LoginDate
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               #time_sec_float = time.mktime(d.timetuple())
               properties = {
               'user_id' :socalledAccount_id,
               'account_id' : account_id,
               'device_id':device_id,
               'channel':channel,
               'server_id':server_id,
               'login_ip':login_ip,
               'vip_level':int(vip_level),
               'level':int(level),
               'package_name':package_name,
               'uuid':sdkUuid,
               '#time' :d
               }
               sa.track(account_id=socalledAccount_id,event_name='login',properties= properties)
               #sa.track(distinct_id, 'Login', properties)

               properties = {
               '#account_id' : "1000000001",
               'account_id' : account_id,
               'device_id':device_id,
               'channel':channel,
               'server_id':server_id,
               'package_name':package_name,
               'uuid':sdkUuid,
               '#time' :d
               }
               sa.track(account_id=socalledAccount_id,event_name='loginACT',properties= properties)

               userProerties={
                'lastlogin_time':d,
                'vip_level':int(vip_level),
                'level':int(level),
                #'device_id':device_id,
                #'account_id':account_id,
                #'user_id':socalledAccount_id,
                'power_value':0
                }
               sa.user_set(account_id = socalledAccount_id, properties = userProerties)
               #sa.close()
               return 1
        except Exception as e:
            Log.error("Login error code: %s"%(str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1           
        
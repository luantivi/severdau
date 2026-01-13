#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_CreateChar(object):
    """description of class"""

    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT,
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverID INT,
                         registerIp VARCHAR(256),
                         idfaImei VARCHAR(256),
                         phoneOs INT(11) NOT NULL DEFAULT '0',
                         countryCode VARCHAR(256) NOT NULL DEFAULT '',
                         cmgeSDKId VARCHAR(256) NOT NULL DEFAULT '',
                         packageName VARCHAR(256) NOT NULL DEFAULT '',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         roleCreatedDate TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
           user_id = str(items[0])
           account_id = str(items[1])
           device_id = str(items[2])
           channel = str(items[3])
           server_id=str(items[4])
           register_ip = str(items[5])
           idfa_imei = str(items[6])
           phone_os = str(items[7])
           country_code = str(items[8])
           cmgeSDKId = str(items[9])
           packageName=str(items[10])
           sdkUuid=str(items[11])
           RoleCreatedDate=str(items[12]).replace("\r","").replace("\n","")
           #ChannelName=str(items[5]).replace("\r","").replace("\n","")

           #sa =TGAnalytics(consumer)
           sa=consumer
           socalledAccount_id = server_id+ '_' + channel+'_'+user_id

           expire_time = RoleCreatedDate
           d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
           #time_sec_float = time.mktime(d.timetuple())
           properties = {
           'user_id' :socalledAccount_id,
           'account_id' : account_id,
           'server_id':server_id,
           'device_id':device_id,
           'channel':channel,
           'register_ip':register_ip,
           'idfa_imei':idfa_imei,
           'phone_os':int(phone_os),
           'country_code':country_code,
           'cmgeSDK_id':cmgeSDKId,
           'package_name':packageName,
           'uuid':sdkUuid,
           '#time':d,
           'oa_id':"cmge75959d43514e9e75",
           'AN_id':"cmge75959d43514e9e75",
           }
           sa.track(account_id=socalledAccount_id,event_name='register',properties= properties)
           #sa.track(distinct_id, 'CreateChar', properties)
           userProerties={
            'device_id':device_id,
            'account_id':account_id,
            'user_id':socalledAccount_id,
            'channel':channel,
            'server_id':server_id,
            'user_name':"NoBody",
            'register_time':d,
            'country_code':"CN",
            'idfa_imei':"0000000000",
            'register_time':d,
            'country_code':country_code,
            'cmgeSDK_id':cmgeSDKId,
            'power_value':0,
            'vip_level':1,
            'level':1,
            'uuid':sdkUuid
            #'package_name':
            }
           sa.user_set(account_id = socalledAccount_id, properties = userProerties)
           #sa.close()
           return 1
        except Exception as e:
            Log.error("CreateChar error code: %s"%(str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
               return -1

        
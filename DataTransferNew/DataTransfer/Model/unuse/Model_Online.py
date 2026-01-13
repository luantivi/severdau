#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_Online(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         userCount INT,
                         accountCount INT,
                         deviceCount INT,
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverID INT,
                         CurDate TIMESTAMP,
                         KEY idx_serverId (serverID)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items,channel):
        try:
            
            RegistCount = str(items[1])
            online_user = str(items[0])
            online_account=str(items[1])
            deviceCount=str(items[2])
            tempChannel=str(items[3])
            server_id = str(items[4])
            CurDate=str(items[5]).replace("\r","").replace("\n","")
            #sa = sensorsanalytics.SensorsAnalytics(consumer)
            #sa =TGAnalytics(consumer)
            sa=consumer
            #socalledAccount_id = server_id +'_onlinecount'
            #distinct_id =ServerID+'_onlinecount';
            socalledAccount_id="1000000001"
            expire_time = CurDate

            d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
            time_sec_float = time.mktime(d.timetuple())

            #properties = {
            #'server_id' : server_id,
            #'RegistCount' :int(RegistCount),
            #'OnlineCount':int(OnlineCount),
            #'#time':d
            #}
            properties = {
            'server_id' : server_id,
            'online_user':int(online_user),
            'online_account':int(online_account),
            'online_device':int(deviceCount),
            'channel':str(tempChannel),
            '#time':d
            }
            sa.track(account_id=socalledAccount_id,event_name='onlineNum',properties= properties)
            #sa.track(socalledAccount_id, 'Online', properties)
            #sa.close()
            return 1
        except Exception as e:
            Log.error("Online error code: %s"%(str(e)))
            if '10060' in str(str(e)):
              return 10060
            else:
              return -1


    
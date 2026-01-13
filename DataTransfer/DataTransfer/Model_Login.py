#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_Login(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        #//uid|accountName|charName|charLevel|server.MainId|channelName|yyyy-MM-dd HH:mm:ss|deviceId|ip|exp|creattime|diamond|gold
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         PcUid INT NOT NULL DEFAULT '0',
                         Account VARCHAR(256) NOT NULL DEFAULT '',
                         PcName VARCHAR(256) NOT NULL DEFAULT '',
                         PcLevel INT NOT NULL DEFAULT '0',
                         ServerId INT NOT NULL DEFAULT '0',
                         ChanelName VARCHAR(256) NOT NULL DEFAULT '',
                         DateTime TIMESTAMP,
						 DeviceId VARCHAR(256),
                         IPAddress VARCHAR(256),
						 exp INT,
						 TimeCreated TIMESTAMP,
                         CurrentDiamond INT,
						 CurrentGold INT,
                         KEY idx_uid (PcUid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
               uid = str(items[0])
               Account=str(items[1])
               PcName=str(items[2])
               PcLevel=str(items[3])
               ServerID = str(items[4])
               ChannelName=str(items[5])
               LoginDate = str(items[6])
               DeviceID=str(items[7])
               IPAddress=str(items[8])
               Exp=str(items[9])
               TimeCreated=str(items[10])
               CurrentDiamond=str(items[11])
               CurrentGold=str(items[12]).replace("\r","").replace("\n","")

               sa = sensorsanalytics.SensorsAnalytics(consumer)
               distinct_id =str(SensorsanalyticsDdManger.SensorsanalyticsDdManger.distinctPre)+'_'+ uid
               expire_time = LoginDate
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               time_sec_float = time.mktime(d.timetuple())
               properties = {
               'uid' :uid,
               'ServerID' : ServerID,
               '$time' :time_sec_float,
               'LoginChanelID':ChannelName,
               'DeviceID':DeviceID,
               '$ip':IPAddress,
               'Account':Account,
               'CharName':PcName,
               'CharLevel':PcLevel,
               'exp':Exp,
               'TimeCreated':TimeCreated,
               'CurrentDiamond':int(CurrentDiamond),
               'CurrentGold':int(CurrentGold)
               }
               sa.track(distinct_id, 'Login', properties)
               sa.close()
               return 1
        except Exception as e:
            Log.error("Login error code: %s"%(str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1           
        
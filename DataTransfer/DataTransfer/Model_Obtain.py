#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_Obtain(object):
    """description of class"""
    #Id =0
    #PcUid =0
    #Account =""
    #PcName =""
    #PcLevel =0
    #ServerId =0
    #ChanelName =""
    #DateTime =0
    #ObtainWay =0
    #ObtainType=0,
    #OriginalCount =0
    #ObtainCount =0
    #Param=""

    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists ''' + tablename + '''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         PcUid INT NOT NULL DEFAULT '0',
                         Account VARCHAR(256) NOT NULL DEFAULT '',
                         PcName VARCHAR(256) NOT NULL DEFAULT '',
                         PcLevel INT NOT NULL DEFAULT '0',
                         ServerId INT NOT NULL DEFAULT '0',
                         ChanelName VARCHAR(256) NOT NULL DEFAULT '',
                         DateTime TIMESTAMP,
                         ObtainWay VARCHAR(256) NOT NULL DEFAULT '',
                         ObtainType INT NOT NULL DEFAULT '0',
                         CurrentCount INT NOT NULL DEFAULT '0',
                         ObtainCount INT NOT NULL DEFAULT '0',
                         Param VARCHAR(256) NOT NULL DEFAULT '',
                         KEY PcUid (PcUid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into ''' + tablename + ''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql


    def FormatData(self,tablename,arr):
        sql = '''insert into ''' + tablename + ''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
               uid = str(items[0])
               Account = str(items[1])
               PcName=str(items[2])
               PcLevel = str(items[3])
               ServerID = str(items[4])
               ChannelName = str(items[5])
               DateTime = str(items[6])
               ObtainWay=str(items[7])
               ObtainType=str(items[8])
               CurrentCount=str(items[9])
               ObtainCount=str(items[10]).replace("\r","").replace("\n","")

               sa = sensorsanalytics.SensorsAnalytics(consumer)
               distinct_id = str(SensorsanalyticsDdManger.SensorsanalyticsDdManger.distinctPre) + '_' + uid
               expire_time = DateTime
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               time_sec_float = time.mktime(d.timetuple())
               properties = {
               'uid' :uid,
               'ServerID' : ServerID,
               '$time' :time_sec_float,
               'ChanelID':ChannelName,
               'Account':Account,
               'CharName':PcName,
               'CharLevel':PcLevel,
               'ObtainWay':ObtainWay,
               'ObtainType':ObtainType,
               'CurrentCount':CurrentCount,
               'ObtainCount':ObtainCount
               }
               sa.track(distinct_id, 'Obtain', properties)
               sa.close()
               return 1
        except Exception as e:
            Log.error("Obtain error code: %s" % (str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1



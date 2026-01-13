#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_GameComment(object):
    """description of class"""

    #Id =0
    #Uid =0
    #Time =""

    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         Uid INT(11) NOT NULL DEFAULT '0',
                         Time TIMESTAMP NOT NULL DEFAULT '',
                         ThumbsUp INT NOT NULL DEFAULT '0',
                         KEY Uid (Uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s)'''
        return sql


    def FormatData(self,tablename,arr):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s)'''
        return sql
    def sendSSNormal(self,consumer,items):
        try:
               uid = str(items[0])
               Time = str(items[1])
               thumbsUp = str(items[2])

               sa = sensorsanalytics.SensorsAnalytics(consumer)
               distinct_id = str(SensorsanalyticsDdManger.SensorsanalyticsDdManger.distinctPre) + '_' + uid
               expire_time = Time
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               time_sec_float = time.mktime(d.timetuple())
               properties = {
               'uid' :uid,
               '$time' :time_sec_float,
               'ThumbsUp':thumbsUp,
               }
               sa.track(distinct_id, 'GameComment', properties)
               sa.close()
               return 1
        except Exception as e:
            Log.error("GameComment error code: %s" % (str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1  
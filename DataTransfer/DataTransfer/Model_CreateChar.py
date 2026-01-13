#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_CreateChar(object):
    """description of class"""

    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT,
                         ServerID INT,
                         AccountName VARCHAR(256),
                         RoleName VARCHAR(256),
                         RoleCreatedDate TIMESTAMP,
                         ChannelName VARCHAR(127),
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
           uid = str(items[0])
           ServerID = str(items[1])
           AccountName=str(items[2])
           RoleName = str(items[3])
           RoleCreatedDate=str(items[4])
           ChannelName=str(items[5]).replace("\r","").replace("\n","")

           sa = sensorsanalytics.SensorsAnalytics(consumer)
           distinct_id =str(SensorsanalyticsDdManger.SensorsanalyticsDdManger.distinctPre)+'_'+ uid
           expire_time = RoleCreatedDate.replace("\n","").replace("\r","")
           d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
           time_sec_float = time.mktime(d.timetuple())
           properties = {
           'uid' :uid,
           'ServerID' : ServerID,
           'AccountName':AccountName,
           'RoleName':RoleName,
           '$time':time_sec_float,
           'ChannelName':ChannelName
           }
           sa.track(distinct_id, 'CreateChar', properties)
           sa.close()
           return 1
        except Exception as e:
            Log.error("CreateChar error code: %s"%(str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
               return -1

        
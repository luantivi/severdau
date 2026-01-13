#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_Task(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
		#uid|帐号名|角色名|等级|服务器id|渠道名|获取时间秒|任务
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         PcUid INT NOT NULL DEFAULT '0',
                         Account VARCHAR(256) NOT NULL DEFAULT '',
                         PcName VARCHAR(256) NOT NULL DEFAULT '',
                         PcLevel INT NOT NULL DEFAULT '0',
                         ServerId INT NOT NULL DEFAULT '0',
                         ChanelName VARCHAR(256) NOT NULL DEFAULT '',
                         TaskStartDate TIMESTAMP,
						 TaskID INT,
                         KEY idx_uid (PcUid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

              
    def sendSSNormal(self,consumer,items):
        try:
           uid = str(items[0])
           AccountName = str(items[1])
           PcName=str(items[2])
           PcLevel=str(items[3])
           ServerId=str(items[4])
           ChannelName=str(items[5])
           TaskStartDate=str(items[6])
           TaskID = str(items[7]).replace("\r","").replace("\n","")
           sa = sensorsanalytics.SensorsAnalytics(consumer)
           distinct_id =str(SensorsanalyticsDdManger.SensorsanalyticsDdManger.distinctPre)+'_'+ uid
           expire_time = TaskStartDate
           d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
           time_sec_float = time.mktime(d.timetuple())
           properties = {
           'uid' :uid,
           'ServerID' : ServerId,
           'Account':AccountName,
           'CharName':PcName,
           'CharLevel':PcLevel,
           'ChannelName':ChannelName,
           'TaskID':TaskID,
           '$time':time_sec_float,
           }
           sa.track(distinct_id, 'Task', properties)
           sa.close()
           return 1
        except Exception as e:
           Log.error("Task error code: %s"%(str(e)))
           if '10060' in str(str(e)):
              return 10060
           else:
              return -1


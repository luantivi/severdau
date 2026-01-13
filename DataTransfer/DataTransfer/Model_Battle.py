#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_Battle(object):
    """description of class"""
    #Id =0
    #PcUid =0
    #Account =""
    #PcName =""
    #PcLevel =0
    #ServerId =0
    #ChanelName =""
    #EndTime =0
    #BattleType =0
    #LadderLevel=0,
    #BattleResult =0
    #BattleTime =0
    #VedioName=""
    #Heros =""
    #Skills = ""
    #Param =""

    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists ''' + tablename + '''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         PcUid INT NOT NULL DEFAULT '0',
                         Account VARCHAR(256) NOT NULL DEFAULT '',
                         PcName VARCHAR(256) NOT NULL DEFAULT '',
                         PcLevel INT NOT NULL DEFAULT '0',
                         ServerId INT NOT NULL DEFAULT '0',
                         ChanelName VARCHAR(256) NOT NULL DEFAULT '',
                         BattleEndTime TIMESTAMP,
                         BattleType INT NOT NULL DEFAULT '0',
                         LadderLevel INT NOT NULL DEFAULT '0',
                         BattleResult INT NOT NULL DEFAULT '0',
                         BattleTime INT NOT NULL DEFAULT '0',
                         VedioName VARCHAR(256) NOT NULL DEFAULT '',
                         Invite VARCHAR(256) NOT NULL DEFAULT '',
                         Heros VARCHAR(256) NOT NULL DEFAULT '',
                         Skills VARCHAR(256) NOT NULL DEFAULT '',
                         Param VARCHAR(256) NOT NULL DEFAULT '',
                         KEY PcUid (PcUid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into ''' + tablename + ''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql


    def FormatData(self,tablename,arr):
        sql = '''insert into ''' + tablename + ''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
               uid = str(items[0])
               AccountName = str(items[1])
               PcName = str(items[2])
               PcLevel = str(items[3])
               ServerID = str(items[4])
               ChannelName = str(items[5])
               BattleEndTime = str(items[6])
               BattleType = str(items[7])
               LadderLevel = str(items[8])
               BattleResult = str(items[9])
               BattleTime = str(items[10])
               VedioName=str(items[11])
               Invite=str(items[12])
               Heros = str(items[13])
               Skills = str(items[14])
               Param = str(items[15]).replace("\r","").replace("\n","")
               result = ""
               if BattleResult == "1":
                   result = "win"
               elif BattleResult == "2":
                   result = "fail"
               else:
                   result = "tie"
               
               HeroList = Heros.split(":")
               SkillList = Heros.split(":")

               sa = sensorsanalytics.SensorsAnalytics(consumer)
               distinct_id = str(SensorsanalyticsDdManger.SensorsanalyticsDdManger.distinctPre) + '_' + uid
               expire_time = BattleEndTime
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               time_sec_float = time.mktime(d.timetuple())
               properties = {
               'uid' :uid,
               'ServerID' : ServerID,
               '$time' :time_sec_float,
               'ChannelName':ChannelName,
               'AccountName':AccountName,
               'CharName':PcName,
               'CharLevel':PcLevel,
               'result':result,
               'heroList':HeroList,
               'skillList':SkillList,
               'battleTime':BattleTime,
               'ladderLevel':LadderLevel,
               'battleType':BattleType,
               'vedioName':VedioName,
               'invite':Invite,
               'Param':Param
               }
               sa.track(distinct_id, 'BattleInfo', properties)
               sa.close()
               return 1
        except Exception as e:
            Log.error("Battle error code: %s" % (str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1  



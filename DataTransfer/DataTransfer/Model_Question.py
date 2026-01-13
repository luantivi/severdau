#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_Question(object):
    """description of class"""
    #//uid|accountName|charName|charLevel|server.MainId|channelName|yyyy-MM-dd HH:mm:ss|aliveDays|QuestionId|QuestionnaireId|Answer|Answers|Input
    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists ''' + tablename + '''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         PcUid INT NOT NULL DEFAULT '0',
                         Account VARCHAR(256) NOT NULL DEFAULT '',
                         PcName VARCHAR(256) NOT NULL DEFAULT '',
                         PcLevel INT NOT NULL DEFAULT '0',
                         ServerId INT NOT NULL DEFAULT '0',
                         ChanelName VARCHAR(256) NOT NULL DEFAULT '',
                         CompleteTime TIMESTAMP,
                         LifeTime INT NOT NULL DEFAULT '0',
                         QuestionId INT NOT NULL DEFAULT '0',
                         QuestionnaireId INT NOT NULL DEFAULT '0',
                         Answer VARCHAR(256) NOT NULL DEFAULT '',
                         Answers VARCHAR(256) NOT NULL DEFAULT '',
                         Input VARCHAR(256) NOT NULL DEFAULT '',
                         QuestionType VARCHAR(127) NOT NULL DEFAULT '',
                         KEY PcUid (PcUid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into ''' + tablename + ''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql


    def sendSSNormal(self,consumer,items):
        try:
               uid = str(items[0])
               AccountName = str(items[1])
               PcName = str(items[2])
               PcLevel = str(items[3])
               ServerID = str(items[4])
               ChannelName = str(items[5])
               CompleteTime = str(items[6])
               LifeTime = str(items[7])
               QuestionId = str(items[8])
               QuestionnaireId = str(items[9])
               Answer = str(items[10])
               Answers=str(items[11])
               Input = str(items[12])
               QuestionType = str(items[13]).replace("\r","").replace("\n","")
               realAnswers=Answers.split(":")
               sa = sensorsanalytics.SensorsAnalytics(consumer)
               distinct_id = str(SensorsanalyticsDdManger.SensorsanalyticsDdManger.distinctPre) + '_' + uid
               expire_time = CompleteTime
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
               'LifeTime':LifeTime,
               'CompleteTime':CompleteTime,
               'QuestionId':QuestionId,
               'QuestionnaireId':QuestionnaireId,
               'Answer':Answer,
               'Answers':realAnswers,
               'QuestionType':QuestionType
               }
               sa.track(distinct_id, 'Question', properties)
               sa.close()
               return 1
        except Exception as e:
            Log.error("Question error code: %s" % (str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1  


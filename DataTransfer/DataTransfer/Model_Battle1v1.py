#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_Battle1v1(object):
    """description of class"""

    def getCreateTableSql(self,tablename):
        #sql = '''create table if not exists '''+tablename+'''(
        #                 HeroTrituple VARCHAR(127)  PRIMARY KEY,
        #                 tri_count int not null default '0',
        #                 KEY `tri_id` (HeroTrituple)
        #                 )'''
        sql='''create table if not exists '''+tablename+'''(
                        Id INT PRIMARY KEY AUTO_INCREMENT,
                        battleInfo VARCHAR(256)
                        )'''
        return sql
        
    def getInsertSql(self,tablename):
        #sql = '''insert into '''+tablename+''' values(%s,%s) ON DUPLICATE KEY UPDATE tri_count=tri_count+1'''
        sql='''insert into '''+tablename+''' values(NULL,%s) '''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
               item = str(items[0])
               realitems=item.split("_");
               win=realitems[0]
               lose=realitems[1]
               result=realitems[2]
               trackingTime=realitems[3].replace("\r","").replace("\n","")

               winHeros_Skills=win.split("-")
               winheros=winHeros_Skills[0]
               winskills=winHeros_Skills[1]
               winHeroList = winheros.split(":")
               winSkillList = winskills.split(":")

               loseHeros_Skills=lose.split("-")
               loseheros=loseHeros_Skills[0]
               loseskills=loseHeros_Skills[1]
               loseHeroList = loseheros.split(":")
               loseSkillList = loseskills.split(":")

               expire_time = trackingTime
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               dateNow = time.mktime(d.timetuple())

               sa = sensorsanalytics.SensorsAnalytics(consumer)
               distinct_id ='0000_00'
               if result=="tie":
                   properties = {
                   '$time': dateNow,
                   'result':"tie",
                   'heroList':winHeroList,
                   'skillList':winSkillList,
                   }
                   sa.track(distinct_id, 'Battle1v1', properties)

                   properties2 = {
                   '$time': dateNow,
                   'result':"tie",
                   'heroList':loseHeroList,
                   'skillList':loseSkillList,
                   }
                   sa.track(distinct_id, 'Battle1v1', properties2)
               else :
                   properties = {
                   '$time': dateNow,
                   'result':"win",
                   'heroList':winHeroList,
                   'skillList':winSkillList,
                   }
                   sa.track(distinct_id, 'Battle1v1', properties)

                   properties2 = {
                   '$time': dateNow,
                   'result':"fail",
                   'heroList':loseHeroList,
                   'skillList':loseSkillList,
                   }
                   sa.track(distinct_id, 'Battle1v1', properties2)
               sa.close()
               return 1
        except Exception as e:
            Log.error("Battle1v1 error code: %s" % (str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1 


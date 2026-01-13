#coding=utf-8
import sensorsanalytics
import datetime,time
import Log
import SensorsanalyticsDdManger
class Model_Battle2v2(object):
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
               win1=realitems[0]
               win2=realitems[1]
               lose1=realitems[2]
               lose2=realitems[3]
               result=realitems[4]
               trackingTime=realitems[5].replace("\r","").replace("\n","")

               winHeros_Skills1=win1.split("-")
               winheros1=winHeros_Skills1[0]
               winskills1=winHeros_Skills1[1]
               winHeroList1 = winheros1.split(":")
               winSkillList1 = winskills1.split(":")

               winHeros_Skills2=win2.split("-")
               winheros2=winHeros_Skills2[0]
               winskills2=winHeros_Skills2[1]
               winHeroList2 = winheros2.split(":")
               winSkillList2 = winskills2.split(":")

               loseHeros_Skills1=lose1.split("-")
               loseheros1=loseHeros_Skills1[0]
               loseskills1=loseHeros_Skills1[1]
               loseHeroList1 = loseheros1.split(":")
               loseSkillList1 = loseskills1.split(":")

               loseHeros_Skills2=lose2.split("-")
               loseheros2=loseHeros_Skills2[0]
               loseskills2=loseHeros_Skills2[1]
               loseHeroList2 = loseheros2.split(":")
               loseSkillList2 = loseskills2.split(":")

               expire_time = trackingTime
               d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
               dateNow = time.mktime(d.timetuple())

               sa = sensorsanalytics.SensorsAnalytics(consumer)
               distinct_id ='0000_00'

               if result=="tie":
                   properties1 = {
                   '$time': dateNow,
                   'result':"tie",
                   'heroList':winHeroList1,
                   'skillList':winSkillList1,
                   }
                   sa.track(distinct_id, 'Battle2v2', properties1)

                   properties2 = {
                   '$time':dateNow,
                   'result':"tie",
                   'heroList':winHeroList2,
                   'skillList':winSkillList2,
                   }
                   sa.track(distinct_id, 'Battle2v2', properties2)

                   properties3 = {
                   '$time': dateNow,
                   'result':"tie",
                   'heroList':loseHeroList1,
                   'skillList':loseSkillList1,
                   }
                   sa.track(distinct_id, 'Battle2v2', properties3)

                   properties4 = {
                   '$time': dateNow,
                   'result':"tie",
                   'heroList':loseHeroList2,
                   'skillList':loseHeroList2,
                   }
                   sa.track(distinct_id, 'Battle2v2', properties4)
               else :
                   properties1 = {
                   '$time': dateNow,
                   'result':"win",
                   'heroList':winHeroList1,
                   'skillList':winSkillList1,
                   }
                   sa.track(distinct_id, 'Battle2v2', properties1)

                   properties2 = {
                   '$time': dateNow,
                   'result':"win",
                   'heroList':winHeroList2,
                   'skillList':winSkillList2,
                   }
                   sa.track(distinct_id, 'Battle2v2', properties2)

                   properties3 = {
                   '$time': dateNow,
                   'result':"fail",
                   'heroList':loseHeroList1,
                   'skillList':loseSkillList1,
                   }
                   sa.track(distinct_id, 'Battle2v2', properties3)

                   properties4 = {
                   '$time': dateNow,
                   'result':"fail",
                   'heroList':loseHeroList2,
                   'skillList':loseHeroList2,
                   }
                   sa.track(distinct_id, 'Battle2v2', properties4)
               sa.close()
               return 1
        except Exception as e:
            Log.error("Battle2v2 error code: %s" % (str(e)))
            if '10060' in str(str(e)):
               return 10060
            else:
              return -1 
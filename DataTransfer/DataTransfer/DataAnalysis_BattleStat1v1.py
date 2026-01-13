#coding=utf-8
import DBManager
import SensorsanalyticsDdManger
import Log
import Config
import Utils

class DataAnalysis_BattleStat1v1():
     m_tableName = ''
     arr = []
     db = None
     SSdb = None
     Swith = 0
     
     def __init__(self,tablename,arr,swith):
         self.m_tableName = tablename 
         self.arr = arr
         self.db = DBManager.DBManager()
         self.Swith = swith
         self.HeroAnswer={}
         self.SkillAnswer={}
         self.WinHeroAnswer={}
         self.WinSkillAnswer={}
         self.LoseHeroAnswer={}
         self.LoseSkillAnswer={}
         

     def analysis(self):
        items = []
        bRet = 1
        bSSRet = 1
        for i in range(1, len(self.arr)):
            items.append(self.arr[i])
        strLog = '|'.join(self.arr)
        Log.debug("analysis data :\n %s" % strLog)
        if self.db == None:
           Log.error("dbManager is None!")
           bRet = -1
        else:
            bRet = self.db.dbSwitch
            if self.db.dbSwitch == 0 or self.Swith == 2:
                pass
            else:
               try:
                   bRet = self.db.insert(self.m_tableName+"",items)
                   if bRet == 1:
                      Log.debug("db input successed !")
                   elif bRet == -1:
                      Log.error("db input failed: \n   %s" % strLog)
               except Exception as e:
                   Log.error("DataAnalysis_BattleStat1v1.analysis() db error code: %s" % (str(e)))
                   bRet = -1

        self.SSdb = SensorsanalyticsDdManger.SensorsanalyticsDdManger()
        if self.SSdb == None:
           Log.error("SSdbManager is None!")
           bSSRet = -1
        else:
            bSSRet = self.SSdb.ssSwitch
            if self.SSdb.ssSwitch == 0 or self.Swith == 3:
                pass
            else:
                if self.SSdb.ssSwitch == 1:
                   try:
                       bSSRet = self.SSdb.send(self.m_tableName,items)
                       if bSSRet == 1:
                          Log.debug("ssDb input successed !")
                       else:
                          Log.war("ssDb input errcode:  %s" % (str(bSSRet)))
                          Log.war("ssDb input failed:\n  %s" % strLog)
                          Log.war("errline second send begin...")
                          bSSRet = self.SSdb.send(self.m_tableName,items)
                          Log.war("errline second send end...")
                       if bSSRet == -1:
                          Log.error("ssDb input failed: \n  %s" % strLog)
                   except Exception as e:
                       Log.error("DataAnalysis_BattleStat1v1.analysis() SSdb error code: %s" % (str(e)))
                       bSSRet = -1

        if bRet == -1 and bSSRet >= 0:
            return -1   
        if bRet == -1 and bSSRet == -1:
            return -2
        if bSSRet == -1 and bRet >= 0:
            return -3
        elif bRet == 0 and bSSRet == 0:
            return 0 
        else:
            return 1

     def statisticAnalysis(self,itemlist):
        line=""
        line+=itemlist[0]
        winner_loser=line.split("_")
        winner=""+(winner_loser[0])
        loser=""+(winner_loser[1])

        winHeros_Skills=winner.split("-")
        winHero=""+(winHeros_Skills[0])
        winSkill=""+(winHeros_Skills[1])
        winHeroList=winHero.split(":")
        winSkillList=winSkill.split(":")

        #判断赢家数据是否损坏
        if len(winHeroList)<=2 or len(winSkillList)<=2:
            return -4
        winHeroList.sort()
        winSkillList.sort()
        self.coreAnalysis(winHeroList,"win_hero")
        self.coreAnalysis(winSkillList,"win_skill")

        loseHeros_Skills=loser.split("-")
        loseHero=""+(loseHeros_Skills[0])
        loseSkill=""+(loseHeros_Skills[1])
        loseHeroList=loseHero.split(":")
        loseSkillList=loseSkill.split(":")

        #判断输家数据是否损坏
        if len(loseHeroList)<=2 or len(loseSkillList)<=2:
            return -5
        loseHeroList.sort()
        loseSkillList.sort()
        self.coreAnalysis(loseHeroList,"lose_hero")
        self.coreAnalysis(loseSkillList,"lose_skill")
        self.reduceWin_Lose()
        return 0

     def coreAnalysis(self,list,type):
        answer={}
        lenoflist=len(list)
        i=lenoflist-2
        while(i>0):
            j=i
            while(j>0):
                k=j
                while(k>0):
                    key=list[lenoflist-2-i]+"_"+list[lenoflist-1-j]+"_"+list[lenoflist-k]
                    if answer.get(key)!=None :
                        answer[key]+=1
                    else:
                        answer[key]=1
                    k=k-1
                j=j-1
            i=i-1
        if type=="win_hero" :
            self.WinHeroAnswer=answer
        elif type=="win_skill":
            self.WinSkillAnswer=answer
        elif type=="lose_hero":
            self.LoseHeroAnswer=answer
        elif type=="lose_skill":
            self.LoseSkillAnswer=answer

     def reduceWin_Lose(self):
        for key in self.WinHeroAnswer.keys():
            if self.HeroAnswer.get(key)!=None :
                self.HeroAnswer[key]+=1
            else:
                self.HeroAnswer[key]=1
        for key in self.LoseHeroAnswer.keys():
            if self.HeroAnswer.get(key)!=None :
               self.HeroAnswer[key]+=1
            else:
                self.HeroAnswer[key]=1

        for key in self.WinSkillAnswer.keys():
            if self.SkillAnswer.get(key)!=None :
                self.SkillAnswer[key]+=1
            else:
                self.SkillAnswer[key]=1
        for key in self.LoseSkillAnswer.keys():
            if self.SkillAnswer.get(key)!=None :
                self.SkillAnswer[key]+=1
            else:
                self.SkillAnswer[key]=1
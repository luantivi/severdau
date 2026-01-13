#coding=utf-8
import os
import re  
import sys 
import Mark
from Common import Log
from Common import Utils
import DataFactory
import DBManager
import Config
import CmgeAnalyticsDbManager
import base64
import datetime
from datetime import timedelta

class Func:
    db = None
    cmgeDb = None
    tableName = ""
    dbSwitch = 1
    cmgeSwich = 1
    logPath = ""
    backupPath = ""
    errPath = ""
    channel = ""
    #snapshotDic = {}

    def __init__(self):
        self.db = DBManager.DBManager()
        if self.db == None:
           Log.error("dbManager is None!")
        else:
           if self.db.DBconnect():
              self.dbSwitch = self.db.dbSwitch
           else:
              pass
        self.cmgeDb = CmgeAnalyticsDbManager.CmgeAnalyticsDdManager()
        if self.cmgeDb == None:
           Log.error("SSdbManager is None!")
        else:
           self.cmgeDb.cmgeDBconnect()
           self.ssSwich = self.cmgeDb.cmgeSwitch
        
        config = Config.Config()
        if config == None:
           Log.error("Config is None!")
        else:
           config.SetConfigPath("")
           constconfig = config.loadConstConfig()
           self.logPath = constconfig["log_path"]
           self.backupPath = constconfig["backup_path"]
           self.errPath = constconfig["err_path"]
           self.channel = constconfig["channel"]
           #self.snapshotDic = config.getSnapshotConfig()
        pass

    def Run(self):

        if self.cmgeSwich == 0 and self.dbSwitch == 0:
           Log.war("No Function is running!Please check 'config.ini' to open switch!")
           pass
        else:
            list = Utils.GetFileList(self.logPath,[])
            count = len(list)
            if len(list) > 0:
               Log.info(">>>Run")
               Log.info("find %s files" % (count))
            else:
               Log.info("%s is empty" % (self.logPath))
               return         
            for e in list:
                   if os.path.isfile(e) and ('.now' in e) > 0:
                      pass
                   else:
                       if os.path.isfile(e) and (('.txt' in e) or ('.log' in e)) > 0:
                          #u'D:\\Src\\MCWY_30001_1_CONSUME_2016-11-01-21-20.log'
                          nA = e.rfind('\\') + 1
                          strA = e[nA:-10]
                          nReadReturn = self.ReadFile(e)
                          if nReadReturn > 0:
                              desPath = self.backupPath + '\\' + strA
                              if not os.path.exists(desPath):
                                 os.makedirs(desPath)
                              else:
                                 pass
                              if os.system("copy %s %s" % (e,desPath)) == 0:
                                 os.remove(e)
                                 Mark.deleteMark()
                              else:
                                  pass
                          elif nReadReturn < 0:
                              errDir = self.errPath + '\\' + strA
                              if not os.path.exists(errDir):
                                 os.makedirs(errDir)
                              else:
                                  pass
                              if os.system("copy %s %s" % (e,errDir)) == 0:
                                 os.remove(e)
                              else:
                                  pass
                              pass
                          elif nReadReturn == 0:
                              Log.war("No Function is running!Please check 'config.ini' to open switch!")
                              pass
                       else:
                           pass
            Log.info(">>>Stop")

    def getDayTableName(self,fileName):
        time = fileName.split('_')[-1].split('.')[0][:10].replace("-","_");
        formatName= fileName.replace("-","_");
        arr = formatName.split('_')
        return arr[3]+ "_"+time;

        #Log.info("getDayTableName is %s " % (len(arr)))
        #if len(arr)>6:
        #    return arr[5].split("-")[1]+ "_"+ arr[6][:10].replace("-","_")
        #elif len(arr)>5:
        #    return arr[4].split("-")[1]+ "_"+ arr[5][:10].replace("-","_")
        #else:
        #    return arr[2].split("-")[1]+ "_"+ arr[3][:10].replace("-","_")

    def getMonthTableName(self,arr):
        return arr[3] + "_" + arr[4][:7].replace("-","_")

    def getErrLogTableName():
        pass

    def AnalysisData(self,name,index,line):
        temps = bytes(line)
        strline = temps#.decode('utf8')
        path = str(name)
        val = str(index)
        if (index % 20000 == 0):
            CmgeAnalyticsDbManager.CmgeAnalyticsDdManager().RefreshTGAnalytics()
        #if (index>10000):
        #    CmgeAnalyticsDbManager.CmgeAnalyticsDdManager.RefreshTGAnalytics()
        nA = path.rfind('\\') + 1
        strHead = path[nA:]
        curtime = Utils.GetCurTime()
        arr = [path,val,curtime]
        swith = 0
        if 'errMark' in name:
           tempdata = strline.split('<>>>')
           strline = tempdata[2]
           if 'errMark_ss' in name:
               self.tableName = tempdata[1]
               swith = 2 #ss error only
           elif 'errMark_db' in name:
               self.tableName = tempdata[1]
               swith = 3 #db error only
           else:
               self.tableName = tempdata[1]
               swith = 1 #both error
               pass
           
        data =strline.replace('\n', '').replace('\r', '')
        pro = DataFactory.DataFactory(self.tableName,str(data),swith)

        nFlag = pro.work()
        if nFlag == 1:
           Mark.setMark(arr)
        if nFlag == -1:
           Mark.setErrMark_db(self.tableName,strHead,strline)
        elif nFlag == -2:
            Mark.setErrMark(self.tableName,strHead,strline)
        elif nFlag == -3:
            Mark.setErrMark_ss(self.tableName,strHead,strline)
        elif nFlag == 0:
           pass

        return nFlag    

    def InitTables(self):
        if self.dbSwitch != 1:
            return

        tables = [];
        tablesExist = [];
        time = datetime.date.today();
        for i in range(0, 2):
            curday = time+timedelta(days = i);
            tables.append('LOGIN'+'_'+self.GetTimeStr(curday.year, curday.month, curday.day))
            tables.append('LOGOUT'+'_'+self.GetTimeStr(curday.year, curday.month, curday.day))
            tables.append('SHOP'+'_'+self.GetTimeStr(curday.year, curday.month, curday.day))
            tables.append('ITEMPRODUCE'+'_'+self.GetTimeStr(curday.year, curday.month, curday.day))
            tables.append('ITEMCONSUME'+'_'+self.GetTimeStr(curday.year, curday.month, curday.day))
            tables.append('OBTAINCURRENCY'+'_'+self.GetTimeStr(curday.year, curday.month, curday.day))
            tables.append('CONSUMECURRENCY'+'_'+self.GetTimeStr(curday.year, curday.month, curday.day))
            tables.append('RECHARGE'+'_'+self.GetTimeStr(curday.year, curday.month, curday.day))

        for name in tables:
            self.db.createTable(name);
            pass

        pass

    def GetTimeStr(self, year, month, day):
        monthStr = str(month)
        dayStr = str(day)
        if month<10:
            monthStr = '0'+monthStr
        if day<10:
            dayStr = '0'+dayStr
        return str(year)+'_'+str(monthStr)+'_'+ str(dayStr)
        pass

    def ReadFile(self,dir):
        nReturn = 1
        file_object = open(dir,'rb')
        try:
           name = file_object.name
           nIndex = name.find('errMark')
           if nIndex > 0 :
              self.tableName = name[nIndex:]
              pass
           else:          
              fileName = name.split('\\')[-1]
              self.tableName =  self.getDayTableName(fileName)

           index = 0

           CmgeAnalyticsDbManager.CmgeAnalyticsDdManager().RefreshTGAnalytics()
           arrMark = Mark.readMark()
          
           if len(arrMark) == 3:
                try:
                    if name in arrMark[0]:
                        for line in file_object:
                          index+=1
                          if index > int(arrMark[1]):
                             nRe = self.AnalysisData(name,index,line)
                             if nRe < 0:
                                nReturn = nRe
                          else:
                             pass
                    else:
                         pass
                except Exception as e:
                    nReturn = -1
                    Log.error("ReadFile error code: %s" % (str(e)))
           else:
                try:
                 for line in file_object:
                     index+=1
                     nR = self.AnalysisData(name,index,line)
                     if nR < 0:
                        nReturn = nR
                except Exception as e:
                    nReturn = -1
                    Log.error("ReadFile error code: %s" % (str(e)))
        
           index = 0
           CmgeAnalyticsDbManager.CmgeAnalyticsDdManager().RefreshTGAnalytics()
           return nReturn
        finally:
           Log.debug("Close File:\n%s" % (dir))
           if file_object == None:
             pass
           else:
              file_object.close()
           


   
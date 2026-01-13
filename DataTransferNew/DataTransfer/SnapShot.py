#coding=utf-8
import os
import re  
import sys 
import copy
import Mark
from Common import Utils
from Common import Log
import DataFactory
import DBManager
import Config
import CmgeAnalyticsDbManager
import DBConnecters

class SnapShot(object):
    db=None
    cmgeDb=None
    tableName = ""
    dbSwitch = 1
    cmgeSwich =1
    logPath =""
    backupPath=""
    errPath=""
    snapshotDic={}
    dbs=[]
    initdbs=[]

    def __init__(self):
        config=Config.Config()
        dbconfig=config.getSnapshotConfig()
        for k,item in dbconfig:
            db=DBConnecters.DBConnecter(item,False)
            db.DBconnect()
            self.initdbs.append(db)

        for item in self.initdbs:
            dbnames=item.showDatabases()
            for temp in dbnames:
                #judge like gamedb_1001
                match=re.match(r'^gamedb_\d{4}$',temp)
                if(match):
                    tempConfig={}
                    tempConfig=item.getConfig()
                    tempConfig["db"]=match.group()
                    tempdb=DBConnecters.DBConnecter(tempConfig,True)
                    self.dbs.append(tempdb)

        self.SSdb = CmgeAnalyticsDbManager.CmgeAnalyticsDdManager()
        if self.cmgeDb == None:
           Log.error("SSdbManager is None!")
        else:
            if(not self.cmgeDb.checkConnected()):
               self.cmgeDb.SSDBconnect()
        pass

    def reInit(self):
        self.initdbs=[]
        self.dbs=[]

        config=Config.Config()
        dbconfig=config.getSnapshotConfig()
        for k,item in dbconfig:
            db=DBConnecters.DBConnecter(item,False)
            db.DBconnect()
            self.initdbs.append(db)

        for item in self.initdbs:
            dbnames=item.showDababases()
            for temp in dbnames:
                #judge like gamedb_1001
                match=re.match(r'^gamedb_\d{4}$',temp)
                if(match):
                    tempConfig={}
                    tempConfig=item.getConfig()
                    tempConfig["db"]=match.group()
                    tempdb=DBConnecters.DBConnecter(tempConfig,True)
                    self.dbs.append(tempdb)

    def Run(self):
            
        for item in self.dbs:
            try:
                data=self.GetDatas(item)
                self.analysis(data)
            except Exception as e:
                Log.war("db %s analysis with exception %s" % (item.getName(),e))

        pass

    def GetDatas(self,db):
        return db.query()
        pass

    def analysis(self,items):
        if self.cmgeDb.cmgeSwitch ==1:
            try:
                bSSRet=self.cmgeDb.sendSnapshot(items)
                if bSSRet==1:
                    Log.debug("ssDb snapshot input successed !")
                else:
                    Log.war("ssdb sanpshot input failed!")
        pass



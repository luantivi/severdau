#coding=utf-8
import sys
import copy
import pymysql
import MySql
import Config
from Common import Log

class DBConnecter(object):
    db = None
    dbSwitch = 1
    name=''
    def __init__(self,db,useDictCurser):
        self.dbinfo=db
        self.useDictCurser=useDictCurser
        self.name=dbinfo['db']
        pass
       
    def DBconnect(self):
        dbinfo["port"] = int(dbinfo["port"])
        if self.dbSwitch == 1:
            try:
                Log.info("DB is ready to connect,please wait...!")
                if(self.useDictCurser):
                    self.db = MySql.MySql(dbinfo,pymysql.cursors.DictCursor)
                else:
                    self.db = MySql.MySql(dbinfo)
                if self.db == None:
                    return False
                else:
                    Log.info("DB " + dbinfo["db"] + " is connected success !")
                    return True
            except Exception as e:
                Log.error("Mqsql error code: %s" % (str(e.args)))
                return False
        else:
           self.db = None
           Log.war("DB switch is not 1")
        return True

    def getName(self):
        return self.name

    def getConfig(self):
        return copy.deepcopy(self.dbinfo)

    def query(self):
        charDic={}
        pass

    def showDatabases(self):
        return self.db.query("show databases;")
        pass

    def queryAllCharacter(self):
        return self.db.queryall("select * from character")
        pass

    def queryCharacterResource(self):
        return self.db.queryall("select * from character_resource")
        pass

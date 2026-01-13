#coding=utf-8
import os
import sys
current_dir = os.path.dirname(os.path.abspath(__file__))
sys.path.append(current_dir)
import MySql
import Config
from Common import Log
import Model.Model_CreateChar
import Model.Model_Login
import Model.Model_Logout
import Model.Model_Recharge
import Model.Model_Task
import Model.Model_Online
import Model.Model_Activite
import Model.Model_CurrencyObtain
import Model.Model_CurrencyConsume
import Model.Model_ItemConsume
import Model.Model_ItemObtain
import Model.Model_Shop
import Model.Model_Recruit
import Model.Model_RingReplace
import Model.Model_BoneReplace
import Model.Model_EquipmentReplace
import Model.Model_Equipment

import Model.Model_Checkpoint
import Model.Model_Activity
import Model.Model_Develop


class DBsingle(object):    
    _state = {}  
    def __new__(cls, *args, **kw):    
        ob = super(DBsingle, cls).__new__(cls, *args, **kw)    
        ob.__dict__ = cls._state    
        return ob   

class DBManager(DBsingle):
    db = None
    dbSwitch = 1
    dbDic = {}
    def __init__(self):
        pass
       
    def DBconnect(self):
        config = Config.Config()
        dbconfig = config.loadDbConfig()
        self.dbName = dbconfig["db"]
        dbconfig["port"] = int(dbconfig["port"])
        self.dbSwitch = config.getdbSwitch()
        if self.dbSwitch == 1:
            try:
                Log.info("DB is ready to connect,please wait...!")
                self.db = MySql.MySql(dbconfig)
                if self.db == None:
                    return False
                else:
                    Log.info("DB is connected success !")
                    return True
            except Exception as e:
                Log.error("Mqsql error code: %s" % (str(e.args)))
                return False
        else:
           self.db = None
           Log.war("DB switch is not 1")
        return True
          
    def createTable(self,tablename):
        if tablename == '':
            return 1
        arr = tablename.split('_')
        type = arr[0]
        try:
          calculation = {
                          'LOGIN':lambda:self.getCreateSqlLogin(tablename), 
                          'LOGOUT':lambda:self.getCreateSqlLogout(tablename), 
                          'SHOP' :lambda:self.getCreateSqlShop(tablename),       #商店
                          'ITEMPRODUCE' :lambda:self.getCreateSqlItemObtain(tablename), #物品获取
                          'ITEMCONSUME' :lambda:self.getCreateSqlItemConsume(tablename), #物品获取
                          'OBTAINCURRENCY':lambda:self.getCreateSqlObtainCurrency(tablename),
                          'CONSUMECURRENCY':lambda:self.getCreateSqlConsumeCurrency(tablename),
                          'RECHARGE':lambda:self.getCreateSqlRecharge(tablename), 

                          #'LOGOUT':lambda:self.getCreateSqlLogout(tablename), 
                          #'CREATECHAR':lambda:self.getCreateSqlCreateChar(tablename),
                          #'TASK':lambda:self.getCreateSqlTask(tablename), 
                          #'ONLINE':lambda:self.getCreateSqlOnline(tablename),
                          
                          #'ACTIVITE':lambda:self.getCreateSqlActivite(tablename), 
                          #'OBTAINCURRENCY':lambda:self.getCreateSqlObtainCurrency(tablename),
                          #'CHECKPOINT':lambda:self.getCreateSqlCheckPoint(tablename),
                          #'DEVELOP':lambda:self.getCreateSqlDevelop(tablename),
                          #'ACTIVITY':lambda:self.getCreateSqlActivity(tablename),

                          #'RECRUIT' :lambda:self.getCreateSqlRecruit(tablename),       #抽卡
                          #'RINGREPLACE' :lambda:self.getCreateSqlRingReplace(tablename),  #魂环替换
                          #'BONEREPLACE' :lambda:self.getCreateSqlBoneReplace(tablename),  #魂环替换
                          #'EQUIPMENTREPLACE' :lambda:self.getCreateSqlEquipmentReplace(tablename),    #魂环替换
                          #'EQUIPMENT':lambda:self.getCreateSqlEquipment(tablename),    #装备强化

                          #'CONSUME':lambda:self.getCreateSqlConsume(tablename), 
                          #'OBTAIN':lambda:self.getCreateSqlObtain(tablename), 
                          #'ENTERMAP':lambda:self.getCreateSqlEntermap(tablename), 
                          #'QUITMAP':lambda:self.getCreateSqlQuitmap(tablename), 
                          #'LISTENCHAT':lambda:self.getCreateSqlListenChat(tablename),
                          #'ARENA':lambda:self.getCreateSqlArena(tablename),
                          #'BATTLESTAT1V1':lambda:self.getCreateSqlBattleStat1v1(tablename),                          
                          ##'BATTLE':lambda:self.getCreateSqlBattle(tablename),
                          #'COMMENT':lambda:self.getCreateSqlComment(tablename),
                          #'TIPOFF':lambda:self.getCreateSqlTipoff(tablename),
                          #'SUGGEST':lambda:self.getCreateSqlSuggest(tablename),
						  #'CREATEACCOUNT':lambda:self.getCreateSqlCreateAccount(tablename),
                          #'BATTLESTAT2V2':lambda:self.getCreateSqlBattleStat2v2(tablename),
                          #'QUESTION':lambda:self.getCreateSqlQuestion(tablename),
                          #'GAMECOMMENT':lambda:self.getCreateSqlGameComment(tablename),
                          }
          if not calculation.has_key(type):
              return 1
          sql = calculation[type]() 
          if self.dbSwitch == 1:
              self.checkTable(tablename)
              if(not self.dbDic.has_key(tablename)):
                  result = self.db.query(sql)
                  if(result == -8):
                      self.dbDic[tablename] = 1
              return 1
          else:
             Log.war("DB switch is not 1")
             return 0
        except Exception as e:
            Log.error("DBManager get CreateSql error code: %s" % (str(e)))
            return -1
        #if result == False:
        #    print("create return false");

    #检查表存不存在
    def checkTable(self, tablename):
        if self.dbSwitch == 1:
              if(not self.dbDic.has_key(tablename)):
                  result = self.db.query("select * from information_schema.tables where TABLE_SCHEMA='"+self.dbName+"' and table_name ='"+tablename+"'")
                  if(result == 1):
                      self.dbDic[tablename] = 1
        pass

    def getCreateSqlLogin(self,tablename):
        model = Model.Model_Login.Model_Login()
        return model.getCreateTableSql(tablename)

    def getCreateSqlLogout(self,tablename):
        model = Model.Model_Logout.Model_Logout()
        return model.getCreateTableSql(tablename)

    def getCreateSqlShop(self,tablename):#商店
        model = Model.Model_Shop.Model_Shop()
        return model.getCreateTableSql(tablename)

    def getCreateSqlItemObtain(self,tablename):#物品获取
        model = Model.Model_ItemObtain.Model_ItemObtain()
        return model.getCreateTableSql(tablename)

    def getCreateSqlItemConsume(self,tablename):#物品消耗
        model = Model.Model_ItemConsume.Model_ItemConsume()
        return model.getCreateTableSql(tablename)

    def getCreateSqlObtainCurrency(self,tablename):
        model = Model.Model_CurrencyObtain.Model_CurrencyObtain()
        return model.getCreateTableSql(tablename)

    def getCreateSqlConsumeCurrency(self,tablename):
        model = Model.Model_CurrencyConsume.Model_CurrencyConsume()
        return model.getCreateTableSql(tablename)

    def getCreateSqlRecharge(self,tablename):
        model = Model.Model_Recharge.Model_Recharge()
        return model.getCreateTableSql(tablename)

    #def getCreateSqlCheckPoint(self,tablename):
    #    tempModel = Model.Model_Checkpoint.Model_Checkpoint()
    #    return tempModel.getCreateTableSql(tablename)

    #def getCreateSqlActivity(self,tablename):
    #    tempModel = Model.Model_Activity.Model_Activity()
    #    return tempModel.getCreateTableSql(tablename)

    #def getCreateSqlDevelop(self,tablename):
    #    tempModel = Model.Model_Develop.Model_Develop()
    #    return tempModel.getCreateTableSql(tablename)

    #def getCreateSqlCreateChar(self,tablename):
    #    tempModel = Model.Model_CreateChar.Model_CreateChar()
    #    return tempModel.getCreateTableSql(tablename)



    #def getCreateSqlActivite(self,tablename):
    #    tempModel = Model.Model_Activite.Model_Activite()
    #    return tempModel.getCreateTableSql(tablename)

    #def getCreateSqlTask(self,tablename):
    #    tempModel = Model.Model_Task.Model_Task()
    #    return tempModel.getCreateTableSql(tablename)

    #def getCreateSqlOnline(self,tablename):
    #    tempModel = Model.Model_Online.Model_Online()
    #    return tempModel.getCreateTableSql(tablename)

    #    return model.getCreateTableSql(tablename)
    #def getCreateSqlRecruit(self,tablename): #抽卡
    #    model = Model.Model_Recruit.Model_Recruit()
    #    return model.getCreateTableSql(tablename)
    #def getCreateSqlRingReplace(self,tablename):#魂环替换
    #    model = Model.Model_RingReplace.Model_RingReplace()
    #    return model.getCreateTableSql(tablename)
    #def getCreateSqlBoneReplace(self,tablename):#魂环替换
    #    model = Model.Model_BoneReplace.Model_BoneReplace()
    #    return model.getCreateTableSql(tablename)
    #def getCreateSqlEquipmentReplace(self,tablename):#魂环替换
    #    model = Model.Model_EquipmentReplace.Model_EquipmentReplace()
    #    return model.getCreateTableSql(tablename)
    #def getCreateSqlEquipment(self,tablename):#装备强化
    #    model = Model.Model_Equipment.Model_Equipment()
    #    return model.getCreateTableSql(tablename)


    def insert(self,tablename,items):
        if tablename=='':
            return 1

        nCreated = self.createTable(tablename)
        if nCreated == -1 or nCreated == 0:
            return nCreated
        arr = tablename.split('_')
        type = arr[0]
        try:
          calculation = {
                          'LOGIN':lambda:self.getInsertSqlLogin(tablename), 
                          'LOGOUT':lambda:self.getInsertSqlLogout(tablename), 
                          'SHOP' :lambda:self.getInsertSqlShop(tablename),       #商店
                          'ITEMPRODUCE' :lambda:self.getInsertSqlItemObtain(tablename), #物品获取
                          'ITEMCONSUME' :lambda:self.getInsertSqlItemConsume(tablename), #物品获取
                          'OBTAINCURRENCY':lambda:self.getInsertSqlObtainCurrency(tablename),
                          'CONSUMECURRENCY':lambda:self.getInsertSqlConsumeCurrency(tablename),
                          'RECHARGE':lambda:self.getInsertSqlRecharge(tablename), 

                          #'CREATECHAR':lambda:self.getInsertSqlCreateChar(tablename), 
                          #'LOGIN':lambda:self.getInsertSqlLogin(tablename), 
                          #'LOGOUT':lambda:self.getInsertSqlLogout(tablename), 
                          #'TASK':lambda:self.getInsertSqlTask(tablename), 
                          #'ONLINE':lambda:self.getInsertSqlOnline(tablename),
                          #'ACTIVITE':lambda:self.getInsertSqlActivite(tablename), 
                          #'OBTAINCURRENCY':lambda:self.getInsertSqlObtainCurrency(tablename),
                          #'CHECKPOINT':lambda:self.getInsertSqlCheckPoint(tablename),
                          #'DEVELOP':lambda:self.getInsertSqlDevelop(tablename),
                          #'ACTIVITY':lambda:self.getInsertSqlActivity(tablename),

                          #'RECRUIT' :lambda:self.getInsertSqlRecruit(tablename),       #抽卡
                          #'RINGREPLACE' :lambda:self.getInsertSqlRingReplace(tablename),  #魂环替换
                          #'BONEREPLACE' :lambda:self.getInsertSqlBoneReplace(tablename),  #魂环替换
                          #'EQUIPMENTREPLACE' :lambda:self.getInsertSqlEquipmentReplace(tablename),    #魂环替换
                          #'EQUIPMENT':lambda:self.getInsertSqlEquipment(tablename),    #装备强化
                          
                          #'CONSUME':lambda:self.getInsertSqlConsume(tablename), 
                          #'OBTAIN':lambda:self.getInsertSqlObtain(tablename), 
                          
                          #'BATTLE':lambda:self.getInsertSqlBattle(tablename),
                          #'COMMENT':lambda:self.getInsertSqlComment(tablename),
                          #'TIPOFF':lambda:self.getInsertSqlTipoff(tablename),
                          #'SUGGEST':lambda:self.getInsertSqlSuggest(tablename),
						  #'CREATEACCOUNT':lambda:self.getInsertSqlCreateAccount(tablename),
                        
                          #'ENTERMAP':lambda:self.getInsertSqlEntermap(tablename), 
                          #'QUITMAP':lambda:self.getInsertSqlQuitmap(tablename), 
                          #'LISTENCHAT':lambda:self.getInsertSqlListenChat(tablename),
                          #'ARENA':lambda:self.getInsertSqlArena(tablename),
                          
                          
                          #'BATTLESTAT1V1':lambda:self.getInsertSqlBattleStat1v1(tablename),
                          #'BATTLESTAT2V2':lambda:self.getInsertSqlBattleStat2v2(tablename),
                          #'QUESTION':lambda:self.getInsertSqlQuestion(tablename),
                          #'GAMECOMMENT':lambda:self.getInsertGameComment(tablename),
                          }

          if not calculation.has_key(type):
              return 1;
          sql = calculation[type]() 

          if self.dbSwitch == 1 :
             id = self.db.insertParam(sql,items)
             if id == False:
                print("insert return false")
                return -1
             return 1
          else:
             Log.war("DB switch is not 1")
             return 0
        except Exception as e:
            Log.error("DBManager get insertSql error code: %s" % (str(e)))
            return -1

    def getInsertSqlActivite(self,tablename):
        model = Model.Model_Activite.Model_Activite()
        sql = model.getInsertSql(tablename)
        return sql

    def getInsertSqlConsumeCurrency(self,tablename):
        model = Model.Model_CurrencyConsume.Model_CurrencyConsume()
        return model.getInsertSql(tablename)

    def getInsertSqlObtainCurrency(self,tablename):
        model = Model.Model_CurrencyObtain.Model_CurrencyObtain()
        return model.getInsertSql(tablename)

    def getInsertSqlCheckPoint(self,tablename):
        model = Model.Model_Checkpoint.Model_Checkpoint()
        return model.getInsertSql(tablename)

    def getInsertSqlDevelop(self,tablename):
        model = Model.Model_Develop.Model_Develop()
        return model.getInsertSql(tablename)

    def getInsertSqlActivity(self,tablename):
        model = Model.Model_Activity.Model_Activity()
        return model.getInsertSql(tablename)

    def getInsertSqlCreateChar(self,tablename):
        model = Model.Model_CreateChar.Model_CreateChar()
        sql = model.getInsertSql(tablename)
        return sql

    def getInsertSqlLogin(self,tablename):
        model = Model.Model_Login.Model_Login()
        sql = model.getInsertSql(tablename)
        return sql

    def getInsertSqlLogout(self,tablename):
        model = Model.Model_Logout.Model_Logout()
        sql = model.getInsertSql(tablename)
        return sql

    def getInsertSqlRecharge(self,tablename):
        model = Model.Model_Recharge.Model_Recharge()
        sql = model.getInsertSql(tablename)
        return sql

    def getInsertSqlTask(self,tablename):
        model = Model.Model_Task.Model_Task()
        sql = model.getInsertSql(tablename)
        return sql

    def getInsertSqlOnline(self,tablename):
        model = Model.Model_Online.Model_Online()
        sql = model.getInsertSql(tablename)
        return sql

    def getInsertSqlItemObtain(self,tablename):#物品获取
        model = Model.Model_ItemObtain.Model_ItemObtain()
        return model.getInsertSql(tablename)
    def getInsertSqlItemConsume(self,tablename):#物品获取
        model = Model.Model_ItemConsume.Model_ItemConsume()
        return model.getInsertSql(tablename)
    def getInsertSqlShop(self,tablename):#商店
        model = Model.Model_Shop.Model_Shop()
        return model.getInsertSql(tablename)
    def getInsertSqlRecruit(self,tablename): #抽卡
        model = Model.Model_Recruit.Model_Recruit()
        return model.getInsertSql(tablename)
    def getInsertSqlRingReplace(self,tablename):#魂环替换
        model = Model.Model_RingReplace.Model_RingReplace()
        return model.getInsertSql(tablename)
    def getInsertSqlBoneReplace(self,tablename):#魂环替换
        model = Model.Model_BoneReplace.Model_BoneReplace()
        return model.getInsertSql(tablename)
    def getInsertSqlEquipmentReplace(self,tablename):#魂环替换
        model = Model.Model_EquipmentReplace.Model_EquipmentReplace()
        return model.getInsertSql(tablename)
    def getInsertSqlEquipment(self,tablename):#装备强化
        model = Model.Model_Equipment.Model_Equipment()
        return model.getInsertSql(tablename)

    def select(self,tablename):
        sql = "select * from " + tablename
        self.db.query(sql)
        result = self.db.fetchAllRows()
        return result

#if __name__ == '__main__':
#    db1 = DBManager()
#    tablename ="testtable22"
#    db1.createTable(tablename)
#    arr1 =("testststst333")
#    arr2 =(0,"testststst","33333")
#    db1.insert(tablename,arr2)
  
#coding=utf-8
import datetime,time
import tgasdk
import Model.Model_Login
import Model.Model_Logout
import Model.Model_CreateChar
import Model.Model_Recharge
import Model.Model_Task
import Model.Model_Online
#import Model.Model_Snapshot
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

import Model.Model_LimitPack
import Model.Model_GodReplace
import Model.Model_God
import Model.Model_WishingWell
import Model.Model_TreasureMap

import Config
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer
class DBSingle(object):    
    _state = {}  
    def __new__(cls, *args, **kw):    
        ob = super(DBSingle, cls).__new__(cls, *args, **kw)
        ob.__dict__ = cls._state    
        return ob   

class CmgeAnalyticsDdManager(DBSingle):
    """description of class"""
    consumer = None
    cmgeSwitch = 1
    connected = False
    channel=""

    def __init__(self):
       
        pass
    
    def cmgeDBconnect(self):
        config = Config.Config()
        ssconfig=config.loadCmgeConfig()
        self.cmgeSwitch = config.getCmgeSwitch()
        constconfig=config.loadConstConfig();
        self.channel=constconfig["channel"]
        if self.cmgeSwitch==1:
           #self.tempconsumer=tgasdk.sdk.AsyncBatchConsumer("http://test:44444/logagent","quanjie-python-sdk")
           self.tempconsumer=tgasdk.sdk.AsyncBatchConsumer(ssconfig["url"],ssconfig["appid"])
           self.consumer=TGAnalytics(self.tempconsumer)
           self.connected=True
        else:
           self.consumer=None
           Log.war("ssDB switch is not 1")

    def checkConnected(self):
        return connected

    def RefreshTGAnalytics(self):
        # self.consumer.flush()
        # self.consumer.close()
        # self.consumer=TGAnalytics(self.tempconsumer)
        return

    def getTga(self):
        return self.tga

    def send(self,tablename,items):
        if self.cmgeSwitch==1:
           arr = tablename.split('_')
           type = arr[0];
           #begin=datetime.datetime.now()
           try:
             calculation  = {
                             'ACTIVITE':lambda:self.sendActivite(items),
                             'CREATECHAR':lambda:self.sendCreateChar(items),
                             'LOGIN':lambda:self.sendLogin(items), 
                             'LOGOUT':lambda:self.sendLogout(items),
                             'ONLINE':lambda:self.sendOnline(items,self.channel),
                             'RECHARGE':lambda:self.sendRecharge(items),
                             'CONSUMECURRENCY':lambda:self.sendCurrencyConsume(items),
                             'OBTAINCURRENCY':lambda:self.sendCurrencyObtain(items),
                             'ACTIVITY':lambda:self.sendActivity(items),
                             'TASK':lambda:self.sendTask(items),
                             'CHECKPOINT':lambda:self.sendCheckpoint(items),
                             'DEVELOP':lambda:self.sendDevelop(items),

                             'ITEMPRODUCE' :lambda:self.sendItemObtain(items), #物品获取
                             'ITEMCONSUME' :lambda:self.sendItemConsume(items), #物品获取
                             'SHOP' :lambda:self.sendShop(items),       #商店
                             'RECRUIT' :lambda:self.sendRecruit(items),       #抽卡
                             'RINGREPLACE' :lambda:self.sendRingReplace(items),  #魂环替换
                             'BONEREPLACE' :lambda:self.sendBoneReplace(items),  #魂环替换
                             'EQUIPMENTREPLACE' :lambda:self.sendEquipmentReplace(items),    #魂环替换
                             'EQUIPMENT':lambda:self.sendEquipment(items),    #装备强化

                             'LIMITPACK':lambda:self.sendLimitPack(items),    #限时礼包
                             'GODREPLACE':lambda:self.sendGodReplace(items),  #神位替换
                             'GOD':lambda:self.sendGod(items),                #神位激活
                             'WISHINGWELL':lambda:self.sendWishingWell(items),    #许愿池
                             'TREASUREMAP':lambda:self.sendTreasureMap(items),    #挖宝事件
                             }
             nflag = calculation[type]() 
             return nflag
           except Exception as e:
              Log.error("ss  send error code : %s"%(str(e)))
              return -1
        else:
           Log.war("ssDB switch is not 1")
           return 0


    #def sendSnapshot(self,items):
    #    model = Model.Model_Snapshot.Model_Snapshot()
    #    return model.sendSSNormal(self.consumer,items)
    #    pass
    
    def sendTest(self,items):    
        return 1

    def sendComment(self,items):
        return 1

    def sendTipOff(self,items):
        return 1

    def sendActivite(self,items):
        model = Model.Model_Activite.Model_Activite()
        return model.sendSSNormal(self.consumer,items)

    def sendCurrencyObtain(self,items):
        model = Model.Model_CurrencyObtain.Model_CurrencyObtain()
        return model.sendSSNormal(self.consumer,items)

    def sendCurrencyConsume(self,items):
        model = Model.Model_CurrencyConsume.Model_CurrencyConsume()
        return model.sendSSNormal(self.consumer,items)

    def sendCheckpoint(self,items):
        model = Model.Model_Checkpoint.Model_Checkpoint()
        return model.sendSSNormal(self.consumer,items)

    def sendActivity(self,items):
        model = Model.Model_Activity.Model_Activity()
        return model.sendSSNormal(self.consumer,items)

    def sendDevelop(self,items):
        model = Model.Model_Develop.Model_Develop()
        return model.sendSSNormal(self.consumer,items)
                 
    def sendCreateChar(self,items):
        consumeModel = Model.Model_CreateChar.Model_CreateChar()
        return consumeModel.sendSSNormal(self.consumer,items)


    def sendLogin(self,items):
        consumeModel = Model.Model_Login.Model_Login()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendLogout(self,items):
        consumeModel = Model.Model_Logout.Model_Logout()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendRecharge(self,items):
        consumeModel = Model.Model_Recharge.Model_Recharge()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendTask(self,items):
        consumeModel = Model.Model_Task.Model_Task()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendOnline(self,items,channel):
        consumeModel = Model.Model_Online.Model_Online()
        return consumeModel.sendSSNormal(self.consumer,items,channel)

    def sendItemConsume(self,items):#物品获取
        consumeModel = Model.Model_ItemConsume.Model_ItemConsume()
        return consumeModel.sendSSNormal(self.consumer,items)
    def sendItemObtain(self,items):#物品获取
        consumeModel = Model.Model_ItemObtain.Model_ItemObtain()
        return consumeModel.sendSSNormal(self.consumer,items)
    def sendShop(self,items):#商店
        consumeModel = Model.Model_Shop.Model_Shop()
        return consumeModel.sendSSNormal(self.consumer,items)
    def sendRecruit(self,items): #抽卡
        consumeModel = Model.Model_Recruit.Model_Recruit()
        return consumeModel.sendSSNormal(self.consumer,items)
    def sendRingReplace(self,items):#魂环替换
        consumeModel = Model.Model_RingReplace.Model_RingReplace()
        return consumeModel.sendSSNormal(self.consumer,items)
    def sendBoneReplace(self,items):#魂环替换
        consumeModel = Model.Model_BoneReplace.Model_BoneReplace()
        return consumeModel.sendSSNormal(self.consumer,items)
    def sendEquipmentReplace(self,items):#魂环替换
        consumeModel = Model.Model_EquipmentReplace.Model_EquipmentReplace()
        return consumeModel.sendSSNormal(self.consumer,items)
    def sendEquipment(self,items):#装备强化
        consumeModel = Model.Model_Equipment.Model_Equipment()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendLimitPack(self,items):
        model = Model.Model_LimitPack.Model_LimitPack()
        return model.sendSSNormal(self.consumer,items)
    def sendGodReplace(self,items):
        model = Model.Model_GodReplace.Model_GodReplace()
        return model.sendSSNormal(self.consumer,items)
    def sendGod(self,items):
        model = Model.Model_God.Model_God()
        return model.sendSSNormal(self.consumer,items)
    def sendWishingWell(self,items):
        model = Model.Model_WishingWell.Model_WishingWell()
        return model.sendSSNormal(self.consumer,items)
    def sendTreasureMap(self,items):
        model = Model.Model_TreasureMap.Model_TreasureMap()
        return model.sendSSNormal(self.consumer,items)
  
#if __name__ == '__main__':
#    import SensorsanalyticsDdManger
#    mmm= SensorsanalyticsDdManger.SensorsanalyticsDdManger()
#    item=[]
#    mmm.testNormal(item)
#    print("stop")


#coding=utf-8
import datetime,time
import sensorsanalytics
import Model_Login
import Model_Logout
import Model_CreateChar
import Model_Recharge
import Model_Entermap
import Model_Quitmap
import Model_Task
import Model_Online
import Model_Obtain
import Model_Consume
import Model_Battle
import Model_Battle1v1
import Model_Battle2v2
import Model_Question
import Model_GameComment
import Config
import Log

class SSDBSingle(object):    
    _state = {}  
    def __new__(cls, *args, **kw):    
        ob = super(SSDBSingle, cls).__new__(cls, *args, **kw)    
        ob.__dict__ = cls._state    
        return ob   

class SensorsanalyticsDdManger(SSDBSingle):
    """description of class"""
    #SERVER_URL = 'http://123.59.209.213:8006/sa?project=default'
    consumer = None
    ssSwitch = 1
    distinctPre=""

    def __init__(self):
       
        pass
    
    def SSDBconnect(self):
        config = Config.Config()
        ssconfig=config.loadSensorsConfig()
        self.ssSwitch = config.getssSwitch()
        SensorsanalyticsDdManger.distinctPre=config.getDistinctIdPre()
        if self.ssSwitch==1:
           self.consumer=sensorsanalytics.DefaultConsumer(ssconfig["url"])
        else:
           self.consumer=None
           Log.war("ssDB switch is not 1")

    def getDistinctPre(self):
        return distinctPre

    def send(self,tablename,items):
        if self.ssSwitch==1:
           arr = tablename.split('_')
           type = arr[0];
           try:
             calculation  = {'CONSUME':lambda:self.sendConsume(items), 
                             'OBTAIN':lambda:self.sendObtain(items), 
                             'CREATECHAR':lambda:self.sendCreateChar(items),
                             'CREATEACCOUNT':lambda:self.sendCreateAccount(items),
                             'BATTLE':lambda:self.sendBattle(items),
                             'BATTLESTAT1V1':lambda:self.sendBattle1v1(items),
                             'BATTLESTAT2V2':lambda:self.sendBattle2v2(items),
                             'LOGIN':lambda:self.sendLogin(items), 
                             'LOGOUT':lambda:self.sendLogout(items), 
                             'RECHARGE':lambda:self.sendRecharge(items), 
                             'TASK':lambda:self.sendTask(items), 
                             'ARENA':lambda:self.sendArena(items), 
                             'ENTERMAP':lambda:self.sendEntermap(items), 
                             'QUITMAP':lambda:self.sendQuitmap(items), 
                             'ONLINE':lambda:self.sendOnline(items),
                             'LISTENCHAT':lambda:self.sendTest(items),
                             'COMMENT':lambda:self.sendComment(items),
                             'TIPOFF':lambda:self.sendTipOff(items),
                             'QUESTION':lambda:self.sendQuestion(items),
                             'SUGGEST':lambda:self.sendSuggest(items),
                             'GAMECOMMENT':lambda:self.sendGameComment(items),
                             }
             nflag = calculation[type]() 
             return nflag
           except Exception as e:
              Log.error("ss  send error code : %s"%(str(e)))
              return -1
        else:
           Log.war("ssDB switch is not 1")
           return 0

    
    def sendTest(self,items):    
        return 1

    def sendComment(self,items):
        return 1

    def sendTipOff(self,items):
        return 1
                 
    def sendConsume(self,items):    
        model=Model_Consume.Model_Consume()
        return model.sendSSNormal(self.consumer,items)

    def sendObtain(self,items):
        model=Model_Obtain.Model_Obtain()
        return model.sendSSNormal(self.consumer,items)

    def sendCreateChar(self,items):
        consumeModel = Model_CreateChar.Model_CreateChar()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendCreateAccount(self,items):
        model=Model_CreateAccount.Model_CreateAccount()
        return model.sendSSNormal(self.consumer,items)

    def sendBattle(self,items):
        #model=Model_Battle.Model_Battle()
        #return model.sendSSNormal(self.consumer,items)
        return 1

    def sendSuggest(self,items):
        return 1

    def sendGameComment(self,items):
        Model = Model_GameComment.Model_GameComment()
        return Model.sendSSNormal(self.consumer,items)

    def sendBattle1v1(self,items):
        Model = Model_Battle1v1.Model_Battle1v1()
        return Model.sendSSNormal(self.consumer,items)

    def sendQuestion(self,items):
        Model=Model_Question.Model_Question()
        return Model.sendSSNormal(self.consumer,items)

    def sendBattle2v2(self,items):
        Model = Model_Battle2v2.Model_Battle2v2()
        return Model.sendSSNormal(self.consumer,items)

    def sendLogin(self,items):
        consumeModel = Model_Login.Model_Login()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendLogout(self,items):
        consumeModel = Model_Logout.Model_Logout()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendRecharge(self,items):
        consumeModel = Model_Recharge.Model_Recharge()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendArena(self,items):
        consumeModel = Model_Arena.Model_Arena()
        return consumeModel.sendSSNormal(self.consumer,items)
    
    def sendTask(self,items):
        consumeModel = Model_Task.Model_Task()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendEntermap(self,items):
        consumeModel = Model_Entermap.Model_Entermap()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendQuitmap(self,items):
        consumeModel = Model_Quitmap.Model_Quitmap()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendOnline(self,items):
        consumeModel = Model_Online.Model_Online()
        return consumeModel.sendSSNormal(self.consumer,items)

    def sendListenChat(self,items):
        return 1
  
#if __name__ == '__main__':
#    import SensorsanalyticsDdManger
#    mmm= SensorsanalyticsDdManger.SensorsanalyticsDdManger()
#    item=[]
#    mmm.testNormal(item)
#    print("stop")


#coding=utf-8
import DataAnalysis_CharBaseAction
from Common import Log

class DataFactory():
     m_tablename = ''
     data=[]
     swith =1
     def __init__(self,tablename,data,swith):
         self.m_tablename=tablename 
         self.data = data.split('|')
         self.swith =swith
     def work(self):
        arr = self.m_tablename.split('_')
        type = arr[0];
        try:
        #  calculation  = {'CONSUME':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'OBTAIN':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'LOGIN':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'LOGOUT':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'CREATECHAR':lambda:self.DataAnalysis_CHARBASEACTION(),
        #                  'RECHARGE':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'TASK':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'ENTERMAP':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'QUITMAP':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'ONLINE':lambda:self.DataAnalysis_CHARBASEACTION(),
        #                  'ARENA':lambda:self.DataAnalysis_CHARBASEACTION(),
        #                  'LISTENCHAT':lambda:self.DataAnalysis_CHARBASEACTION(),
        #                  'ACTIVITE':lambda:self.DataAnalysis_CHARBASEACTION(), 
        #                  'CONSUMECURRENCY':lambda:self.DataAnalysis_CHARBASEACTION(),
        #                  'OBTAINCURRENCY':lambda:self.DataAnalysis_CHARBASEACTION(),
        #                  'CHECKPOINT':lambda:self.DataAnalysis_CHARBASEACTION(),
        #                  'DEVELOP':lambda:self.DataAnalysis_CHARBASEACTION(),
        #                  'ACTIVITY':lambda:self.DataAnalysis_CHARBASEACTION(),

        #                  'ITEMPRODUCE' :lambda:self.DataAnalysis_CHARBASEACTION(), #物品获取
        #                  'ITEMCONSUME' :lambda:self.DataAnalysis_CHARBASEACTION(), #物品获取
        #                  'SHOP' :lambda:self.DataAnalysis_CHARBASEACTION(),       #商店
        #                  'RECRUIT' :lambda:self.DataAnalysis_CHARBASEACTION(),       #抽卡
        #                  'RINGREPLACE' :lambda:self.DataAnalysis_CHARBASEACTION(),  #魂环替换
        #                  'BONEREPLACE' :lambda:self.DataAnalysis_CHARBASEACTION(),  #魂环替换
        #                  'EQUIPMENTREPLACE' :lambda:self.DataAnalysis_CHARBASEACTION(),    #魂环替换
        #                  'EQUIPMENT':lambda:self.DataAnalysis_CHARBASEACTION(),    #装备强化


        #                  'LIMITPACK':lambda:self.DataAnalysis_CHARBASEACTION(),    #限时礼包
        #                  'GODREPLACE':lambda:self.DataAnalysis_CHARBASEACTION(),  #神位替换
        #                  'GOD':lambda:self.DataAnalysis_CHARBASEACTION(),                #神位激活
        #                  'WISHINGWELL':lambda:self.DataAnalysis_CHARBASEACTION(),    #许愿池
        #                  'TREASUREMAP':lambda:self.DataAnalysis_CHARBASEACTION(),    #挖宝事件
        #                  } 
        #  nSuccess= calculation[type]() 
          nResult = self.DataAnalysis_CHARBASEACTION();
          return nResult
        except Exception as e: 
          Log.error("DataFactory.work() error code: %s"%(str(e)))
          return -1
        #if result == False:
        pass

     def DataAnalysis_CHARBASEACTION(self):
         analysis = DataAnalysis_CharBaseAction.DataAnalysis_CharBaseAction(self.m_tablename,self.data,self.swith)
         return analysis.analysis()




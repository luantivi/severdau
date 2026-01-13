#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_Shop(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT NOT NULL DEFAULT '0',
                         level INT NOT NULL DEFAULT '0',
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverId INT NOT NULL DEFAULT '0',
                         shopType VARCHAR(256) NOT NULL DEFAULT '',
                         currencyType VARCHAR(256) NOT NULL DEFAULT '',
                         currencyCount INT NOT NULL DEFAULT '0',
                         obtainType VARCHAR(256) NOT NULL DEFAULT '',
                         rewardType VARCHAR(256) NOT NULL DEFAULT '',
                         itemType VARCHAR(256) NOT NULL DEFAULT '',
                         itemCount INT NOT NULL DEFAULT '0',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         timingGiftType VARCHAR(256) NOT NULL DEFAULT '',
                         buyCount INT NOT NULL DEFAULT '0',
                         dateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

              
    def sendSSNormal(self,consumer,items):
        try:
           user_id = str(items[0])
           level= str(items[1])
           account_id = str(items[2])
           device_id=str(items[3])
           channel=str(items[4])
           server_id = str(items[5])
           shop_type=str(items[6])
           currency_type=str(items[7])
           quantity=str(items[8])
           module_id=str(items[9])
           module_2_id=str(items[10])
           product_id=str(items[11])
           product_quantity=str(items[12])
           sdkUuid=str(items[13])
           Date = str(items[16]).replace("\r","").replace("\n","")


           #sa =TGAnalytics(consumer)
           sa=consumer
           socalledAccount_id = server_id+ '_' + channel+'_'+user_id
           expire_time = Date
           d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
           #time_sec_float = time.mktime(d.timetuple())
           properties = {
           'user_id' :socalledAccount_id,
           'level' : int(level),
           'account_id' : account_id,
           'device_id':device_id,
           'channel':channel,
           'server_id':server_id,
           'shop_type':shop_type,
           'currency_type':currency_type,
           'quantity':int(quantity),
           'module_id':module_id,
           'module_2_id':module_2_id,
           'product_id':product_id,
           'product_quantity':int(product_quantity),
           'uuid':sdkUuid,
           '#time':d
           }
           sa.track(account_id=socalledAccount_id,event_name='shop',properties= properties)
           #sa.track(distinct_id, 'Task', properties)
           #sa.close()
           return 1
        except Exception as e:
           Log.error("shop error code: %s"%(str(e)))
           if '10060' in str(str(e)):
              return 10060
           else:
              return -1

#角色id	user_id
#等级	level
#账号id	account_id
#设备id	device_id
#渠道	channel
#区服	server_id
#商店类型	shop_type
#货币类型	currency_type
#数量	quantity
#消耗模块id	module_id
#消耗子模块id	module_2_id
#购买物品id	product_id
#购买物品数量	product_quantity
#SDK设备id	uuid
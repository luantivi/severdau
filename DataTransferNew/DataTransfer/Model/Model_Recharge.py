#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_Recharge(object):
    """description of class"""
    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         uid INT NOT NULL DEFAULT '0',
                         accountId VARCHAR(256) NOT NULL DEFAULT '',
                         deviceId VARCHAR(256) NOT NULL DEFAULT '',
                         channel VARCHAR(256) NOT NULL DEFAULT '',
                         serverId INT NOT NULL DEFAULT '0',
                         vipLevel INT NOT NULL DEFAULT '0',
                         level INT NOT NULL DEFAULT '0',
                         money INT NOT NULL DEFAULT '0',
                         gameOderId VARCHAR(256) NOT NULL DEFAULT '',
                         SDKOrderId VARCHAR(256) NOT NULL DEFAULT '',
                         payOrderId VARCHAR(256) NOT NULL DEFAULT '',
                         moneyType VARCHAR(256) NOT NULL DEFAULT '',
                         isSuccess VARCHAR(256) NOT NULL DEFAULT '',
                         payWay INT NOT NULL DEFAULT '0',
                         productId INT NOT NULL DEFAULT '0',
                         rechargeGiftType VARCHAR(256) NOT NULL DEFAULT '',
                         rechargeSubType VARCHAR(256) NOT NULL DEFAULT '',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         DateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

    def sendSSNormal(self,consumer,items):
        try:
            user_id = str(items[0])
            account_id=str(items[1])
            device_id=str(items[2])
            channel=str(items[3])
            server_id = str(items[4])
            vip_level = str(items[5])
            level=str(items[6])
            money = str(items[7])
            game_order_id = str(items[8])
            SDK_order_id= str(items[9])
            pay_order_id=str(items[10])
            money_type = str(items[11])
            is_success=str(items[12])
            payway=str(items[13])
            recharge_type=str(items[14])
            sdkUuid=str(items[17])
            OrderCreatedDate=str(items[18]).replace("\r","").replace("\n","")

            #sa =TGAnalytics(consumer)
            sa=consumer
            socalledAccount_id = server_id+ '_' + channel+'_'+user_id
            expire_time = OrderCreatedDate
            d = datetime.datetime.strptime(expire_time,"%Y-%m-%d %H:%M:%S")
            #time_sec_float = time.mktime(d.timetuple())
            properties = {
            'user_id' :socalledAccount_id,
            'account_id':account_id,
            'device_id' : device_id,
            'channel':channel,
            'server_id':server_id,
            'vip_level':int(vip_level),
            'level':int(level),
            'product_id':recharge_type,
            'money':float(money),
            'game_order_id' : game_order_id,
            'SDK_order_id':SDK_order_id,
            'pay_order_id':pay_order_id,
            'money_type':money_type,
            'is_success':int(is_success),
            'payway':int(payway),
            'uuid':sdkUuid,
            '#time':d
            }
            sa.track(account_id=socalledAccount_id,event_name='recharge',properties= properties)
            #sa.track(distinct_id, 'Recharge', properties)
            userProerties={
                'lastrecharge_time':d,
                'lastrecharge_money':float(money),
                'vip_level':int(vip_level),
                'level':int(level),
                'power_value':0
                }
            sa.user_set(account_id = socalledAccount_id, properties = userProerties)
            sa.user_add(account_id = socalledAccount_id, properties={'totalrecharge_money':float(money),'totalrecharge_times':1})
            #sa.close()
            return 1
        except Exception as e:
            Log.error("Recharge error code: %s"%(str(e)))
            if '10060' in str(str(e)):
              return 10060
            else:
              return -1

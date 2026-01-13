#coding=utf-8
import datetime,time
from Common import Log
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

class Model_EquipmentReplace(object):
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
                         cardId VARCHAR(256) NOT NULL DEFAULT '',
                         cardLevel INT NOT NULL DEFAULT '0',
                         indexNum VARCHAR(256) NOT NULL DEFAULT '',
                         oldId VARCHAR(256) NOT NULL DEFAULT '',
                         oldNum INT NOT NULL DEFAULT '0',
                         newId VARCHAR(256) NOT NULL DEFAULT '',
                         newNum INT NOT NULL DEFAULT '0',
                         sdkUuid VARCHAR(256) NOT NULL DEFAULT '',
                         dateTime TIMESTAMP,
                         KEY idx_uid (uid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)'''
        return sql

              
    def sendSSNormal(self,consumer,items):
        try:
           user_id = str(items[0])
           level= str(items[1])
           account_id = str(items[2])
           device_id=str(items[3])
           channel=str(items[4])
           server_id = str(items[5])
           card_id=str(items[6])
           card_level=str(items[7])
           number=str(items[8])
           equip_id_old=str(items[9])
           equip_number_old=str(items[10])
           equip_id_new=str(items[11])
           equip_number_new=str(items[12])
           sdkUuid=str(items[13])
           Date = str(items[14]).replace("\r","").replace("\n","")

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
           'card_id':card_id,
           'card_level':int(card_level),
           'number':number,
           'equip_id_old':equip_id_old,
           'equip_number_old': int(equip_number_old),
           'equip_id_new': equip_id_new,
           'equip_number_new': int(equip_number_new),
           'uuid':sdkUuid,
           '#time':d
           }
           sa.track(account_id=socalledAccount_id,event_name='equioment_replace',properties= properties)
           #sa.track(distinct_id, 'Task', properties)
           #sa.close()
           return 1
        except Exception as e:
           Log.error("equioment_replace error code: %s"%(str(e)))
           if '10060' in str(str(e)):
              return 10060
           else:
              return -1


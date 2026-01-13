
import datetime
from tgasdk.sdk import TGAnalytics, BatchConsumer, LoggingConsumer, AsyncBatchConsumer

tga = TGAnalytics(AsyncBatchConsumer("https://uas.cmge.com","9651ab2f2a2a4e43a2128998b5f7e7ae",flush_size=20,queue_size=100000))
#tga = TGAnalytics(AsyncBatchConsumer("http://test:44444/logagent","quanjie-python-sdk"))
#tga = TGAnalytics(BatchConsumer("http://uas.cmge.com:9080/logagent","fd4af4a9d829405ca98c94d942f226de"))

#tga = TGAnalytics(BatchConsumer("https://uas.cmge.com","a1346b4991784d09a63a5e0f15880d54"))

# compress默认值True,代表gzip压缩
#batchConsumer = BatchConsumer(server_uri="https://uas.cmge.com", appid="a1346b4991784d09a63a5e0f15880d54",
#                              compress=False)
#tga = TGAnalytics(batchConsumer)



#distinct_id = "ABCDEF123456"

#account_id = "TA10001"

#properties = {
#    "#time":datetime.datetime.now(),
#    # 设置这条event发生的时间，如果不设置的话，则默认是当前时间
#    # 如需手动设置，请使用datetime.datatime类型

#    "#ip":"192.168.1.1",
#    # 设置用户的IP，tga会自动根据该IP解析省份、城市

#    "Product_Name":"月卡",
#    "Price":30,
#    "OrderId":"abc_123"
#}

user_id = "2001000037"
account_id = "33912921"
device_id="a4820ae8c1a5c9eb0e5b035c5d23e041"
channel="test"
server_id = "103003"
activity_type="BattlePower"
activity_id="103003"
sdkUuid="test"

properties = {
           'user_id' :user_id,
           'account_id' : account_id,
           'device_id':device_id,
           'channel':channel,
           'server_id':server_id,
           'activity_type':activity_type,
           'activity_id':activity_id,
           'uuid':sdkUuid,
            '#time':datetime.datetime.now()
            }
            #sa.track(account_id=socalledAccount_id,event_name='onlineNum',properties= properties)
#socalledAccount_id="wanartTest"
# 上传事件，包含账号ID与访客ID
for i in range(100):
   try:
       tga.track(account_id=user_id,event_name='activity',properties= properties)
       print ("--"+i);
       pass
   except :
       print (i);
       pass 

# 您也可以只上传访客ID
# tga.track(distinct_id = distinct_id, event_name = "Payment", properties = properties)
# 或者只上传账号ID
# tga.track(account_id = account_id, event_name = "Payment", properties = properties)

tga.flush()

tga.close()

print ("end")

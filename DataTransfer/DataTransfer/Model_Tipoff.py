#coding=utf-8
class Model_Tipoff(object):
    """description of class"""

    #Id =0
    #SourceUid =0
    #Time =""
    #DestUid =0
    #Type =0
    #Coment =""
    #Detail=""

    def getCreateTableSql(self,tablename):
        sql = '''create table if not exists '''+tablename+'''(
                         Id INT PRIMARY KEY AUTO_INCREMENT,
                         SourceId INT(11) NOT NULL DEFAULT '0',
                         TipoffTime TIMESTAMP,
                         DestUid INT(11) NOT NULL DEFAULT '0',
                         TipoffType INT(11) NOT NULL DEFAULT '0',
                         Coment TEXT NOT NULL,
                         Detail VARCHAR(256) NOT NULL DEFAULT '',
                         IsDispose smallint(6) NOT NULL DEFAULT '0',
                         KEY DestUid (DestUid)
                         )'''
        return sql
        
    def getInsertSql(self,tablename):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,0)'''
        return sql


    def FormatData(self,tablename,arr):
        sql = '''insert into '''+tablename+''' values(NULL,%s,%s,%s,%s,%s,%s,0)'''
        return sql



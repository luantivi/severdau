#coding:utf-8
import re
import csv
import os
import sys
import print_color
#引入parse的包
import xml.dom.minidom
from xml.dom import Node

reload(sys)
sys.setdefaultencoding('utf8')

#xml解析路径Type
pathType = []
pathType.append("null")
pathType.append("Server")
pathType.append("Client")

#剔除的Xml属性
notAttr1 = "cehua"
notAttr2 = "beizhu"

#xml解析路径字典
pathDic = {}

#数组中是否包含相同数据
def contain_data(dataList, attr):            
    return attr in dataList

# 抽取数据
def select_data(filePath, outputPath, xmlAttr):
    list = []
    noUsePath, tmpfilename = os.path.split(filePath)    
    shotname, extension = os.path.splitext(tmpfilename) #获取文件名称
    doc = xml.dom.minidom.parse(filePath)                   #先把xml文件加载进来
    root = doc.documentElement                #获取元素的根节点
    sheet = []
    sheet.append("id")
    sheet.append(shotname)
    attrTypes = []
    attrKeys = []
    for child in root.childNodes:
        if child != None and child.nodeType == Node.ELEMENT_NODE :
            attrKeys = child.attributes.keys()
        
    #去除无用属性
    for key in attrKeys:
        lower = key.lower()
        if notAttr1 in lower :
            attrKeys.remove(key)
        if notAttr2 in lower :
            attrKeys.remove(key)
        
    for child in root.childNodes:
        if child.nodeType == Node.ELEMENT_NODE:  # 是否是元素节点
            for attrKey in child.attributes.keys():
                lower = attrKey.lower()
                if notAttr1 in lower :
                    continue
                if notAttr2 in lower :
                    continue
                    
                if not contain_data(attrKeys, attrKey) :
                    attrKeys.append(attrKey)
            
    xmlAttrKeys = xmlAttr.keys()
    for key in attrKeys:
        typeValue = "string"
        if key in xmlAttrKeys:
            if xmlAttr[key] != "":
                key = bytes(key)
                printStr = (key +"  "+ typeValue)
                #print("  %s" %printStr)
        attrTypes.append(typeValue)

    for child in root.childNodes:
        if child.nodeType == Node.ELEMENT_NODE:  # 是否是元素节点
            dictAttr = []
            nowAttr = {}
            for key in attrKeys: 
                if child.hasAttribute(key):
                    nowAttr['value'] = child.attributes[key].value
                else:
                    nowAttr['value'] = ""
                dictAttr.append(nowAttr['value']) 
                
            list.append(dictAttr)
    py_Csv(list,outputPath,attrKeys, sheet, attrTypes)
    
    os.remove(filePath)
    #print(" Delete xml: %s" %filePath)
    metaFilePath = filePath + ".meta"
    if os.path.exists(metaFilePath):
        os.remove(metaFilePath)
        #print(" Delete xml.meta: %s" %metaFilePath)
    
    

#保存成Csv文件
def py_Csv(py_dataList, outputPath, attrKeys, sheet, attrTypes):
    if os.path.exists(outputPath):
        os.remove(outputPath)
    
    result_list = py_dataList
    #print(" outputPath: %s" %outputPath)
    with open(outputPath,'wb') as f:
        dict_writer = csv.writer(f)
        dict_writer.writerow(sheet)
        dict_writer.writerow(attrKeys)
        dict_writer.writerow(attrTypes)
        dict_writer.writerows(result_list)
        f.close()
        
def parseFile(file, output, xmlName, xmlAttr):
    for root, dirs, files in os.walk(file):
        for f in files:
            filePath = os.path.join(root, f)
            if f.endswith('.xml') and xmlName == f:
                print_color.printSkyBlue(("Export xml:" + filePath + "\n").encode('gb2312'))
                if not os.path.exists(output):
                    os.makedirs(output)
                outputPath = os.path.join(output, f.replace(".xml", ".csv", 1))
                select_data(filePath, outputPath, xmlAttr)
        for d in dirs:
            parseFile(d, output, xmlName, xmlAttr)

def clearDir(path):
    for root, dirs, files in os.walk(path):
        for f in files:
            os.remove(os.path.join(root, f))
        for d in dirs:
            clearDir(os.path.join(root, d))
            os.rmdir(os.path.join(root, d))


def copytree(in_dir, out_dir, write_exists=True):
    if not os.path.exists(out_dir):
        os.makedirs(out_dir)

    for f in os.listdir(out_dir):
        in_f = os.path.join(in_dir, f)
        out_f = os.path.join(out_dir, f)

        if os.path.exists(in_f) and os.path.exists(out_f) and not out_f.endswith(".meta") :
            print_color.printDarkGray(("Delete csv:" + out_f + "\n"))
            if os.path.isfile(out_f):
                os.remove(out_f)
            meta_file = out_f + ".meta"
            if os.path.exists(meta_file):
                os.remove(meta_file)

    for f in os.listdir(in_dir):
        in_f = os.path.join(in_dir, f)
        out_f = os.path.join(out_dir, f)

        if os.path.isfile(in_f):
            if write_exists or not os.path.exists(out_f): # 文件不存在
                open(out_f, "wb").write(open(in_f, "rb").read())
        if os.path.isdir(in_f):
            copytree(in_f, out_f, write_exists)

#解析文件
def parse(input, output, xmlName, xmlAttr):
    parseFile(input, output, xmlName, xmlAttr)


#解析xml属性Type文件
def get_parseXml(filePath):
    doc = xml.dom.minidom.parse(filePath)                   #先把xml文件加载进来
    root = doc.documentElement                #获取元素的根节点
    xmlAttrDic = {}
    for child in root.childNodes:
        if child.nodeType == Node.ELEMENT_NODE:  # 是否是元素节点
            dictAttr = {}
            if child.hasAttribute("Name"):
                name = child.getAttribute("Name")
            if child.hasAttribute("Path_Type"):
                dictAttr["Type"] = int(child.getAttribute("Path_Type"))
            if child.hasAttribute("int"):
                intAttr = child.getAttribute("int")
                for attr in intAttr.split('|') :
                    dictAttr[attr] = "int"
            if child.hasAttribute("string"):
                stringAttr = child.getAttribute("string")
                for attr in stringAttr.split('|') :
                    dictAttr[attr] = "string"
            if child.hasAttribute("float"):
                floatAttr = child.getAttribute("float")
                for attr in floatAttr.split('|') :
                    dictAttr[attr] = "float"
            if child.hasAttribute("bool"):
                boolAttr = child.getAttribute("bool")
                for attr in boolAttr.split('|') :
                    dictAttr[attr] = "bool"
            xmlAttrDic[name] = dictAttr
            
    for xmlAttrKey in xmlAttrDic.keys():
        xmlAttr = xmlAttrDic[xmlAttrKey]
        if type(xmlAttr) == type({}):
            if xmlAttr.has_key('Type'):
                myType = xmlAttr["Type"]
                myType = pathType[myType]
                inputPath = pathDic[myType][0]
                outputPath = pathDic[myType][1]
                #print(" InputPath: %s" %inputPath)
                #print(" outputPath: %s" %outputPath)
                xmlName = xmlAttrKey + ".xml"
                print(" xmlName %s" %xmlName)
                parse(inputPath, outputPath, xmlName, xmlAttr)
        
    
    
def main(argv):
    attrXmlFilePath = argv[-1]
    for item in argv[1:-1]:
        pathData = []
        for var in item.split('@'):
            pathData.append(var)
            #print(var)
        pathDic[pathData[0]] = pathData[1:]
    get_parseXml(attrXmlFilePath)


if __name__ == "__main__":
    main(sys.argv)
    

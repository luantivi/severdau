#!/usr/bin/env python
# -*- coding: UTF-8 -*-

import sys
import os
from xlsx2csv import Xlsx2csv
import print_color

# all(导出全部) client(只导出客户端表) server(只导出服务端表) l10n(只导出本地化文字表)
outputType = sys.argv[1]

params = {
	'floatformat': '%.3f',
    'dateformat': "%Y-%m-%d %H:%M:%S",
    'timeformat': "%H:%M:%S",
    'skip_empty_lines': "True",
    'skip_trailing_columns':'True',
    'outputencoding': "utf-8",
    "exclude_sheet_pattern":["^_.*$"],
}

clientXlsxPath = os.path.join(os.getcwd(), "../Client/")
serverXlsxPath = os.path.join(os.getcwd(), "../Server/")
l10nXlsxPath = os.path.join(os.getcwd(), "../l10n/")
announcementXlsxPath = os.path.join(os.getcwd(), "../Announcement/")

outputClientCsvPath = os.path.join(clientXlsxPath, "_output/")
outputServerCsvPath = os.path.join(serverXlsxPath, "_output/")
outputL10nCsvPath = os.path.join(l10nXlsxPath, "_output/")
outputAnnCsvPath = os.path.join(announcementXlsxPath, "_output/")

clientCsvPath = os.path.abspath(os.path.join(os.getcwd(), "../../")) + "/Client/Assets/Resources/XML/ClientCSV"
serverCsvPath = os.path.abspath(os.path.join(os.getcwd(), "../../")) + "/Bin/Data/CSV"
l10nCsvPath = os.path.abspath(os.path.join(os.getcwd(), "../../")) + "/Client/Assets/Resources/XML/l10n/"

def parseFile(file, output):
    for root, dirs, files in os.walk(file):
        for f in files:
            filePath = os.path.join(root, f)
            if not f.startswith('~$') and not f.startswith('_') and f.endswith('.xlsx'):
                print_color.printSkyBlue(("Export xlsx:" + filePath + "\n").encode('gb2312'))
                outputFilePath = output + root.replace(file, "", 1)
                if not os.path.exists(outputFilePath):
                    os.makedirs(outputFilePath)
                Xlsx2csv(filePath, **params).convert(os.path.join(outputFilePath, f.replace(".xlsx", ".csv", 1)))

                # 导出同一个Excel的多个sheet
                # outputFilePath = os.path.join(outputFilePath, f.replace(".xlsx", "", 1))
                # if not os.path.exists(outputFilePath):
                #     os.makedirs(outputFilePath)
                # Xlsx2csv(filePath, **params).convert(outputFilePath, 0)
        for d in dirs:
            parseFile(d, output)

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

        if not os.path.exists(in_f) and os.path.exists(out_f) and not out_f.endswith(".meta") :
            print_color.printDarkGray(("Delete csv:" + out_f + "\n"))
            if os.path.isfile(out_f):
                os.remove(out_f)
            else:
                clearDir(out_f)
                os.rmdir(out_f)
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

def parse(input, output, destCopyPath):
    print("\nparse:" + input + "\n" + output + "\n" + destCopyPath)
    if os.path.exists(output):
        clearDir(output)
    parseFile(input, output)

    if destCopyPath != '':
    	copytree(output, destCopyPath)


def main():
    print "outputType:" + outputType + "\n"

    if outputType == "all" or outputType == "client":
        print "====== Parse Client Xlsx ===== "
        parse(clientXlsxPath, outputClientCsvPath, clientCsvPath)
        print("\nClient Csv Output:" + clientCsvPath)

    if outputType == "all" or outputType == "l10n":
        print "====== Parse l10n Xlsx ===== "
        parse(l10nXlsxPath, outputL10nCsvPath, '')
        print("\nl10n Csv Output:" + l10nCsvPath)

        for f in os.listdir(outputL10nCsvPath):
            in_f = os.path.join(outputL10nCsvPath, f + "/ClientCSV")
            out_f = os.path.join(l10nCsvPath, f + "/ClientCSV")
            # print("\npath:" + in_f)
            # print("\npath:" + out_f)
            copytree(in_f, out_f)

    if outputType == "all" or outputType == "server":
        print "\n====== Parse Server Xlsx ===== "
        parse(serverXlsxPath, outputServerCsvPath, serverCsvPath)
        print("\nSever Csv Output:" + serverCsvPath)

    if outputType == "announcement":
        print "\n====== Parse Announcement Xlsx ===== "
        parse(announcementXlsxPath, outputAnnCsvPath, "")
        
    print_color.printGreen(u'\n全部配置文件导出成功...\n'.encode('gb2312'))

if __name__ == '__main__':
    main()
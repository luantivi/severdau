import os
from fnmatch import fnmatchcase

def run_cmd(ingore_str ='' , echo_print = 1):
    gitstr ='git update-index --assume-unchanged -- '+ ingore_str   #忽略提交文件
    # gitstr ='git update-index --no-assume-unchanged -- '+ ingore_str #取消忽略提交文件
    from subprocess import run
    if echo_print ==1 :
        print('cmd= {} '.format(gitstr))
    run(gitstr,shell=True)

# 查找指定文件夹下所有相同后缀名的文件
def search_file_suffix(dirPath, suffix):
    dirs = os.listdir(dirPath)
    for currentFile in dirs:
        absPath = dirPath + '/' + currentFile
        if os.path.isdir(absPath):
            search_file_suffix(absPath, suffix)
        elif currentFile.split('.')[-1] == suffix: # 文件后缀名相同，则进行忽略
            run_cmd(absPath)

if __name__ == "__main__":
    dirPath = ['E:/Tendays/TenDays_Server/Common','E:/Tendays/TenDays_Server/Server' ]
    ingorefile = ['exe','dll','cache','pdb','txt']
    for dirpt in dirPath:
        for ingore in ingorefile:
            search_file_suffix(dirpt, ingore)

   
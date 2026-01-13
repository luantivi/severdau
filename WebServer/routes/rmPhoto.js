/**
 * Created by Trail on 2017/10/10.
 */
var express = require('express');
var router = express.Router();
var fsUtil = require('fsUtil');
var conf = require('../config/const.json');
var fs = require('fs');
var checkToken = require('checkToken');
/* 删除 */
var baseDir =  conf.PHOTO_BASE_DIR;
var backUpDir = conf.PHOTO_BACKUP_BASE_DIR;
router.post('/', function(req, res, next){
    var uid = req.body.uid;
    var token = req.body.token;
    var fileName = req.body.fileName;
    var response = {};
    response["code"] = 1;
    response["message"] = "ok";
    response["fileName"] = fileName;
    if(!uid){
        response.code = 2;
        response.message = "uid is null";
        res.send(JSON.stringify(response));
        return;
    }
   
    if(!checkToken.checkUserToken(token, uid)){
        response.code = 3;
        response.message = "bad token";
        res.send(JSON.stringify(response));
        return;
    }
    
    var dstPath = baseDir + uid + '/' + fileName;
    var shortPath = baseDir + uid + conf.PHOTO_SHORT_PREFIX + fileName;
    var backUpPath = backUpDir + uid + '/' + fileName;
    fs.exists(dstPath, function(exists){
        if(exists){
            try {
                // 1. 将大图拷贝到备份目录
                fsUtil.rename(dstPath, backUpPath);
                // 2. 删除对应缩略图
                fs.unlink(shortPath, function(){
                    
                });
                res.send(JSON.stringify(response));
            }catch(err){
                response.code = 4;
                response.message = err.toString();
                res.send(JSON.stringify(response));
                return;
            }
        }else{
            response.code = 5;
            response.message = "no such file";
            res.send(JSON.stringify(response));
        }
    })
});

module.exports = router;

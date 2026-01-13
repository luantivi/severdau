var express = require('express');
var router = express.Router();
var fsUtil = require('fsUtil');
var conf = require('../config/const.json');
var fs = require('fs');
var fs_extra = require('fs-extra');

var allVedioBaseDir =  conf.GAME_VIDEO_BASE_DIR;
var recommendVedioBaseDir = conf.RECOMMEND_BASE_DIR;

router.post('/', function(req, res, next){
    console.log(req.body);
    var token = req.body.token;
    var recommendType = req.body.recommendType;
    var ladderLevel = req.body.ladderLevel;
    var fileName = req.body.fileName;

    var response = {};
    response["recommendType"] = recommendType;
    response["ladderLevel"] = ladderLevel;
    response["info"] = "";
    response["fileName"] = "";
    response["result"] = 1;
    response["message"] = "ok";
    if(token != conf.TOKEN){
        response.result = 0;
        response["message"] = "bad token";
        res.send(JSON.stringify(response));
        return;
    }
    var dstPath = allVedioBaseDir  + fileName;
    var vedioFilePath = dstPath + '.yyzj';
    var infoFilePath = dstPath + '.info';
    fs.exists(vedioFilePath, function(exists){
        if(exists){
            try {
                // 检查info文件是否存在
                fs.exists(infoFilePath, function(infoExists){
                    if(infoExists){
                        fs.readFile(infoFilePath, function(err, data){
                            if(err){
                                response.result = 0;
                                response["message"] = "read vedio info err " + err.toString();
                                res.send(JSON.stringify(response));
                                return;
                            }else{
                                // 成功读取到info信息
                                response.info = data;
                                // 拷贝录像文件到推荐对应目录
                                var recommentFilePath = "";
                                var recommendTypePrefix = "";
                                if(recommendType == conf.SinlgeRecomment){
                                    recommendTypePrefix = 'Single';
                                }else if(recommendType == conf.TeamRecomment){
                                    recommendTypePrefix = 'Team';
                                }else{
                                    response.result = 0;
                                    response["message"] = "invalid recomment type";
                                    res.send(JSON.stringify(response));
                                    return;
                                }
                                var fileArr = fileName.split("/");
                                var baseFile = "";
                                if(fileArr.length > 0){
                                    baseFile = fileArr[fileArr.length - 1];
                                }else{
                                    baseFile = fileName;
                                }
                            
                                response.fileName =  recommendTypePrefix + '/' + ladderLevel + '/' + baseFile + '.yyzj';
                                recommentFilePath = recommendVedioBaseDir + response.fileName;
                                fsUtil.rename(vedioFilePath, recommentFilePath);
                                res.send(JSON.stringify(response));
                                return;
                            }
                        });
                    }else{
                        response.result = 0;
                        response["message"] = "vedio info exist";
                        res.send(JSON.stringify(response));
                        return;
                    }

                });
            }catch(err){
                response.result = 0;
                response["message"] = err.toString();
                res.send(JSON.stringify(response));
                return;
            }
        }else{
            response.result = 0;
            response["message"] = "vedio not exist";
            res.send(JSON.stringify(response));
            return;
        }
    })
});

module.exports = router;

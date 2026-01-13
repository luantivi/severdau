var express = require('express');
var router = express.Router();
var multiparty = require('multiparty');
var fsUtil = require('fsUtil');
var conf = require('../config/const');
var checkToken = require('checkToken');
/* 上传*/
var baseDir =  conf.FACE_BASE_DIR;
router.post('/', function(req, res, next){

    //生成multiparty对象，并配置上传目标路径
    var form = new multiparty.Form({uploadDir: baseDir});
    var response = {};
    response["code"] = 1;
    response["message"] = "ok";
    //上传完成后处理
    form.parse(req, function(err, fields, files) {
        if(err){
            console.log('parse error: ' + err);
        } else {
            try{
                var uid =fields.uid[0];
                if(!uid){
                    response.code = 2;
                    response.message = "uid is null";
                    res.send(JSON.stringify(response));
                    return;
                }
                var inputFile = files.file[0];
                var token = fields.token[0];

                // 1. 验证token
                if(!checkToken.checkUserToken(token, uid))
                    {
                        response.code = 3;
                        response.message = "bad token";
                        res.send(JSON.stringify(response));
                        return;
                    }
                // 2. 保存图片
                var dirName = baseDir + uid  + '/';
                var uploadedPath = inputFile.path;
                var fileName = 'f_' + uid + '.jpg';
                var dstPath = dirName + fileName;
                fsUtil.rename(uploadedPath, dstPath);
                res.send(JSON.stringify(response));
            } catch(err){
                console.log('uid ' + uid + 'upload photo failed: ' + err);
                res.send('{"code":"3"}');
                response.code = 4;
                response.message = err.toString();
                res.send(JSON.stringify(response));
            }
        }
    });
});

module.exports = router;
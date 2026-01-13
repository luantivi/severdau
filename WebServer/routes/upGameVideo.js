var express = require('express');
var router = express.Router();
var multiparty = require('multiparty');
var fsUtil = require('fsUtil');
var conf = require('../config/const.json');

/* 上传*/
var baseDir = conf.GAME_VIDEO_BASE_DIR;
router.post('/', function (req, res, next) {
    //生成multiparty对象，并配置上传目标路径
    var form = new multiparty.Form({uploadDir: baseDir});
    form.parse(req, null);

    form.on('file', function (name, file) {
        try {
            var inputFile = file;
            var uploadedPath = inputFile.path;
            var dstPath = baseDir + inputFile.originalFilename;
            fsUtil.rename(uploadedPath, dstPath);
        } catch (e) {
            console.log(e);
        }
        res.send("success");
    });
    form.on("error", function (error) {
        console.log(error);
        res.send("error");
    });
});

module.exports = router;

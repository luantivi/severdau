var express = require('express');
var router = express.Router();
var fs = require('fs');
var conf = require('../config/const');

router.get('/', function(req, res, next){
  var dstPath;
  var vedioType = req.query.videoType;
  var filePath = req.query.filePath;
  var fileArr = filePath.split("/");
  var baseFile = "";

  if(fileArr.length > 0){
      baseFile = fileArr[fileArr.length - 1];
  }else{
      baseFile = filePath;
  }
  if(!vedioType || !filePath){
    res.send("");
    return;
  }
  if(vedioType == conf.CrossBattleVideo){
    dstPath = conf.GAME_VIDEO_BASE_DIR + filePath;
  }else{
    res.send("");
    return;
  }
  
  fs.exists(dstPath, function(exists){
    if(exists){
      res.download(dstPath);
    }else{
      res.send("file not exist");
    }
  })
});

module.exports = router;

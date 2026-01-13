var express = require('express');
var router = express.Router();
var fs = require('fs');
var conf = require('../config/const');

var baseDir =  conf.RADIO_BASE_DIR;
router.get('/', function(req, res, next){
  var radioUid = req.query.radioUid;
  var fileName = req.query.fileName;
  if(!radioUid || !fileName){
    res.send("file not exist");
    return;
  }
  var dstPath = baseDir + radioUid + '/' + fileName;
  fs.exists(dstPath, function(exists){
    if(exists){
      res.download(dstPath);
    }else{
      res.send("file not exist");
    }
  })
});

module.exports = router;
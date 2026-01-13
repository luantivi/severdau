var express = require('express');
var router = express.Router();
var fs = require('fs');
var conf = require('../config/const');

var baseDir =  conf.GATELIST_BASE_DIR;
var fileName = conf.GATE_FILE_NAME;
router.get('/', function(req, res, next){
  var dstPath = baseDir + fileName;
  fs.exists(dstPath, function(exists){
    if(exists){
      res.download(dstPath);
    }else{
      res.send("file not exist");
    }
  })
});

module.exports = router;
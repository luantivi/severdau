var express = require('express');
var router = express.Router();
var fs = require('fs');
var conf = require('../config/const');

var baseDir =  conf.FACE_BASE_DIR;
router.get('/', function(req, res, next){
  var uid = req.query.uid;
  if(!uid){
    res.send("file not exist");
    return;
  }
  var dstPath = baseDir + uid + '/f_' + uid + '.jpg';
  fs.exists(dstPath, function(exists){
    if(exists){
      res.download(dstPath);
    }else{
      res.send("file not exist");
    }
  })
});

module.exports = router;
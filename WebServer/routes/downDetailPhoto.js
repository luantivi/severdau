var express = require('express');
var router = express.Router();
var fs = require('fs');
var conf = require('../config/const');

var baseDir =  conf.PHOTO_BASE_DIR;
router.get('/', function(req, res, next){
  var uid = req.query.uid;
  var fileName = req.query.fileName;
  if(!uid || !fileName){
    return;
  }

  var dstPath = baseDir + uid + '/'  + fileName;
  fs.exists(dstPath, function(exists){
    if(exists){
      res.download(dstPath);
    }
  });

  

});

module.exports = router;

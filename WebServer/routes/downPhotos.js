var express = require('express');
var router = express.Router();
var fs = require('fs');
var conf = require('../config/const');

var baseDir =  conf.PHOTO_BASE_DIR;
router.get('/', function(req, res, next){
  var uid = req.query.uid;
  var filesString = req.query.files;
  if(!uid || !filesString){
    return;
  }
  var fileArr = filesString.split("|");
  fileArr.forEach(function(fileName) {
    var dstPath = baseDir + uid  + conf.PHOTO_SHORT_PREFIX + fileName;
    fs.exists(dstPath, function(exists){
      if(exists){
        res.download(dstPath);
      }
    });
  }, this);
});

module.exports = router;

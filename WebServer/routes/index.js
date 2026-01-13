var express = require('express');
var router = express.Router();
var multiparty = require('multiparty');
var util = require('util');
var fs = require('fs');

/* 上传页面 */
router.get('/', function(req, res, next) {
   res.render('indexUpFace', { title: 'Express' });
   console.log("got index request at process " + process.pid);
});

module.exports = router;

var express = require('express');
var path = require('path');
var logger = require('morgan');
var cookieParser = require('cookie-parser');
var bodyParser = require('body-parser');

//var db = require("./db/mongo");
//var mongoose = require("mongoose");

var index = require('./routes/index');
var users = require('./routes/users');
var upGameVideo = require('./routes/upGameVideo');
var downGameVideo = require('./routes/downGameVideo');
var upPhoto = require('./routes/upPhoto');
var downPhotos = require('./routes/downPhotos');
var downDetailPhoto = require('./routes/downDetailPhoto');
var rmPhoto = require('./routes/rmPhoto');
var upFace = require('./routes/upFace');
var downFace = require('./routes/downFace');
var upSound = require('./routes/upSound');
var downSound = require('./routes/downSound');
var upRecommendVideo = require('./routes/upRecommendVideo');
var upAnnouncement = require('./routes/upAnnouncement');
var downAnnouncement = require('./routes/downAnnouncement');
var upGateList = require('./routes/upGateList');
var downGateList = require('./routes/downGateList');
var downRadioInfo = require('./routes/downRadioInfo');
var downRadioCaster = require('./routes/downRadioCaster');
var app = express();

// view engine setup
app.set('views', path.join(__dirname, 'views'));
app.set('view engine', 'jade');

// uncomment after placing your favicon in /public
//app.use(favicon(path.join(__dirname, 'public', 'favicon.ico')));
app.use(logger('dev'));
app.use(bodyParser.json());
app.use(bodyParser.urlencoded({ extended: false }));
app.use(cookieParser());
app.use(express.static(path.join(__dirname, 'public')));

app.use('/', index);
app.use('/users', users);
app.use('/upGameVideo', upGameVideo);
app.use('/downGameVideo', downGameVideo);
app.use('/upPhoto',upPhoto);
app.use('/downPhotos', downPhotos);
app.use('/downDetailPhoto', downDetailPhoto);
app.use('/rmPhoto',rmPhoto);
app.use('/upFace', upFace);
app.use('/downFace', downFace);
app.use('/upSound', upSound);
app.use('/downSound', downSound);
app.use('/upRecommendVideo', upRecommendVideo);
app.use('/upAnnouncement', upAnnouncement);
app.use('/announcement', downAnnouncement);
app.use('/downAnnouncement', downAnnouncement);
app.use('/upGateList', upGateList);
app.use('/downGateList', downGateList);
app.use('/downRadioInfo',downRadioInfo);
app.use('/downRadioCaster', downRadioCaster);

// catch 404 and forward to error handler
app.use(function(req, res, next) {
  var err = new Error('Not Found');
  err.status = 404;
  next(err);
});

// error handler
app.use(function(err, req, res, next) {
  // set locals, only providing error in development
  res.locals.message = err.message;
  res.locals.error = req.app.get('env') === 'development' ? err : {};
  // render the error page
  res.status(err.status || 500);
  res.render('error');
});

/* 目前不需要连接db
db.connect(app, function(){
  console.log("connect to db success");
});
*/
var port = 3001;
var args = process.argv.splice(2);
if(args && args.length > 0){
  port = args[0];
}
app.listen(port);
module.exports = app;


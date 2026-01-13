var conf = require('../config/db.json');
var mongoose = require('mongoose');
module.exports = {

    /**
     * 连接数据库
     * @app app
     */
    connect: function (app, cb) {
        var dbConfig = conf.dbConfig;
        if(!dbConfig){
            console.error("connect to db failed: db config is null");
        }
        mongoose.connect(dbConfig.uri, dbConfig.options);

        mongoose.connection.on('error', function () {
            console.error.bind(console, 'Mongoose connection error:');
        });
        mongoose.connection.on('close', function () {
            console.error.bind(console, 'Mongoose connection disconnected:');
        });
        mongoose.connection.on('disconnected', function () {
            console.error.bind(console, 'Mongoose connection disconnected');
        });
        mongoose.connection.on('connected', cb);
    },

    close: function () {
        if (mongoose.connection)
            mongoose.connection.close();
    }
};
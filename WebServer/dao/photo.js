var mongoose = require('mongoose');
var Schema = mongoose.Schema;
var PhotoSchema = new Schema({
        fileName:String,
        date:{
            type:Date,
            default:Date.now
        },
        state:{
            type:Number,
            default:0
        }
    }
);
module.exports = mongoose.model("Photo", PhotoSchema);
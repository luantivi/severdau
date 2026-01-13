using System.IO;
 using System.Collections.Generic;
using Message.Client.Protocol.CGate;
using Message.Client.Protocol.CBarrack;
using Message.Gate.Protocol.GateC;
using Message.Barrack.Protocol.BarrackC;
using ProtocolObjectParserLib;
using Message.IdGenerator;

namespace ProtocolObjectLib
{
public class ProtoMsgManager
{
public void OnResponse_MSG_GC_CHARACTER_INFO(MemoryStream stream,out string msgName)
{
MSG_GC_CHARACTER_INFO MSG_GC_CHARACTER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_INFO>(stream);
msgName = "MSG_GC_CHARACTER_INFO";
Parser.Parse(MSG_GC_CHARACTER_INFO);
}
public object Deserialize_MSG_GC_CHARACTER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_INFO>(stream);
}

public void OnResponse_MSG_GC_CHARACTER_LIST(MemoryStream stream,out string msgName)
{
MSG_GC_CHARACTER_LIST MSG_GC_CHARACTER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_LIST>(stream);
msgName = "MSG_GC_CHARACTER_LIST";
Parser.Parse(MSG_GC_CHARACTER_LIST);
}
public object Deserialize_MSG_GC_CHARACTER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_LIST>(stream);
}

public void OnResponse_MSG_GC_CREATE_CHARACTER(MemoryStream stream,out string msgName)
{
MSG_GC_CREATE_CHARACTER MSG_GC_CREATE_CHARACTER = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CREATE_CHARACTER>(stream);
msgName = "MSG_GC_CREATE_CHARACTER";
Parser.Parse(MSG_GC_CREATE_CHARACTER);
}
public object Deserialize_MSG_GC_CREATE_CHARACTER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CREATE_CHARACTER>(stream);
}

public void OnResponse_MSG_GC_TO_ZONE(MemoryStream stream,out string msgName)
{
MSG_GC_TO_ZONE MSG_GC_TO_ZONE = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_TO_ZONE>(stream);
msgName = "MSG_GC_TO_ZONE";
Parser.Parse(MSG_GC_TO_ZONE);
}
public object Deserialize_MSG_GC_TO_ZONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_TO_ZONE>(stream);
}

public void OnResponse_MSG_GC_HEARTBEAT(MemoryStream stream,out string msgName)
{
MSG_GC_HEARTBEAT MSG_GC_HEARTBEAT = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_HEARTBEAT>(stream);
msgName = "MSG_GC_HEARTBEAT";
Parser.Parse(MSG_GC_HEARTBEAT);
}
public object Deserialize_MSG_GC_HEARTBEAT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_HEARTBEAT>(stream);
}

public void OnResponse_MSG_GC_ENTER_ZONE(MemoryStream stream,out string msgName)
{
MSG_GC_ENTER_ZONE MSG_GC_ENTER_ZONE = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ENTER_ZONE>(stream);
msgName = "MSG_GC_ENTER_ZONE";
Parser.Parse(MSG_GC_ENTER_ZONE);
}
public object Deserialize_MSG_GC_ENTER_ZONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ENTER_ZONE>(stream);
}

public void OnResponse_MSG_GC_ENTER_WORLD(MemoryStream stream,out string msgName)
{
MSG_GC_ENTER_WORLD MSG_GC_ENTER_WORLD = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ENTER_WORLD>(stream);
msgName = "MSG_GC_ENTER_WORLD";
Parser.Parse(MSG_GC_ENTER_WORLD);
}
public object Deserialize_MSG_GC_ENTER_WORLD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ENTER_WORLD>(stream);
}

public void OnResponse_MSG_GC_TIME_SYNC(MemoryStream stream,out string msgName)
{
MSG_GC_TIME_SYNC MSG_GC_TIME_SYNC = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_TIME_SYNC>(stream);
msgName = "MSG_GC_TIME_SYNC";
Parser.Parse(MSG_GC_TIME_SYNC);
}
public object Deserialize_MSG_GC_TIME_SYNC(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_TIME_SYNC>(stream);
}

public void OnResponse_MSG_ZGC_ERROR_CODE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ERROR_CODE MSG_ZGC_ERROR_CODE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ERROR_CODE>(stream);
msgName = "MSG_ZGC_ERROR_CODE";
Parser.Parse(MSG_ZGC_ERROR_CODE);
}
public object Deserialize_MSG_ZGC_ERROR_CODE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ERROR_CODE>(stream);
}

public void OnResponse_MSG_ZGC_NPC_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_NPC_INFO MSG_ZGC_NPC_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_INFO>(stream);
msgName = "MSG_ZGC_NPC_INFO";
Parser.Parse(MSG_ZGC_NPC_INFO);
}
public object Deserialize_MSG_ZGC_NPC_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_INFO>(stream);
}

public void OnResponse_MSG_ZGC_GOODS_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOODS_INFO MSG_ZGC_GOODS_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOODS_INFO>(stream);
msgName = "MSG_ZGC_GOODS_INFO";
Parser.Parse(MSG_ZGC_GOODS_INFO);
}
public object Deserialize_MSG_ZGC_GOODS_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOODS_INFO>(stream);
}

public void OnResponse_MSG_ZGC_INTERACTION(MemoryStream stream,out string msgName)
{
MSG_ZGC_INTERACTION MSG_ZGC_INTERACTION = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERACTION>(stream);
msgName = "MSG_ZGC_INTERACTION";
Parser.Parse(MSG_ZGC_INTERACTION);
}
public object Deserialize_MSG_ZGC_INTERACTION(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERACTION>(stream);
}

public void OnResponse_MSG_GC_RECONNECT_LOGIN(MemoryStream stream,out string msgName)
{
MSG_GC_RECONNECT_LOGIN MSG_GC_RECONNECT_LOGIN = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_RECONNECT_LOGIN>(stream);
msgName = "MSG_GC_RECONNECT_LOGIN";
Parser.Parse(MSG_GC_RECONNECT_LOGIN);
}
public object Deserialize_MSG_GC_RECONNECT_LOGIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_RECONNECT_LOGIN>(stream);
}

public void OnResponse_MSG_ZGC_LOGIN_FREEZE(MemoryStream stream,out string msgName)
{
MSG_ZGC_LOGIN_FREEZE MSG_ZGC_LOGIN_FREEZE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LOGIN_FREEZE>(stream);
msgName = "MSG_ZGC_LOGIN_FREEZE";
Parser.Parse(MSG_ZGC_LOGIN_FREEZE);
}
public object Deserialize_MSG_ZGC_LOGIN_FREEZE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LOGIN_FREEZE>(stream);
}

public void OnResponse_MSG_GC_BLOWFISHKEY(MemoryStream stream,out string msgName)
{
MSG_GC_BLOWFISHKEY MSG_GC_BLOWFISHKEY = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_BLOWFISHKEY>(stream);
msgName = "MSG_GC_BLOWFISHKEY";
Parser.Parse(MSG_GC_BLOWFISHKEY);
}
public object Deserialize_MSG_GC_BLOWFISHKEY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_BLOWFISHKEY>(stream);
}

public void OnResponse_MSG_ZGC_SUGGEST(MemoryStream stream,out string msgName)
{
MSG_ZGC_SUGGEST MSG_ZGC_SUGGEST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SUGGEST>(stream);
msgName = "MSG_ZGC_SUGGEST";
Parser.Parse(MSG_ZGC_SUGGEST);
}
public object Deserialize_MSG_ZGC_SUGGEST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SUGGEST>(stream);
}

public void OnResponse_MSG_ZGC_FIGHTING_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_FIGHTING_COUNT MSG_ZGC_FIGHTING_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FIGHTING_COUNT>(stream);
msgName = "MSG_ZGC_FIGHTING_COUNT";
Parser.Parse(MSG_ZGC_FIGHTING_COUNT);
}
public object Deserialize_MSG_ZGC_FIGHTING_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FIGHTING_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_FIRST_ADD_EXP(MemoryStream stream,out string msgName)
{
MSG_ZGC_FIRST_ADD_EXP MSG_ZGC_FIRST_ADD_EXP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FIRST_ADD_EXP>(stream);
msgName = "MSG_ZGC_FIRST_ADD_EXP";
Parser.Parse(MSG_ZGC_FIRST_ADD_EXP);
}
public object Deserialize_MSG_ZGC_FIRST_ADD_EXP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FIRST_ADD_EXP>(stream);
}

public void OnResponse_MSG_ZGC_CHANGE_CHANNEL(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHANGE_CHANNEL MSG_ZGC_CHANGE_CHANNEL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_CHANNEL>(stream);
msgName = "MSG_ZGC_CHANGE_CHANNEL";
Parser.Parse(MSG_ZGC_CHANGE_CHANNEL);
}
public object Deserialize_MSG_ZGC_CHANGE_CHANNEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_CHANNEL>(stream);
}

public void OnResponse_MSG_GC_ENTER_CHARACTER_INFO(MemoryStream stream,out string msgName)
{
MSG_GC_ENTER_CHARACTER_INFO MSG_GC_ENTER_CHARACTER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ENTER_CHARACTER_INFO>(stream);
msgName = "MSG_GC_ENTER_CHARACTER_INFO";
Parser.Parse(MSG_GC_ENTER_CHARACTER_INFO);
}
public object Deserialize_MSG_GC_ENTER_CHARACTER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ENTER_CHARACTER_INFO>(stream);
}

public void OnResponse_MSG_GC_LOGIN_RESULT(MemoryStream stream,out string msgName)
{
MSG_GC_LOGIN_RESULT MSG_GC_LOGIN_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_LOGIN_RESULT>(stream);
msgName = "MSG_GC_LOGIN_RESULT";
Parser.Parse(MSG_GC_LOGIN_RESULT);
}
public object Deserialize_MSG_GC_LOGIN_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_LOGIN_RESULT>(stream);
}

public void OnResponse_MSG_GC_NEED_CREATECHAR(MemoryStream stream,out string msgName)
{
MSG_GC_NEED_CREATECHAR MSG_GC_NEED_CREATECHAR = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_NEED_CREATECHAR>(stream);
msgName = "MSG_GC_NEED_CREATECHAR";
Parser.Parse(MSG_GC_NEED_CREATECHAR);
}
public object Deserialize_MSG_GC_NEED_CREATECHAR(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_NEED_CREATECHAR>(stream);
}

public void OnResponse_MSG_ZGC_KICK(MemoryStream stream,out string msgName)
{
MSG_ZGC_KICK MSG_ZGC_KICK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_KICK>(stream);
msgName = "MSG_ZGC_KICK";
Parser.Parse(MSG_ZGC_KICK);
}
public object Deserialize_MSG_ZGC_KICK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_KICK>(stream);
}

public void OnResponse_MSG_GC_FieldObject_MOVE(MemoryStream stream,out string msgName)
{
MSG_GC_FieldObject_MOVE MSG_GC_FieldObject_MOVE = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_FieldObject_MOVE>(stream);
msgName = "MSG_GC_FieldObject_MOVE";
Parser.Parse(MSG_GC_FieldObject_MOVE);
}
public object Deserialize_MSG_GC_FieldObject_MOVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_FieldObject_MOVE>(stream);
}

public void OnResponse_MSG_ZGC_CHARACTER_STOP(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHARACTER_STOP MSG_ZGC_CHARACTER_STOP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHARACTER_STOP>(stream);
msgName = "MSG_ZGC_CHARACTER_STOP";
Parser.Parse(MSG_ZGC_CHARACTER_STOP);
}
public object Deserialize_MSG_ZGC_CHARACTER_STOP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHARACTER_STOP>(stream);
}

public void OnResponse_MSG_GC_CHAR_SIMPLE_INFO(MemoryStream stream,out string msgName)
{
MSG_GC_CHAR_SIMPLE_INFO MSG_GC_CHAR_SIMPLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHAR_SIMPLE_INFO>(stream);
msgName = "MSG_GC_CHAR_SIMPLE_INFO";
Parser.Parse(MSG_GC_CHAR_SIMPLE_INFO);
}
public object Deserialize_MSG_GC_CHAR_SIMPLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHAR_SIMPLE_INFO>(stream);
}

public void OnResponse_MSG_GC_BROADCAST_INFO(MemoryStream stream,out string msgName)
{
MSG_GC_BROADCAST_INFO MSG_GC_BROADCAST_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_BROADCAST_INFO>(stream);
msgName = "MSG_GC_BROADCAST_INFO";
Parser.Parse(MSG_GC_BROADCAST_INFO);
}
public object Deserialize_MSG_GC_BROADCAST_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_BROADCAST_INFO>(stream);
}

public void OnResponse_MSG_GC_BROADCAST_LIST(MemoryStream stream,out string msgName)
{
MSG_GC_BROADCAST_LIST MSG_GC_BROADCAST_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_BROADCAST_LIST>(stream);
msgName = "MSG_GC_BROADCAST_LIST";
Parser.Parse(MSG_GC_BROADCAST_LIST);
}
public object Deserialize_MSG_GC_BROADCAST_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_BROADCAST_LIST>(stream);
}

public void OnResponse_MSG_GC_CHARACTER_ENTER_LIST(MemoryStream stream,out string msgName)
{
MSG_GC_CHARACTER_ENTER_LIST MSG_GC_CHARACTER_ENTER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_ENTER_LIST>(stream);
msgName = "MSG_GC_CHARACTER_ENTER_LIST";
Parser.Parse(MSG_GC_CHARACTER_ENTER_LIST);
}
public object Deserialize_MSG_GC_CHARACTER_ENTER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_ENTER_LIST>(stream);
}

public void OnResponse_MSG_GC_CHARACTER_LEAVE(MemoryStream stream,out string msgName)
{
MSG_GC_CHARACTER_LEAVE MSG_GC_CHARACTER_LEAVE = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_LEAVE>(stream);
msgName = "MSG_GC_CHARACTER_LEAVE";
Parser.Parse(MSG_GC_CHARACTER_LEAVE);
}
public object Deserialize_MSG_GC_CHARACTER_LEAVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_CHARACTER_LEAVE>(stream);
}

public void OnResponse_MSG_GC_INSTANCES_REMOVE(MemoryStream stream,out string msgName)
{
MSG_GC_INSTANCES_REMOVE MSG_GC_INSTANCES_REMOVE = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_INSTANCES_REMOVE>(stream);
msgName = "MSG_GC_INSTANCES_REMOVE";
Parser.Parse(MSG_GC_INSTANCES_REMOVE);
}
public object Deserialize_MSG_GC_INSTANCES_REMOVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_INSTANCES_REMOVE>(stream);
}

public void OnResponse_MSG_ZGC_PET_SIMPLE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_PET_SIMPLE_INFO MSG_ZGC_PET_SIMPLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PET_SIMPLE_INFO>(stream);
msgName = "MSG_ZGC_PET_SIMPLE_INFO";
Parser.Parse(MSG_ZGC_PET_SIMPLE_INFO);
}
public object Deserialize_MSG_ZGC_PET_SIMPLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PET_SIMPLE_INFO>(stream);
}

public void OnResponse_MSG_GC_PET_ENTER_LIST(MemoryStream stream,out string msgName)
{
MSG_GC_PET_ENTER_LIST MSG_GC_PET_ENTER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_PET_ENTER_LIST>(stream);
msgName = "MSG_GC_PET_ENTER_LIST";
Parser.Parse(MSG_GC_PET_ENTER_LIST);
}
public object Deserialize_MSG_GC_PET_ENTER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_PET_ENTER_LIST>(stream);
}

public void OnResponse_MSG_ZGC_PET_LEAVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_PET_LEAVE MSG_ZGC_PET_LEAVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PET_LEAVE>(stream);
msgName = "MSG_ZGC_PET_LEAVE";
Parser.Parse(MSG_ZGC_PET_LEAVE);
}
public object Deserialize_MSG_ZGC_PET_LEAVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PET_LEAVE>(stream);
}

public void OnResponse_MSG_ZGC_NPC_MOVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_NPC_MOVE MSG_ZGC_NPC_MOVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_MOVE>(stream);
msgName = "MSG_ZGC_NPC_MOVE";
Parser.Parse(MSG_ZGC_NPC_MOVE);
}
public object Deserialize_MSG_ZGC_NPC_MOVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_MOVE>(stream);
}

public void OnResponse_MSG_ZGC_NPC_LEAVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_NPC_LEAVE MSG_ZGC_NPC_LEAVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_LEAVE>(stream);
msgName = "MSG_ZGC_NPC_LEAVE";
Parser.Parse(MSG_ZGC_NPC_LEAVE);
}
public object Deserialize_MSG_ZGC_NPC_LEAVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_LEAVE>(stream);
}

public void OnResponse_MSG_ZGC_NPC_SIMPLE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_NPC_SIMPLE_INFO MSG_ZGC_NPC_SIMPLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_SIMPLE_INFO>(stream);
msgName = "MSG_ZGC_NPC_SIMPLE_INFO";
Parser.Parse(MSG_ZGC_NPC_SIMPLE_INFO);
}
public object Deserialize_MSG_ZGC_NPC_SIMPLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_SIMPLE_INFO>(stream);
}

public void OnResponse_MSG_GC_NPC_ENTER_LIST(MemoryStream stream,out string msgName)
{
MSG_GC_NPC_ENTER_LIST MSG_GC_NPC_ENTER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_NPC_ENTER_LIST>(stream);
msgName = "MSG_GC_NPC_ENTER_LIST";
Parser.Parse(MSG_GC_NPC_ENTER_LIST);
}
public object Deserialize_MSG_GC_NPC_ENTER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_NPC_ENTER_LIST>(stream);
}

public void OnResponse_MSG_ZGC_MONSTER_SIMPLE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_MONSTER_SIMPLE_INFO MSG_ZGC_MONSTER_SIMPLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MONSTER_SIMPLE_INFO>(stream);
msgName = "MSG_ZGC_MONSTER_SIMPLE_INFO";
Parser.Parse(MSG_ZGC_MONSTER_SIMPLE_INFO);
}
public object Deserialize_MSG_ZGC_MONSTER_SIMPLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MONSTER_SIMPLE_INFO>(stream);
}

public void OnResponse_MSG_ZGC_MONSTER_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_MONSTER_INFO MSG_ZGC_MONSTER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MONSTER_INFO>(stream);
msgName = "MSG_ZGC_MONSTER_INFO";
Parser.Parse(MSG_ZGC_MONSTER_INFO);
}
public object Deserialize_MSG_ZGC_MONSTER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MONSTER_INFO>(stream);
}

public void OnResponse_MSG_ZGC_MONSTER_LEAVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_MONSTER_LEAVE MSG_ZGC_MONSTER_LEAVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MONSTER_LEAVE>(stream);
msgName = "MSG_ZGC_MONSTER_LEAVE";
Parser.Parse(MSG_ZGC_MONSTER_LEAVE);
}
public object Deserialize_MSG_ZGC_MONSTER_LEAVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MONSTER_LEAVE>(stream);
}

public void OnResponse_MSG_GC_MONSTER_ENTER_LIST(MemoryStream stream,out string msgName)
{
MSG_GC_MONSTER_ENTER_LIST MSG_GC_MONSTER_ENTER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_MONSTER_ENTER_LIST>(stream);
msgName = "MSG_GC_MONSTER_ENTER_LIST";
Parser.Parse(MSG_GC_MONSTER_ENTER_LIST);
}
public object Deserialize_MSG_GC_MONSTER_ENTER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_MONSTER_ENTER_LIST>(stream);
}

public void OnResponse_MSG_ZGC_CHARACTER_HP(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHARACTER_HP MSG_ZGC_CHARACTER_HP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHARACTER_HP>(stream);
msgName = "MSG_ZGC_CHARACTER_HP";
Parser.Parse(MSG_ZGC_CHARACTER_HP);
}
public object Deserialize_MSG_ZGC_CHARACTER_HP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHARACTER_HP>(stream);
}

public void OnResponse_MSG_ZGC_HERO_SIMPLE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_SIMPLE_INFO MSG_ZGC_HERO_SIMPLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_SIMPLE_INFO>(stream);
msgName = "MSG_ZGC_HERO_SIMPLE_INFO";
Parser.Parse(MSG_ZGC_HERO_SIMPLE_INFO);
}
public object Deserialize_MSG_ZGC_HERO_SIMPLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_SIMPLE_INFO>(stream);
}

public void OnResponse_MSG_GC_HERO_ENTER_LIST(MemoryStream stream,out string msgName)
{
MSG_GC_HERO_ENTER_LIST MSG_GC_HERO_ENTER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_HERO_ENTER_LIST>(stream);
msgName = "MSG_GC_HERO_ENTER_LIST";
Parser.Parse(MSG_GC_HERO_ENTER_LIST);
}
public object Deserialize_MSG_GC_HERO_ENTER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_HERO_ENTER_LIST>(stream);
}

public void OnResponse_MSG_ZGC_HERO_LEAVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_LEAVE MSG_ZGC_HERO_LEAVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_LEAVE>(stream);
msgName = "MSG_ZGC_HERO_LEAVE";
Parser.Parse(MSG_ZGC_HERO_LEAVE);
}
public object Deserialize_MSG_ZGC_HERO_LEAVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_LEAVE>(stream);
}

public void OnResponse_MSG_ZGC_BATTLEPOWER(MemoryStream stream,out string msgName)
{
MSG_ZGC_BATTLEPOWER MSG_ZGC_BATTLEPOWER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLEPOWER>(stream);
msgName = "MSG_ZGC_BATTLEPOWER";
Parser.Parse(MSG_ZGC_BATTLEPOWER);
}
public object Deserialize_MSG_ZGC_BATTLEPOWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLEPOWER>(stream);
}

public void OnResponse_MSG_ZGC_FIELDOBJECT_REVIVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_FIELDOBJECT_REVIVE MSG_ZGC_FIELDOBJECT_REVIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FIELDOBJECT_REVIVE>(stream);
msgName = "MSG_ZGC_FIELDOBJECT_REVIVE";
Parser.Parse(MSG_ZGC_FIELDOBJECT_REVIVE);
}
public object Deserialize_MSG_ZGC_FIELDOBJECT_REVIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FIELDOBJECT_REVIVE>(stream);
}

public void OnResponse_MSG_ZGC_SYNC_CURRENCIES(MemoryStream stream,out string msgName)
{
MSG_ZGC_SYNC_CURRENCIES MSG_ZGC_SYNC_CURRENCIES = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_CURRENCIES>(stream);
msgName = "MSG_ZGC_SYNC_CURRENCIES";
Parser.Parse(MSG_ZGC_SYNC_CURRENCIES);
}
public object Deserialize_MSG_ZGC_SYNC_CURRENCIES(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_CURRENCIES>(stream);
}

public void OnResponse_MSG_ZGC_COUNTER_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_COUNTER_INFO MSG_ZGC_COUNTER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_COUNTER_INFO>(stream);
msgName = "MSG_ZGC_COUNTER_INFO";
Parser.Parse(MSG_ZGC_COUNTER_INFO);
}
public object Deserialize_MSG_ZGC_COUNTER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_COUNTER_INFO>(stream);
}

public void OnResponse_MSG_ZGC_PLAYER_LEVEL(MemoryStream stream,out string msgName)
{
MSG_ZGC_PLAYER_LEVEL MSG_ZGC_PLAYER_LEVEL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PLAYER_LEVEL>(stream);
msgName = "MSG_ZGC_PLAYER_LEVEL";
Parser.Parse(MSG_ZGC_PLAYER_LEVEL);
}
public object Deserialize_MSG_ZGC_PLAYER_LEVEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PLAYER_LEVEL>(stream);
}

public void OnResponse_MSG_ZGC_COUNTER_BUY_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_COUNTER_BUY_COUNT MSG_ZGC_COUNTER_BUY_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_COUNTER_BUY_COUNT>(stream);
msgName = "MSG_ZGC_COUNTER_BUY_COUNT";
Parser.Parse(MSG_ZGC_COUNTER_BUY_COUNT);
}
public object Deserialize_MSG_ZGC_COUNTER_BUY_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_COUNTER_BUY_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_GET_SPECIAL_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_SPECIAL_COUNT MSG_ZGC_GET_SPECIAL_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_SPECIAL_COUNT>(stream);
msgName = "MSG_ZGC_GET_SPECIAL_COUNT";
Parser.Parse(MSG_ZGC_GET_SPECIAL_COUNT);
}
public object Deserialize_MSG_ZGC_GET_SPECIAL_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_SPECIAL_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_BAG_SYNC(MemoryStream stream,out string msgName)
{
MSG_ZGC_BAG_SYNC MSG_ZGC_BAG_SYNC = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BAG_SYNC>(stream);
msgName = "MSG_ZGC_BAG_SYNC";
Parser.Parse(MSG_ZGC_BAG_SYNC);
}
public object Deserialize_MSG_ZGC_BAG_SYNC(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BAG_SYNC>(stream);
}

public void OnResponse_MSG_ZGC_BAG_UPDATE(MemoryStream stream,out string msgName)
{
MSG_ZGC_BAG_UPDATE MSG_ZGC_BAG_UPDATE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BAG_UPDATE>(stream);
msgName = "MSG_ZGC_BAG_UPDATE";
Parser.Parse(MSG_ZGC_BAG_UPDATE);
}
public object Deserialize_MSG_ZGC_BAG_UPDATE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BAG_UPDATE>(stream);
}

public void OnResponse_MSG_ZGC_BAGSPACE_INC(MemoryStream stream,out string msgName)
{
MSG_ZGC_BAGSPACE_INC MSG_ZGC_BAGSPACE_INC = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BAGSPACE_INC>(stream);
msgName = "MSG_ZGC_BAGSPACE_INC";
Parser.Parse(MSG_ZGC_BAGSPACE_INC);
}
public object Deserialize_MSG_ZGC_BAGSPACE_INC(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BAGSPACE_INC>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_USE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_USE MSG_ZGC_ITEM_USE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_USE>(stream);
msgName = "MSG_ZGC_ITEM_USE";
Parser.Parse(MSG_ZGC_ITEM_USE);
}
public object Deserialize_MSG_ZGC_ITEM_USE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_USE>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_SELL(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_SELL MSG_ZGC_ITEM_SELL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_SELL>(stream);
msgName = "MSG_ZGC_ITEM_SELL";
Parser.Parse(MSG_ZGC_ITEM_SELL);
}
public object Deserialize_MSG_ZGC_ITEM_SELL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_SELL>(stream);
}

public void OnResponse_MSG_ZGC_EQUIP_FACEFRAME(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIP_FACEFRAME MSG_ZGC_EQUIP_FACEFRAME = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_FACEFRAME>(stream);
msgName = "MSG_ZGC_EQUIP_FACEFRAME";
Parser.Parse(MSG_ZGC_EQUIP_FACEFRAME);
}
public object Deserialize_MSG_ZGC_EQUIP_FACEFRAME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_FACEFRAME>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_BUY(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_BUY MSG_ZGC_ITEM_BUY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_BUY>(stream);
msgName = "MSG_ZGC_ITEM_BUY";
Parser.Parse(MSG_ZGC_ITEM_BUY);
}
public object Deserialize_MSG_ZGC_ITEM_BUY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_BUY>(stream);
}

public void OnResponse_MSG_ZGC_USE_FIREWORKS(MemoryStream stream,out string msgName)
{
MSG_ZGC_USE_FIREWORKS MSG_ZGC_USE_FIREWORKS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_FIREWORKS>(stream);
msgName = "MSG_ZGC_USE_FIREWORKS";
Parser.Parse(MSG_ZGC_USE_FIREWORKS);
}
public object Deserialize_MSG_ZGC_USE_FIREWORKS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_FIREWORKS>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_COMPOSE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_COMPOSE MSG_ZGC_ITEM_COMPOSE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_COMPOSE>(stream);
msgName = "MSG_ZGC_ITEM_COMPOSE";
Parser.Parse(MSG_ZGC_ITEM_COMPOSE);
}
public object Deserialize_MSG_ZGC_ITEM_COMPOSE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_COMPOSE>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_RESOLVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_RESOLVE MSG_ZGC_ITEM_RESOLVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_RESOLVE>(stream);
msgName = "MSG_ZGC_ITEM_RESOLVE";
Parser.Parse(MSG_ZGC_ITEM_RESOLVE);
}
public object Deserialize_MSG_ZGC_ITEM_RESOLVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_RESOLVE>(stream);
}

public void OnResponse_MSG_ZGC_SOUL_BONE_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_SOUL_BONE_ITEM MSG_ZGC_SOUL_BONE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SOUL_BONE_ITEM>(stream);
msgName = "MSG_ZGC_SOUL_BONE_ITEM";
Parser.Parse(MSG_ZGC_SOUL_BONE_ITEM);
}
public object Deserialize_MSG_ZGC_SOUL_BONE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SOUL_BONE_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_SOULBONE_SMELT_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_SOULBONE_SMELT_RESULT MSG_ZGC_SOULBONE_SMELT_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SOULBONE_SMELT_RESULT>(stream);
msgName = "MSG_ZGC_SOULBONE_SMELT_RESULT";
Parser.Parse(MSG_ZGC_SOULBONE_SMELT_RESULT);
}
public object Deserialize_MSG_ZGC_SOULBONE_SMELT_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SOULBONE_SMELT_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_EQUIP_SOULBONE_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIP_SOULBONE_RESULT MSG_ZGC_EQUIP_SOULBONE_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_SOULBONE_RESULT>(stream);
msgName = "MSG_ZGC_EQUIP_SOULBONE_RESULT";
Parser.Parse(MSG_ZGC_EQUIP_SOULBONE_RESULT);
}
public object Deserialize_MSG_ZGC_EQUIP_SOULBONE_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_SOULBONE_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_FORGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_FORGE MSG_ZGC_ITEM_FORGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_FORGE>(stream);
msgName = "MSG_ZGC_ITEM_FORGE";
Parser.Parse(MSG_ZGC_ITEM_FORGE);
}
public object Deserialize_MSG_ZGC_ITEM_FORGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_FORGE>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_SOULRING MSG_ZGC_ITEM_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_SOULRING>(stream);
msgName = "MSG_ZGC_ITEM_SOULRING";
Parser.Parse(MSG_ZGC_ITEM_SOULRING);
}
public object Deserialize_MSG_ZGC_ITEM_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_NATURE(MemoryStream stream,out string msgName)
{
MSG_ZGC_NATURE MSG_ZGC_NATURE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NATURE>(stream);
msgName = "MSG_ZGC_NATURE";
Parser.Parse(MSG_ZGC_NATURE);
}
public object Deserialize_MSG_ZGC_NATURE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NATURE>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_ID(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_ID MSG_ZGC_ITEM_ID = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_ID>(stream);
msgName = "MSG_ZGC_ITEM_ID";
Parser.Parse(MSG_ZGC_ITEM_ID);
}
public object Deserialize_MSG_ZGC_ITEM_ID(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_ID>(stream);
}

public void OnResponse_MSG_ZGC_FIREWORK_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_FIREWORK_REWARD MSG_ZGC_FIREWORK_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FIREWORK_REWARD>(stream);
msgName = "MSG_ZGC_FIREWORK_REWARD";
Parser.Parse(MSG_ZGC_FIREWORK_REWARD);
}
public object Deserialize_MSG_ZGC_FIREWORK_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FIREWORK_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_BATCH_RESOLVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_BATCH_RESOLVE MSG_ZGC_ITEM_BATCH_RESOLVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_BATCH_RESOLVE>(stream);
msgName = "MSG_ZGC_ITEM_BATCH_RESOLVE";
Parser.Parse(MSG_ZGC_ITEM_BATCH_RESOLVE);
}
public object Deserialize_MSG_ZGC_ITEM_BATCH_RESOLVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_BATCH_RESOLVE>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_USE_BATCH(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_USE_BATCH MSG_ZGC_ITEM_USE_BATCH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_USE_BATCH>(stream);
msgName = "MSG_ZGC_ITEM_USE_BATCH";
Parser.Parse(MSG_ZGC_ITEM_USE_BATCH);
}
public object Deserialize_MSG_ZGC_ITEM_USE_BATCH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_USE_BATCH>(stream);
}

public void OnResponse_MSG_ZGC_RECEIVE_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_RECEIVE_ITEM MSG_ZGC_RECEIVE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECEIVE_ITEM>(stream);
msgName = "MSG_ZGC_RECEIVE_ITEM";
Parser.Parse(MSG_ZGC_RECEIVE_ITEM);
}
public object Deserialize_MSG_ZGC_RECEIVE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECEIVE_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_EMAIL_REMIND(MemoryStream stream,out string msgName)
{
MSG_ZGC_EMAIL_REMIND MSG_ZGC_EMAIL_REMIND = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_REMIND>(stream);
msgName = "MSG_ZGC_EMAIL_REMIND";
Parser.Parse(MSG_ZGC_EMAIL_REMIND);
}
public object Deserialize_MSG_ZGC_EMAIL_REMIND(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_REMIND>(stream);
}

public void OnResponse_MSG_ZGC_EMAIL_OPENE_BOX(MemoryStream stream,out string msgName)
{
MSG_ZGC_EMAIL_OPENE_BOX MSG_ZGC_EMAIL_OPENE_BOX = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_OPENE_BOX>(stream);
msgName = "MSG_ZGC_EMAIL_OPENE_BOX";
Parser.Parse(MSG_ZGC_EMAIL_OPENE_BOX);
}
public object Deserialize_MSG_ZGC_EMAIL_OPENE_BOX(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_OPENE_BOX>(stream);
}

public void OnResponse_MSG_ZGC_EMAIL_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_EMAIL_ITEM MSG_ZGC_EMAIL_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_ITEM>(stream);
msgName = "MSG_ZGC_EMAIL_ITEM";
Parser.Parse(MSG_ZGC_EMAIL_ITEM);
}
public object Deserialize_MSG_ZGC_EMAIL_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_EMAIL_READ(MemoryStream stream,out string msgName)
{
MSG_ZGC_EMAIL_READ MSG_ZGC_EMAIL_READ = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_READ>(stream);
msgName = "MSG_ZGC_EMAIL_READ";
Parser.Parse(MSG_ZGC_EMAIL_READ);
}
public object Deserialize_MSG_ZGC_EMAIL_READ(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_READ>(stream);
}

public void OnResponse_MSG_ZGC_PICKUP_ATTACHMENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_PICKUP_ATTACHMENT MSG_ZGC_PICKUP_ATTACHMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PICKUP_ATTACHMENT>(stream);
msgName = "MSG_ZGC_PICKUP_ATTACHMENT";
Parser.Parse(MSG_ZGC_PICKUP_ATTACHMENT);
}
public object Deserialize_MSG_ZGC_PICKUP_ATTACHMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PICKUP_ATTACHMENT>(stream);
}

public void OnResponse_MSG_ZGC_PICKUP_ATTACHMENT_BATCH(MemoryStream stream,out string msgName)
{
MSG_ZGC_PICKUP_ATTACHMENT_BATCH MSG_ZGC_PICKUP_ATTACHMENT_BATCH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PICKUP_ATTACHMENT_BATCH>(stream);
msgName = "MSG_ZGC_PICKUP_ATTACHMENT_BATCH";
Parser.Parse(MSG_ZGC_PICKUP_ATTACHMENT_BATCH);
}
public object Deserialize_MSG_ZGC_PICKUP_ATTACHMENT_BATCH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PICKUP_ATTACHMENT_BATCH>(stream);
}

public void OnResponse_MSG_ZGC_EMAIL_READ_BATCH(MemoryStream stream,out string msgName)
{
MSG_ZGC_EMAIL_READ_BATCH MSG_ZGC_EMAIL_READ_BATCH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_READ_BATCH>(stream);
msgName = "MSG_ZGC_EMAIL_READ_BATCH";
Parser.Parse(MSG_ZGC_EMAIL_READ_BATCH);
}
public object Deserialize_MSG_ZGC_EMAIL_READ_BATCH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EMAIL_READ_BATCH>(stream);
}

public void OnResponse_MSG_ZGC_SHOP_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOP_ITEM MSG_ZGC_SHOP_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_ITEM>(stream);
msgName = "MSG_ZGC_SHOP_ITEM";
Parser.Parse(MSG_ZGC_SHOP_ITEM);
}
public object Deserialize_MSG_ZGC_SHOP_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_SHOP_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOP_INFO MSG_ZGC_SHOP_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_INFO>(stream);
msgName = "MSG_ZGC_SHOP_INFO";
Parser.Parse(MSG_ZGC_SHOP_INFO);
}
public object Deserialize_MSG_ZGC_SHOP_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_INFO>(stream);
}

public void OnResponse_MSG_ZGC_SHOP_REFRESH(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOP_REFRESH MSG_ZGC_SHOP_REFRESH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_REFRESH>(stream);
msgName = "MSG_ZGC_SHOP_REFRESH";
Parser.Parse(MSG_ZGC_SHOP_REFRESH);
}
public object Deserialize_MSG_ZGC_SHOP_REFRESH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_REFRESH>(stream);
}

public void OnResponse_MSG_ZGC_SHOP_BUY(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOP_BUY MSG_ZGC_SHOP_BUY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_BUY>(stream);
msgName = "MSG_ZGC_SHOP_BUY";
Parser.Parse(MSG_ZGC_SHOP_BUY);
}
public object Deserialize_MSG_ZGC_SHOP_BUY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_BUY>(stream);
}

public void OnResponse_MSG_ZGC_SHOP_SOULBONE_BONUS(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOP_SOULBONE_BONUS MSG_ZGC_SHOP_SOULBONE_BONUS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_SOULBONE_BONUS>(stream);
msgName = "MSG_ZGC_SHOP_SOULBONE_BONUS";
Parser.Parse(MSG_ZGC_SHOP_SOULBONE_BONUS);
}
public object Deserialize_MSG_ZGC_SHOP_SOULBONE_BONUS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_SOULBONE_BONUS>(stream);
}

public void OnResponse_MSG_ZGC_SHOP_SOULBONE_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOP_SOULBONE_REWARD MSG_ZGC_SHOP_SOULBONE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_SOULBONE_REWARD>(stream);
msgName = "MSG_ZGC_SHOP_SOULBONE_REWARD";
Parser.Parse(MSG_ZGC_SHOP_SOULBONE_REWARD);
}
public object Deserialize_MSG_ZGC_SHOP_SOULBONE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_SOULBONE_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_SHOP_DAILY_REFRESH(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOP_DAILY_REFRESH MSG_ZGC_SHOP_DAILY_REFRESH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_DAILY_REFRESH>(stream);
msgName = "MSG_ZGC_SHOP_DAILY_REFRESH";
Parser.Parse(MSG_ZGC_SHOP_DAILY_REFRESH);
}
public object Deserialize_MSG_ZGC_SHOP_DAILY_REFRESH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOP_DAILY_REFRESH>(stream);
}

public void OnResponse_MSG_ZGC_BUY_SHOP_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_BUY_SHOP_ITEM MSG_ZGC_BUY_SHOP_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_SHOP_ITEM>(stream);
msgName = "MSG_ZGC_BUY_SHOP_ITEM";
Parser.Parse(MSG_ZGC_BUY_SHOP_ITEM);
}
public object Deserialize_MSG_ZGC_BUY_SHOP_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_SHOP_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_RECHARGE_HISTORY(MemoryStream stream,out string msgName)
{
MSG_ZGC_RECHARGE_HISTORY MSG_ZGC_RECHARGE_HISTORY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_HISTORY>(stream);
msgName = "MSG_ZGC_RECHARGE_HISTORY";
Parser.Parse(MSG_ZGC_RECHARGE_HISTORY);
}
public object Deserialize_MSG_ZGC_RECHARGE_HISTORY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_HISTORY>(stream);
}

public void OnResponse_MSG_ZGC_RECHARGE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_RECHARGE_INFO MSG_ZGC_RECHARGE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_INFO>(stream);
msgName = "MSG_ZGC_RECHARGE_INFO";
Parser.Parse(MSG_ZGC_RECHARGE_INFO);
}
public object Deserialize_MSG_ZGC_RECHARGE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_INFO>(stream);
}

public void OnResponse_MSG_ZGC_RECHARGE_MANAGER(MemoryStream stream,out string msgName)
{
MSG_ZGC_RECHARGE_MANAGER MSG_ZGC_RECHARGE_MANAGER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_MANAGER>(stream);
msgName = "MSG_ZGC_RECHARGE_MANAGER";
Parser.Parse(MSG_ZGC_RECHARGE_MANAGER);
}
public object Deserialize_MSG_ZGC_RECHARGE_MANAGER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_MANAGER>(stream);
}

public void OnResponse_MSG_ZGC_GET_ORDER_ID(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_ORDER_ID MSG_ZGC_GET_ORDER_ID = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_ORDER_ID>(stream);
msgName = "MSG_ZGC_GET_ORDER_ID";
Parser.Parse(MSG_ZGC_GET_ORDER_ID);
}
public object Deserialize_MSG_ZGC_GET_ORDER_ID(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_ORDER_ID>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_RECOMMEND(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_RECOMMEND MSG_ZGC_FRIEND_RECOMMEND = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_RECOMMEND>(stream);
msgName = "MSG_ZGC_FRIEND_RECOMMEND";
Parser.Parse(MSG_ZGC_FRIEND_RECOMMEND);
}
public object Deserialize_MSG_ZGC_FRIEND_RECOMMEND(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_RECOMMEND>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_SEARCH(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_SEARCH MSG_ZGC_FRIEND_SEARCH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_SEARCH>(stream);
msgName = "MSG_ZGC_FRIEND_SEARCH";
Parser.Parse(MSG_ZGC_FRIEND_SEARCH);
}
public object Deserialize_MSG_ZGC_FRIEND_SEARCH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_SEARCH>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_ADD(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_ADD MSG_ZGC_FRIEND_ADD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_ADD>(stream);
msgName = "MSG_ZGC_FRIEND_ADD";
Parser.Parse(MSG_ZGC_FRIEND_ADD);
}
public object Deserialize_MSG_ZGC_FRIEND_ADD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_ADD>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_DELETE(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_DELETE MSG_ZGC_FRIEND_DELETE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_DELETE>(stream);
msgName = "MSG_ZGC_FRIEND_DELETE";
Parser.Parse(MSG_ZGC_FRIEND_DELETE);
}
public object Deserialize_MSG_ZGC_FRIEND_DELETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_DELETE>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_LIST MSG_ZGC_FRIEND_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_LIST>(stream);
msgName = "MSG_ZGC_FRIEND_LIST";
Parser.Parse(MSG_ZGC_FRIEND_LIST);
}
public object Deserialize_MSG_ZGC_FRIEND_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_LIST>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_BLACK_ADD(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_BLACK_ADD MSG_ZGC_FRIEND_BLACK_ADD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_BLACK_ADD>(stream);
msgName = "MSG_ZGC_FRIEND_BLACK_ADD";
Parser.Parse(MSG_ZGC_FRIEND_BLACK_ADD);
}
public object Deserialize_MSG_ZGC_FRIEND_BLACK_ADD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_BLACK_ADD>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_BLACK_DEL(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_BLACK_DEL MSG_ZGC_FRIEND_BLACK_DEL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_BLACK_DEL>(stream);
msgName = "MSG_ZGC_FRIEND_BLACK_DEL";
Parser.Parse(MSG_ZGC_FRIEND_BLACK_DEL);
}
public object Deserialize_MSG_ZGC_FRIEND_BLACK_DEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_BLACK_DEL>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_BLACK_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_BLACK_LIST MSG_ZGC_FRIEND_BLACK_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_BLACK_LIST>(stream);
msgName = "MSG_ZGC_FRIEND_BLACK_LIST";
Parser.Parse(MSG_ZGC_FRIEND_BLACK_LIST);
}
public object Deserialize_MSG_ZGC_FRIEND_BLACK_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_BLACK_LIST>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_HEART_GIVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_HEART_GIVE MSG_ZGC_FRIEND_HEART_GIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_HEART_GIVE>(stream);
msgName = "MSG_ZGC_FRIEND_HEART_GIVE";
Parser.Parse(MSG_ZGC_FRIEND_HEART_GIVE);
}
public object Deserialize_MSG_ZGC_FRIEND_HEART_GIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_HEART_GIVE>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_HEART_GIVE_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_HEART_GIVE_COUNT MSG_ZGC_FRIEND_HEART_GIVE_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_HEART_GIVE_COUNT>(stream);
msgName = "MSG_ZGC_FRIEND_HEART_GIVE_COUNT";
Parser.Parse(MSG_ZGC_FRIEND_HEART_GIVE_COUNT);
}
public object Deserialize_MSG_ZGC_FRIEND_HEART_GIVE_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_HEART_GIVE_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_HEART_TAKE_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_HEART_TAKE_COUNT MSG_ZGC_FRIEND_HEART_TAKE_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_HEART_TAKE_COUNT>(stream);
msgName = "MSG_ZGC_FRIEND_HEART_TAKE_COUNT";
Parser.Parse(MSG_ZGC_FRIEND_HEART_TAKE_COUNT);
}
public object Deserialize_MSG_ZGC_FRIEND_HEART_TAKE_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_HEART_TAKE_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_HEART_COUNT_BUY(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_HEART_COUNT_BUY MSG_ZGC_FRIEND_HEART_COUNT_BUY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_HEART_COUNT_BUY>(stream);
msgName = "MSG_ZGC_FRIEND_HEART_COUNT_BUY";
Parser.Parse(MSG_ZGC_FRIEND_HEART_COUNT_BUY);
}
public object Deserialize_MSG_ZGC_FRIEND_HEART_COUNT_BUY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_HEART_COUNT_BUY>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_RECENT_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_RECENT_LIST MSG_ZGC_FRIEND_RECENT_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_RECENT_LIST>(stream);
msgName = "MSG_ZGC_FRIEND_RECENT_LIST";
Parser.Parse(MSG_ZGC_FRIEND_RECENT_LIST);
}
public object Deserialize_MSG_ZGC_FRIEND_RECENT_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_RECENT_LIST>(stream);
}

public void OnResponse_MSG_ZGC_RANKING_FRIEND_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_RANKING_FRIEND_LIST MSG_ZGC_RANKING_FRIEND_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANKING_FRIEND_LIST>(stream);
msgName = "MSG_ZGC_RANKING_FRIEND_LIST";
Parser.Parse(MSG_ZGC_RANKING_FRIEND_LIST);
}
public object Deserialize_MSG_ZGC_RANKING_FRIEND_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANKING_FRIEND_LIST>(stream);
}

public void OnResponse_MSG_ZGC_RANKING_ALL_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_RANKING_ALL_LIST MSG_ZGC_RANKING_ALL_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANKING_ALL_LIST>(stream);
msgName = "MSG_ZGC_RANKING_ALL_LIST";
Parser.Parse(MSG_ZGC_RANKING_ALL_LIST);
}
public object Deserialize_MSG_ZGC_RANKING_ALL_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANKING_ALL_LIST>(stream);
}

public void OnResponse_MSG_ZGC_RANKING_NEARBY_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_RANKING_NEARBY_LIST MSG_ZGC_RANKING_NEARBY_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANKING_NEARBY_LIST>(stream);
msgName = "MSG_ZGC_RANKING_NEARBY_LIST";
Parser.Parse(MSG_ZGC_RANKING_NEARBY_LIST);
}
public object Deserialize_MSG_ZGC_RANKING_NEARBY_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANKING_NEARBY_LIST>(stream);
}

public void OnResponse_MSG_ZGC_REPAY_FRIENDS_HEART(MemoryStream stream,out string msgName)
{
MSG_ZGC_REPAY_FRIENDS_HEART MSG_ZGC_REPAY_FRIENDS_HEART = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REPAY_FRIENDS_HEART>(stream);
msgName = "MSG_ZGC_REPAY_FRIENDS_HEART";
Parser.Parse(MSG_ZGC_REPAY_FRIENDS_HEART);
}
public object Deserialize_MSG_ZGC_REPAY_FRIENDS_HEART(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REPAY_FRIENDS_HEART>(stream);
}

public void OnResponse_MSG_ZGC_CREATE_GUILD(MemoryStream stream,out string msgName)
{
MSG_ZGC_CREATE_GUILD MSG_ZGC_CREATE_GUILD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CREATE_GUILD>(stream);
msgName = "MSG_ZGC_CREATE_GUILD";
Parser.Parse(MSG_ZGC_CREATE_GUILD);
}
public object Deserialize_MSG_ZGC_CREATE_GUILD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CREATE_GUILD>(stream);
}

public void OnResponse_MSG_ZGC_CHAT_TRUMPET(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAT_TRUMPET MSG_ZGC_CHAT_TRUMPET = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_TRUMPET>(stream);
msgName = "MSG_ZGC_CHAT_TRUMPET";
Parser.Parse(MSG_ZGC_CHAT_TRUMPET);
}
public object Deserialize_MSG_ZGC_CHAT_TRUMPET(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_TRUMPET>(stream);
}

public void OnResponse_MSG_ZGC_CHAT_TRUMPET_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAT_TRUMPET_RESULT MSG_ZGC_CHAT_TRUMPET_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_TRUMPET_RESULT>(stream);
msgName = "MSG_ZGC_CHAT_TRUMPET_RESULT";
Parser.Parse(MSG_ZGC_CHAT_TRUMPET_RESULT);
}
public object Deserialize_MSG_ZGC_CHAT_TRUMPET_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_TRUMPET_RESULT>(stream);
}

public void OnResponse_MSG_GC_ANNOUNCEMENT(MemoryStream stream,out string msgName)
{
MSG_GC_ANNOUNCEMENT MSG_GC_ANNOUNCEMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ANNOUNCEMENT>(stream);
msgName = "MSG_GC_ANNOUNCEMENT";
Parser.Parse(MSG_GC_ANNOUNCEMENT);
}
public object Deserialize_MSG_GC_ANNOUNCEMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_ANNOUNCEMENT>(stream);
}

public void OnResponse_MSG_ZGC_NEARBY_EMOJI(MemoryStream stream,out string msgName)
{
MSG_ZGC_NEARBY_EMOJI MSG_ZGC_NEARBY_EMOJI = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEARBY_EMOJI>(stream);
msgName = "MSG_ZGC_NEARBY_EMOJI";
Parser.Parse(MSG_ZGC_NEARBY_EMOJI);
}
public object Deserialize_MSG_ZGC_NEARBY_EMOJI(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEARBY_EMOJI>(stream);
}

public void OnResponse_MSG_ZGC_TIP_OFF(MemoryStream stream,out string msgName)
{
MSG_ZGC_TIP_OFF MSG_ZGC_TIP_OFF = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TIP_OFF>(stream);
msgName = "MSG_ZGC_TIP_OFF";
Parser.Parse(MSG_ZGC_TIP_OFF);
}
public object Deserialize_MSG_ZGC_TIP_OFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TIP_OFF>(stream);
}

public void OnResponse_MSG_ZGC_CHAT_BROADCAST(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAT_BROADCAST MSG_ZGC_CHAT_BROADCAST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_BROADCAST>(stream);
msgName = "MSG_ZGC_CHAT_BROADCAST";
Parser.Parse(MSG_ZGC_CHAT_BROADCAST);
}
public object Deserialize_MSG_ZGC_CHAT_BROADCAST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_BROADCAST>(stream);
}

public void OnResponse_MSG_ZGC_SILENCE(MemoryStream stream,out string msgName)
{
MSG_ZGC_SILENCE MSG_ZGC_SILENCE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SILENCE>(stream);
msgName = "MSG_ZGC_SILENCE";
Parser.Parse(MSG_ZGC_SILENCE);
}
public object Deserialize_MSG_ZGC_SILENCE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SILENCE>(stream);
}

public void OnResponse_MSG_ZGC_ACTIVITY_CHAT_BUBBLE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ACTIVITY_CHAT_BUBBLE MSG_ZGC_ACTIVITY_CHAT_BUBBLE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_CHAT_BUBBLE>(stream);
msgName = "MSG_ZGC_ACTIVITY_CHAT_BUBBLE";
Parser.Parse(MSG_ZGC_ACTIVITY_CHAT_BUBBLE);
}
public object Deserialize_MSG_ZGC_ACTIVITY_CHAT_BUBBLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_CHAT_BUBBLE>(stream);
}

public void OnResponse_MSG_ZGC_CHECK_CHATLIMIT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHECK_CHATLIMIT MSG_ZGC_CHECK_CHATLIMIT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHECK_CHATLIMIT>(stream);
msgName = "MSG_ZGC_CHECK_CHATLIMIT";
Parser.Parse(MSG_ZGC_CHECK_CHATLIMIT);
}
public object Deserialize_MSG_ZGC_CHECK_CHATLIMIT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHECK_CHATLIMIT>(stream);
}

public void OnResponse_MSG_ZGC_BUY_TRUMPET(MemoryStream stream,out string msgName)
{
MSG_ZGC_BUY_TRUMPET MSG_ZGC_BUY_TRUMPET = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_TRUMPET>(stream);
msgName = "MSG_ZGC_BUY_TRUMPET";
Parser.Parse(MSG_ZGC_BUY_TRUMPET);
}
public object Deserialize_MSG_ZGC_BUY_TRUMPET(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_TRUMPET>(stream);
}

public void OnResponse_MSG_ZGC_CHAT_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAT_INFO MSG_ZGC_CHAT_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_INFO>(stream);
msgName = "MSG_ZGC_CHAT_INFO";
Parser.Parse(MSG_ZGC_CHAT_INFO);
}
public object Deserialize_MSG_ZGC_CHAT_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CHAT_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAT_LIST MSG_ZGC_CHAT_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_LIST>(stream);
msgName = "MSG_ZGC_CHAT_LIST";
Parser.Parse(MSG_ZGC_CHAT_LIST);
}
public object Deserialize_MSG_ZGC_CHAT_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT_LIST>(stream);
}

public void OnResponse_MSG_ZGC_CHAT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAT MSG_ZGC_CHAT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT>(stream);
msgName = "MSG_ZGC_CHAT";
Parser.Parse(MSG_ZGC_CHAT);
}
public object Deserialize_MSG_ZGC_CHAT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAT>(stream);
}

public void OnResponse_MSG_ZGC_NEW_BUBBLE_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_NEW_BUBBLE_LIST MSG_ZGC_NEW_BUBBLE_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_BUBBLE_LIST>(stream);
msgName = "MSG_ZGC_NEW_BUBBLE_LIST";
Parser.Parse(MSG_ZGC_NEW_BUBBLE_LIST);
}
public object Deserialize_MSG_ZGC_NEW_BUBBLE_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_BUBBLE_LIST>(stream);
}

public void OnResponse_MSG_ZGC_TASK_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_TASK_INFO MSG_ZGC_TASK_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_INFO>(stream);
msgName = "MSG_ZGC_TASK_INFO";
Parser.Parse(MSG_ZGC_TASK_INFO);
}
public object Deserialize_MSG_ZGC_TASK_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_INFO>(stream);
}

public void OnResponse_MSG_ZGC_TASK_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TASK_CHANGE MSG_ZGC_TASK_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_CHANGE>(stream);
msgName = "MSG_ZGC_TASK_CHANGE";
Parser.Parse(MSG_ZGC_TASK_CHANGE);
}
public object Deserialize_MSG_ZGC_TASK_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_GET_TASK_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_TASK_RESULT MSG_ZGC_GET_TASK_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_TASK_RESULT>(stream);
msgName = "MSG_ZGC_GET_TASK_RESULT";
Parser.Parse(MSG_ZGC_GET_TASK_RESULT);
}
public object Deserialize_MSG_ZGC_GET_TASK_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_TASK_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_TASK_COLLECT(MemoryStream stream,out string msgName)
{
MSG_ZGC_TASK_COLLECT MSG_ZGC_TASK_COLLECT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_COLLECT>(stream);
msgName = "MSG_ZGC_TASK_COLLECT";
Parser.Parse(MSG_ZGC_TASK_COLLECT);
}
public object Deserialize_MSG_ZGC_TASK_COLLECT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_COLLECT>(stream);
}

public void OnResponse_MSG_ZGC_TASK_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TASK_COMPLETE MSG_ZGC_TASK_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_COMPLETE>(stream);
msgName = "MSG_ZGC_TASK_COMPLETE";
Parser.Parse(MSG_ZGC_TASK_COMPLETE);
}
public object Deserialize_MSG_ZGC_TASK_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASK_COMPLETE>(stream);
}

public void OnResponse_MSG_ZGC_USE_TASKFLY_ANSWER(MemoryStream stream,out string msgName)
{
MSG_ZGC_USE_TASKFLY_ANSWER MSG_ZGC_USE_TASKFLY_ANSWER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_TASKFLY_ANSWER>(stream);
msgName = "MSG_ZGC_USE_TASKFLY_ANSWER";
Parser.Parse(MSG_ZGC_USE_TASKFLY_ANSWER);
}
public object Deserialize_MSG_ZGC_USE_TASKFLY_ANSWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_TASKFLY_ANSWER>(stream);
}

public void OnResponse_MSG_ZGC_TASKFLY_POSITION_SETDONE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TASKFLY_POSITION_SETDONE MSG_ZGC_TASKFLY_POSITION_SETDONE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASKFLY_POSITION_SETDONE>(stream);
msgName = "MSG_ZGC_TASKFLY_POSITION_SETDONE";
Parser.Parse(MSG_ZGC_TASKFLY_POSITION_SETDONE);
}
public object Deserialize_MSG_ZGC_TASKFLY_POSITION_SETDONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TASKFLY_POSITION_SETDONE>(stream);
}

public void OnResponse_MSG_ZGC_ACTIVITY_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_ACTIVITY_LIST MSG_ZGC_ACTIVITY_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_LIST>(stream);
msgName = "MSG_ZGC_ACTIVITY_LIST";
Parser.Parse(MSG_ZGC_ACTIVITY_LIST);
}
public object Deserialize_MSG_ZGC_ACTIVITY_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_LIST>(stream);
}

public void OnResponse_MSG_ZGC_ACTIVITY_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_ACTIVITY_INFO MSG_ZGC_ACTIVITY_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_INFO>(stream);
msgName = "MSG_ZGC_ACTIVITY_INFO";
Parser.Parse(MSG_ZGC_ACTIVITY_INFO);
}
public object Deserialize_MSG_ZGC_ACTIVITY_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_INFO>(stream);
}

public void OnResponse_MSG_ZGC_ACTIVITY_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ACTIVITY_CHANGE MSG_ZGC_ACTIVITY_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_CHANGE>(stream);
msgName = "MSG_ZGC_ACTIVITY_CHANGE";
Parser.Parse(MSG_ZGC_ACTIVITY_CHANGE);
}
public object Deserialize_MSG_ZGC_ACTIVITY_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_ACTIVITY_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ACTIVITY_COMPLETE MSG_ZGC_ACTIVITY_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_COMPLETE>(stream);
msgName = "MSG_ZGC_ACTIVITY_COMPLETE";
Parser.Parse(MSG_ZGC_ACTIVITY_COMPLETE);
}
public object Deserialize_MSG_ZGC_ACTIVITY_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_COMPLETE>(stream);
}

public void OnResponse_MSG_ZGC_QUESTIONNAIRE_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_ZGC_QUESTIONNAIRE_COMPLETE MSG_ZGC_QUESTIONNAIRE_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_QUESTIONNAIRE_COMPLETE>(stream);
msgName = "MSG_ZGC_QUESTIONNAIRE_COMPLETE";
Parser.Parse(MSG_ZGC_QUESTIONNAIRE_COMPLETE);
}
public object Deserialize_MSG_ZGC_QUESTIONNAIRE_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_QUESTIONNAIRE_COMPLETE>(stream);
}

public void OnResponse_MSG_GC_LOGIN_WAIT_QUEUE(MemoryStream stream,out string msgName)
{
MSG_GC_LOGIN_WAIT_QUEUE MSG_GC_LOGIN_WAIT_QUEUE = MessagePacker.ProtobufHelper.Deserialize<MSG_GC_LOGIN_WAIT_QUEUE>(stream);
msgName = "MSG_GC_LOGIN_WAIT_QUEUE";
Parser.Parse(MSG_GC_LOGIN_WAIT_QUEUE);
}
public object Deserialize_MSG_GC_LOGIN_WAIT_QUEUE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GC_LOGIN_WAIT_QUEUE>(stream);
}

public void OnResponse_MSG_ZGC_DAILY_QUESTION_COUNTER(MemoryStream stream,out string msgName)
{
MSG_ZGC_DAILY_QUESTION_COUNTER MSG_ZGC_DAILY_QUESTION_COUNTER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DAILY_QUESTION_COUNTER>(stream);
msgName = "MSG_ZGC_DAILY_QUESTION_COUNTER";
Parser.Parse(MSG_ZGC_DAILY_QUESTION_COUNTER);
}
public object Deserialize_MSG_ZGC_DAILY_QUESTION_COUNTER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DAILY_QUESTION_COUNTER>(stream);
}

public void OnResponse_MSG_ZGC_DAILY_QUESTION_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_DAILY_QUESTION_REWARD MSG_ZGC_DAILY_QUESTION_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DAILY_QUESTION_REWARD>(stream);
msgName = "MSG_ZGC_DAILY_QUESTION_REWARD";
Parser.Parse(MSG_ZGC_DAILY_QUESTION_REWARD);
}
public object Deserialize_MSG_ZGC_DAILY_QUESTION_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DAILY_QUESTION_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_ACTIVITY_TYPE_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ACTIVITY_TYPE_COMPLETE MSG_ZGC_ACTIVITY_TYPE_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_TYPE_COMPLETE>(stream);
msgName = "MSG_ZGC_ACTIVITY_TYPE_COMPLETE";
Parser.Parse(MSG_ZGC_ACTIVITY_TYPE_COMPLETE);
}
public object Deserialize_MSG_ZGC_ACTIVITY_TYPE_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_TYPE_COMPLETE>(stream);
}

public void OnResponse_MSG_ZGC_ACTIVITY_RELATED_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ACTIVITY_RELATED_COMPLETE MSG_ZGC_ACTIVITY_RELATED_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_RELATED_COMPLETE>(stream);
msgName = "MSG_ZGC_ACTIVITY_RELATED_COMPLETE";
Parser.Parse(MSG_ZGC_ACTIVITY_RELATED_COMPLETE);
}
public object Deserialize_MSG_ZGC_ACTIVITY_RELATED_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVITY_RELATED_COMPLETE>(stream);
}

public void OnResponse_MSG_ZGC_SHOW_PLAYER(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOW_PLAYER MSG_ZGC_SHOW_PLAYER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_PLAYER>(stream);
msgName = "MSG_ZGC_SHOW_PLAYER";
Parser.Parse(MSG_ZGC_SHOW_PLAYER);
}
public object Deserialize_MSG_ZGC_SHOW_PLAYER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_PLAYER>(stream);
}

public void OnResponse_MSG_ZGC_CHANGE_NAME(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHANGE_NAME MSG_ZGC_CHANGE_NAME = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_NAME>(stream);
msgName = "MSG_ZGC_CHANGE_NAME";
Parser.Parse(MSG_ZGC_CHANGE_NAME);
}
public object Deserialize_MSG_ZGC_CHANGE_NAME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_NAME>(stream);
}

public void OnResponse_MSG_ZGC_SHOW_FACEICON(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOW_FACEICON MSG_ZGC_SHOW_FACEICON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_FACEICON>(stream);
msgName = "MSG_ZGC_SHOW_FACEICON";
Parser.Parse(MSG_ZGC_SHOW_FACEICON);
}
public object Deserialize_MSG_ZGC_SHOW_FACEICON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_FACEICON>(stream);
}

public void OnResponse_MSG_ZGC_SHOW_FACEJPG(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOW_FACEJPG MSG_ZGC_SHOW_FACEJPG = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_FACEJPG>(stream);
msgName = "MSG_ZGC_SHOW_FACEJPG";
Parser.Parse(MSG_ZGC_SHOW_FACEJPG);
}
public object Deserialize_MSG_ZGC_SHOW_FACEJPG(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_FACEJPG>(stream);
}

public void OnResponse_MSG_ZGC_SET_SEX(MemoryStream stream,out string msgName)
{
MSG_ZGC_SET_SEX MSG_ZGC_SET_SEX = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SET_SEX>(stream);
msgName = "MSG_ZGC_SET_SEX";
Parser.Parse(MSG_ZGC_SET_SEX);
}
public object Deserialize_MSG_ZGC_SET_SEX(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SET_SEX>(stream);
}

public void OnResponse_MSG_ZGC_SET_BIRTHDAY(MemoryStream stream,out string msgName)
{
MSG_ZGC_SET_BIRTHDAY MSG_ZGC_SET_BIRTHDAY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SET_BIRTHDAY>(stream);
msgName = "MSG_ZGC_SET_BIRTHDAY";
Parser.Parse(MSG_ZGC_SET_BIRTHDAY);
}
public object Deserialize_MSG_ZGC_SET_BIRTHDAY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SET_BIRTHDAY>(stream);
}

public void OnResponse_MSG_ZGC_SET_SIGNATURE(MemoryStream stream,out string msgName)
{
MSG_ZGC_SET_SIGNATURE MSG_ZGC_SET_SIGNATURE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SET_SIGNATURE>(stream);
msgName = "MSG_ZGC_SET_SIGNATURE";
Parser.Parse(MSG_ZGC_SET_SIGNATURE);
}
public object Deserialize_MSG_ZGC_SET_SIGNATURE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SET_SIGNATURE>(stream);
}

public void OnResponse_MSG_ZGC_SHOW_VOICE(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOW_VOICE MSG_ZGC_SHOW_VOICE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_VOICE>(stream);
msgName = "MSG_ZGC_SHOW_VOICE";
Parser.Parse(MSG_ZGC_SHOW_VOICE);
}
public object Deserialize_MSG_ZGC_SHOW_VOICE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_VOICE>(stream);
}

public void OnResponse_MSG_ZGC_PRESENT_GIFT(MemoryStream stream,out string msgName)
{
MSG_ZGC_PRESENT_GIFT MSG_ZGC_PRESENT_GIFT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PRESENT_GIFT>(stream);
msgName = "MSG_ZGC_PRESENT_GIFT";
Parser.Parse(MSG_ZGC_PRESENT_GIFT);
}
public object Deserialize_MSG_ZGC_PRESENT_GIFT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PRESENT_GIFT>(stream);
}

public void OnResponse_MSG_ZGC_SET_SOCIAL_NUM(MemoryStream stream,out string msgName)
{
MSG_ZGC_SET_SOCIAL_NUM MSG_ZGC_SET_SOCIAL_NUM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SET_SOCIAL_NUM>(stream);
msgName = "MSG_ZGC_SET_SOCIAL_NUM";
Parser.Parse(MSG_ZGC_SET_SOCIAL_NUM);
}
public object Deserialize_MSG_ZGC_SET_SOCIAL_NUM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SET_SOCIAL_NUM>(stream);
}

public void OnResponse_MSG_ZGC_GET_SOCIAL_NUM(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_SOCIAL_NUM MSG_ZGC_GET_SOCIAL_NUM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_SOCIAL_NUM>(stream);
msgName = "MSG_ZGC_GET_SOCIAL_NUM";
Parser.Parse(MSG_ZGC_GET_SOCIAL_NUM);
}
public object Deserialize_MSG_ZGC_GET_SOCIAL_NUM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_SOCIAL_NUM>(stream);
}

public void OnResponse_MSG_ZGC_GEOGRAPHY(MemoryStream stream,out string msgName)
{
MSG_ZGC_GEOGRAPHY MSG_ZGC_GEOGRAPHY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GEOGRAPHY>(stream);
msgName = "MSG_ZGC_GEOGRAPHY";
Parser.Parse(MSG_ZGC_GEOGRAPHY);
}
public object Deserialize_MSG_ZGC_GEOGRAPHY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GEOGRAPHY>(stream);
}

public void OnResponse_MSG_ZGC_UPDATE_SOME_SHOW(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPDATE_SOME_SHOW MSG_ZGC_UPDATE_SOME_SHOW = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_SOME_SHOW>(stream);
msgName = "MSG_ZGC_UPDATE_SOME_SHOW";
Parser.Parse(MSG_ZGC_UPDATE_SOME_SHOW);
}
public object Deserialize_MSG_ZGC_UPDATE_SOME_SHOW(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_SOME_SHOW>(stream);
}

public void OnResponse_MSG_ZGC_SHOW_CAREER(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOW_CAREER MSG_ZGC_SHOW_CAREER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_CAREER>(stream);
msgName = "MSG_ZGC_SHOW_CAREER";
Parser.Parse(MSG_ZGC_SHOW_CAREER);
}
public object Deserialize_MSG_ZGC_SHOW_CAREER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_CAREER>(stream);
}

public void OnResponse_MSG_ZGC_CAREER_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAREER_ITEM MSG_ZGC_CAREER_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAREER_ITEM>(stream);
msgName = "MSG_ZGC_CAREER_ITEM";
Parser.Parse(MSG_ZGC_CAREER_ITEM);
}
public object Deserialize_MSG_ZGC_CAREER_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAREER_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_GET_GIFTRECORD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_GIFTRECORD MSG_ZGC_GET_GIFTRECORD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_GIFTRECORD>(stream);
msgName = "MSG_ZGC_GET_GIFTRECORD";
Parser.Parse(MSG_ZGC_GET_GIFTRECORD);
}
public object Deserialize_MSG_ZGC_GET_GIFTRECORD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_GIFTRECORD>(stream);
}

public void OnResponse_MSG_ZGC_TITLE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_TITLE_INFO MSG_ZGC_TITLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TITLE_INFO>(stream);
msgName = "MSG_ZGC_TITLE_INFO";
Parser.Parse(MSG_ZGC_TITLE_INFO);
}
public object Deserialize_MSG_ZGC_TITLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TITLE_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CHANGE_TITLE_ANSWER(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHANGE_TITLE_ANSWER MSG_ZGC_CHANGE_TITLE_ANSWER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_TITLE_ANSWER>(stream);
msgName = "MSG_ZGC_CHANGE_TITLE_ANSWER";
Parser.Parse(MSG_ZGC_CHANGE_TITLE_ANSWER);
}
public object Deserialize_MSG_ZGC_CHANGE_TITLE_ANSWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_TITLE_ANSWER>(stream);
}

public void OnResponse_MSG_ZGC_NOTIFY_PLAYER_SHOW(MemoryStream stream,out string msgName)
{
MSG_ZGC_NOTIFY_PLAYER_SHOW MSG_ZGC_NOTIFY_PLAYER_SHOW = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NOTIFY_PLAYER_SHOW>(stream);
msgName = "MSG_ZGC_NOTIFY_PLAYER_SHOW";
Parser.Parse(MSG_ZGC_NOTIFY_PLAYER_SHOW);
}
public object Deserialize_MSG_ZGC_NOTIFY_PLAYER_SHOW(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NOTIFY_PLAYER_SHOW>(stream);
}

public void OnResponse_MSG_ZRZ_RETURN_PLAYER_SHOW(MemoryStream stream,out string msgName)
{
MSG_ZRZ_RETURN_PLAYER_SHOW MSG_ZRZ_RETURN_PLAYER_SHOW = MessagePacker.ProtobufHelper.Deserialize<MSG_ZRZ_RETURN_PLAYER_SHOW>(stream);
msgName = "MSG_ZRZ_RETURN_PLAYER_SHOW";
Parser.Parse(MSG_ZRZ_RETURN_PLAYER_SHOW);
}
public object Deserialize_MSG_ZRZ_RETURN_PLAYER_SHOW(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZRZ_RETURN_PLAYER_SHOW>(stream);
}

public void OnResponse_MSG_ZR_ADD_PLAYER_SHOW(MemoryStream stream,out string msgName)
{
MSG_ZR_ADD_PLAYER_SHOW MSG_ZR_ADD_PLAYER_SHOW = MessagePacker.ProtobufHelper.Deserialize<MSG_ZR_ADD_PLAYER_SHOW>(stream);
msgName = "MSG_ZR_ADD_PLAYER_SHOW";
Parser.Parse(MSG_ZR_ADD_PLAYER_SHOW);
}
public object Deserialize_MSG_ZR_ADD_PLAYER_SHOW(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZR_ADD_PLAYER_SHOW>(stream);
}

public void OnResponse_MSG_ZGC_NEW_TITLE(MemoryStream stream,out string msgName)
{
MSG_ZGC_NEW_TITLE MSG_ZGC_NEW_TITLE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_TITLE>(stream);
msgName = "MSG_ZGC_NEW_TITLE";
Parser.Parse(MSG_ZGC_NEW_TITLE);
}
public object Deserialize_MSG_ZGC_NEW_TITLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_TITLE>(stream);
}

public void OnResponse_MSG_ZGC_TITLE_CONDITION_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_TITLE_CONDITION_COUNT MSG_ZGC_TITLE_CONDITION_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TITLE_CONDITION_COUNT>(stream);
msgName = "MSG_ZGC_TITLE_CONDITION_COUNT";
Parser.Parse(MSG_ZGC_TITLE_CONDITION_COUNT);
}
public object Deserialize_MSG_ZGC_TITLE_CONDITION_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TITLE_CONDITION_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_LOOK_TITLE(MemoryStream stream,out string msgName)
{
MSG_ZGC_LOOK_TITLE MSG_ZGC_LOOK_TITLE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LOOK_TITLE>(stream);
msgName = "MSG_ZGC_LOOK_TITLE";
Parser.Parse(MSG_ZGC_LOOK_TITLE);
}
public object Deserialize_MSG_ZGC_LOOK_TITLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LOOK_TITLE>(stream);
}

public void OnResponse_MSG_ZGC_UPLOAD_PHOTO(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPLOAD_PHOTO MSG_ZGC_UPLOAD_PHOTO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPLOAD_PHOTO>(stream);
msgName = "MSG_ZGC_UPLOAD_PHOTO";
Parser.Parse(MSG_ZGC_UPLOAD_PHOTO);
}
public object Deserialize_MSG_ZGC_UPLOAD_PHOTO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPLOAD_PHOTO>(stream);
}

public void OnResponse_MSG_ZGC_REMOVE_PHOTO(MemoryStream stream,out string msgName)
{
MSG_ZGC_REMOVE_PHOTO MSG_ZGC_REMOVE_PHOTO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REMOVE_PHOTO>(stream);
msgName = "MSG_ZGC_REMOVE_PHOTO";
Parser.Parse(MSG_ZGC_REMOVE_PHOTO);
}
public object Deserialize_MSG_ZGC_REMOVE_PHOTO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REMOVE_PHOTO>(stream);
}

public void OnResponse_MSG_ZGC_PHOTO_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_PHOTO_LIST MSG_ZGC_PHOTO_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PHOTO_LIST>(stream);
msgName = "MSG_ZGC_PHOTO_LIST";
Parser.Parse(MSG_ZGC_PHOTO_LIST);
}
public object Deserialize_MSG_ZGC_PHOTO_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PHOTO_LIST>(stream);
}

public void OnResponse_MSG_ZGC_POP_RANK(MemoryStream stream,out string msgName)
{
MSG_ZGC_POP_RANK MSG_ZGC_POP_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_POP_RANK>(stream);
msgName = "MSG_ZGC_POP_RANK";
Parser.Parse(MSG_ZGC_POP_RANK);
}
public object Deserialize_MSG_ZGC_POP_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_POP_RANK>(stream);
}

public void OnResponse_MSG_ZGC_RADIO_ALL_ANCHOR_RANK(MemoryStream stream,out string msgName)
{
MSG_ZGC_RADIO_ALL_ANCHOR_RANK MSG_ZGC_RADIO_ALL_ANCHOR_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_ALL_ANCHOR_RANK>(stream);
msgName = "MSG_ZGC_RADIO_ALL_ANCHOR_RANK";
Parser.Parse(MSG_ZGC_RADIO_ALL_ANCHOR_RANK);
}
public object Deserialize_MSG_ZGC_RADIO_ALL_ANCHOR_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_ALL_ANCHOR_RANK>(stream);
}

public void OnResponse_MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK(MemoryStream stream,out string msgName)
{
MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK>(stream);
msgName = "MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK";
Parser.Parse(MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK);
}
public object Deserialize_MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK>(stream);
}

public void OnResponse_MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK(MemoryStream stream,out string msgName)
{
MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK>(stream);
msgName = "MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK";
Parser.Parse(MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK);
}
public object Deserialize_MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK>(stream);
}

public void OnResponse_MSG_ZGC_RADIO_CONTRIBUTION_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_RADIO_CONTRIBUTION_REWARD MSG_ZGC_RADIO_CONTRIBUTION_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_CONTRIBUTION_REWARD>(stream);
msgName = "MSG_ZGC_RADIO_CONTRIBUTION_REWARD";
Parser.Parse(MSG_ZGC_RADIO_CONTRIBUTION_REWARD);
}
public object Deserialize_MSG_ZGC_RADIO_CONTRIBUTION_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_CONTRIBUTION_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_RADIO_GIFT(MemoryStream stream,out string msgName)
{
MSG_ZGC_RADIO_GIFT MSG_ZGC_RADIO_GIFT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_GIFT>(stream);
msgName = "MSG_ZGC_RADIO_GIFT";
Parser.Parse(MSG_ZGC_RADIO_GIFT);
}
public object Deserialize_MSG_ZGC_RADIO_GIFT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RADIO_GIFT>(stream);
}

public void OnResponse_MSG_ZGC_ANCHOR_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_ANCHOR_INFO MSG_ZGC_ANCHOR_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ANCHOR_INFO>(stream);
msgName = "MSG_ZGC_ANCHOR_INFO";
Parser.Parse(MSG_ZGC_ANCHOR_INFO);
}
public object Deserialize_MSG_ZGC_ANCHOR_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ANCHOR_INFO>(stream);
}

public void OnResponse_MSG_ZGC_DAMAGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_DAMAGE MSG_ZGC_DAMAGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DAMAGE>(stream);
msgName = "MSG_ZGC_DAMAGE";
Parser.Parse(MSG_ZGC_DAMAGE);
}
public object Deserialize_MSG_ZGC_DAMAGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DAMAGE>(stream);
}

public void OnResponse_MSG_ZGC_SKILL_START(MemoryStream stream,out string msgName)
{
MSG_ZGC_SKILL_START MSG_ZGC_SKILL_START = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_START>(stream);
msgName = "MSG_ZGC_SKILL_START";
Parser.Parse(MSG_ZGC_SKILL_START);
}
public object Deserialize_MSG_ZGC_SKILL_START(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_START>(stream);
}

public void OnResponse_MSG_ZGC_SKILL_EFF(MemoryStream stream,out string msgName)
{
MSG_ZGC_SKILL_EFF MSG_ZGC_SKILL_EFF = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_EFF>(stream);
msgName = "MSG_ZGC_SKILL_EFF";
Parser.Parse(MSG_ZGC_SKILL_EFF);
}
public object Deserialize_MSG_ZGC_SKILL_EFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_EFF>(stream);
}

public void OnResponse_MSG_ZGC_SKILL_ALARM(MemoryStream stream,out string msgName)
{
MSG_ZGC_SKILL_ALARM MSG_ZGC_SKILL_ALARM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ALARM>(stream);
msgName = "MSG_ZGC_SKILL_ALARM";
Parser.Parse(MSG_ZGC_SKILL_ALARM);
}
public object Deserialize_MSG_ZGC_SKILL_ALARM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ALARM>(stream);
}

public void OnResponse_MSG_ZGC_SKILL_ENERGY(MemoryStream stream,out string msgName)
{
MSG_ZGC_SKILL_ENERGY MSG_ZGC_SKILL_ENERGY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ENERGY>(stream);
msgName = "MSG_ZGC_SKILL_ENERGY";
Parser.Parse(MSG_ZGC_SKILL_ENERGY);
}
public object Deserialize_MSG_ZGC_SKILL_ENERGY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ENERGY>(stream);
}

public void OnResponse_MSG_ZGC_SKILL_ENERGY_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_SKILL_ENERGY_LIST MSG_ZGC_SKILL_ENERGY_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ENERGY_LIST>(stream);
msgName = "MSG_ZGC_SKILL_ENERGY_LIST";
Parser.Parse(MSG_ZGC_SKILL_ENERGY_LIST);
}
public object Deserialize_MSG_ZGC_SKILL_ENERGY_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ENERGY_LIST>(stream);
}

public void OnResponse_MSG_ZGC_HERO_SKILL_READY(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_SKILL_READY MSG_ZGC_HERO_SKILL_READY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_SKILL_READY>(stream);
msgName = "MSG_ZGC_HERO_SKILL_READY";
Parser.Parse(MSG_ZGC_HERO_SKILL_READY);
}
public object Deserialize_MSG_ZGC_HERO_SKILL_READY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_SKILL_READY>(stream);
}

public void OnResponse_MSG_ZGC_CAST_HERO_SKILL(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAST_HERO_SKILL MSG_ZGC_CAST_HERO_SKILL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAST_HERO_SKILL>(stream);
msgName = "MSG_ZGC_CAST_HERO_SKILL";
Parser.Parse(MSG_ZGC_CAST_HERO_SKILL);
}
public object Deserialize_MSG_ZGC_CAST_HERO_SKILL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAST_HERO_SKILL>(stream);
}

public void OnResponse_MSG_ZGC_ADD_NORMAL_SKILL_ENERGY(MemoryStream stream,out string msgName)
{
MSG_ZGC_ADD_NORMAL_SKILL_ENERGY MSG_ZGC_ADD_NORMAL_SKILL_ENERGY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ADD_NORMAL_SKILL_ENERGY>(stream);
msgName = "MSG_ZGC_ADD_NORMAL_SKILL_ENERGY";
Parser.Parse(MSG_ZGC_ADD_NORMAL_SKILL_ENERGY);
}
public object Deserialize_MSG_ZGC_ADD_NORMAL_SKILL_ENERGY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ADD_NORMAL_SKILL_ENERGY>(stream);
}

public void OnResponse_MSG_ZGC_CAST_SKILL(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAST_SKILL MSG_ZGC_CAST_SKILL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAST_SKILL>(stream);
msgName = "MSG_ZGC_CAST_SKILL";
Parser.Parse(MSG_ZGC_CAST_SKILL);
}
public object Deserialize_MSG_ZGC_CAST_SKILL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAST_SKILL>(stream);
}

public void OnResponse_MSG_ZGC_ADD_BUFF(MemoryStream stream,out string msgName)
{
MSG_ZGC_ADD_BUFF MSG_ZGC_ADD_BUFF = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ADD_BUFF>(stream);
msgName = "MSG_ZGC_ADD_BUFF";
Parser.Parse(MSG_ZGC_ADD_BUFF);
}
public object Deserialize_MSG_ZGC_ADD_BUFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ADD_BUFF>(stream);
}

public void OnResponse_MSG_ZGC_REMOVE_BUFF(MemoryStream stream,out string msgName)
{
MSG_ZGC_REMOVE_BUFF MSG_ZGC_REMOVE_BUFF = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REMOVE_BUFF>(stream);
msgName = "MSG_ZGC_REMOVE_BUFF";
Parser.Parse(MSG_ZGC_REMOVE_BUFF);
}
public object Deserialize_MSG_ZGC_REMOVE_BUFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REMOVE_BUFF>(stream);
}

public void OnResponse_MSG_ZGC_REALBODY_TIME(MemoryStream stream,out string msgName)
{
MSG_ZGC_REALBODY_TIME MSG_ZGC_REALBODY_TIME = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REALBODY_TIME>(stream);
msgName = "MSG_ZGC_REALBODY_TIME";
Parser.Parse(MSG_ZGC_REALBODY_TIME);
}
public object Deserialize_MSG_ZGC_REALBODY_TIME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REALBODY_TIME>(stream);
}

public void OnResponse_MSG_ZGC_BUFF_SPEC_END(MemoryStream stream,out string msgName)
{
MSG_ZGC_BUFF_SPEC_END MSG_ZGC_BUFF_SPEC_END = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUFF_SPEC_END>(stream);
msgName = "MSG_ZGC_BUFF_SPEC_END";
Parser.Parse(MSG_ZGC_BUFF_SPEC_END);
}
public object Deserialize_MSG_ZGC_BUFF_SPEC_END(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUFF_SPEC_END>(stream);
}

public void OnResponse_MSG_ZGC_UPDATE_BASIC_NATURE(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPDATE_BASIC_NATURE MSG_ZGC_UPDATE_BASIC_NATURE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_BASIC_NATURE>(stream);
msgName = "MSG_ZGC_UPDATE_BASIC_NATURE";
Parser.Parse(MSG_ZGC_UPDATE_BASIC_NATURE);
}
public object Deserialize_MSG_ZGC_UPDATE_BASIC_NATURE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_BASIC_NATURE>(stream);
}

public void OnResponse_MSG_ZGC_HATE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_HATE_INFO MSG_ZGC_HATE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HATE_INFO>(stream);
msgName = "MSG_ZGC_HATE_INFO";
Parser.Parse(MSG_ZGC_HATE_INFO);
}
public object Deserialize_MSG_ZGC_HATE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HATE_INFO>(stream);
}

public void OnResponse_MSG_ZGC_MARK(MemoryStream stream,out string msgName)
{
MSG_ZGC_MARK MSG_ZGC_MARK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MARK>(stream);
msgName = "MSG_ZGC_MARK";
Parser.Parse(MSG_ZGC_MARK);
}
public object Deserialize_MSG_ZGC_MARK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MARK>(stream);
}

public void OnResponse_MSG_ZGC_MIX_SKILL_NODE(MemoryStream stream,out string msgName)
{
MSG_ZGC_MIX_SKILL_NODE MSG_ZGC_MIX_SKILL_NODE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MIX_SKILL_NODE>(stream);
msgName = "MSG_ZGC_MIX_SKILL_NODE";
Parser.Parse(MSG_ZGC_MIX_SKILL_NODE);
}
public object Deserialize_MSG_ZGC_MIX_SKILL_NODE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MIX_SKILL_NODE>(stream);
}

public void OnResponse_MSG_ZGC_MIX_SKILL(MemoryStream stream,out string msgName)
{
MSG_ZGC_MIX_SKILL MSG_ZGC_MIX_SKILL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MIX_SKILL>(stream);
msgName = "MSG_ZGC_MIX_SKILL";
Parser.Parse(MSG_ZGC_MIX_SKILL);
}
public object Deserialize_MSG_ZGC_MIX_SKILL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MIX_SKILL>(stream);
}

public void OnResponse_MSG_ZGC_MIX_SKILL_EFFECT(MemoryStream stream,out string msgName)
{
MSG_ZGC_MIX_SKILL_EFFECT MSG_ZGC_MIX_SKILL_EFFECT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MIX_SKILL_EFFECT>(stream);
msgName = "MSG_ZGC_MIX_SKILL_EFFECT";
Parser.Parse(MSG_ZGC_MIX_SKILL_EFFECT);
}
public object Deserialize_MSG_ZGC_MIX_SKILL_EFFECT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MIX_SKILL_EFFECT>(stream);
}

public void OnResponse_MSG_ZGC_STARTFIGHTING(MemoryStream stream,out string msgName)
{
MSG_ZGC_STARTFIGHTING MSG_ZGC_STARTFIGHTING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_STARTFIGHTING>(stream);
msgName = "MSG_ZGC_STARTFIGHTING";
Parser.Parse(MSG_ZGC_STARTFIGHTING);
}
public object Deserialize_MSG_ZGC_STARTFIGHTING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_STARTFIGHTING>(stream);
}

public void OnResponse_MSG_ZGC_SKILL_ENERGY_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_SKILL_ENERGY_INFO MSG_ZGC_SKILL_ENERGY_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ENERGY_INFO>(stream);
msgName = "MSG_ZGC_SKILL_ENERGY_INFO";
Parser.Parse(MSG_ZGC_SKILL_ENERGY_INFO);
}
public object Deserialize_MSG_ZGC_SKILL_ENERGY_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ENERGY_INFO>(stream);
}

public void OnResponse_MSG_ZGC_SKILL_ENERGY_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_SKILL_ENERGY_CHANGE MSG_ZGC_SKILL_ENERGY_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ENERGY_CHANGE>(stream);
msgName = "MSG_ZGC_SKILL_ENERGY_CHANGE";
Parser.Parse(MSG_ZGC_SKILL_ENERGY_CHANGE);
}
public object Deserialize_MSG_ZGC_SKILL_ENERGY_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SKILL_ENERGY_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_CALL_PET(MemoryStream stream,out string msgName)
{
MSG_ZGC_CALL_PET MSG_ZGC_CALL_PET = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CALL_PET>(stream);
msgName = "MSG_ZGC_CALL_PET";
Parser.Parse(MSG_ZGC_CALL_PET);
}
public object Deserialize_MSG_ZGC_CALL_PET(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CALL_PET>(stream);
}

public void OnResponse_MSG_ZGC_RECALL_PET(MemoryStream stream,out string msgName)
{
MSG_ZGC_RECALL_PET MSG_ZGC_RECALL_PET = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECALL_PET>(stream);
msgName = "MSG_ZGC_RECALL_PET";
Parser.Parse(MSG_ZGC_RECALL_PET);
}
public object Deserialize_MSG_ZGC_RECALL_PET(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECALL_PET>(stream);
}

public void OnResponse_MSG_ZGC_CALL_HERO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CALL_HERO MSG_ZGC_CALL_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CALL_HERO>(stream);
msgName = "MSG_ZGC_CALL_HERO";
Parser.Parse(MSG_ZGC_CALL_HERO);
}
public object Deserialize_MSG_ZGC_CALL_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CALL_HERO>(stream);
}

public void OnResponse_MSG_ZGC_RECALL_HERO(MemoryStream stream,out string msgName)
{
MSG_ZGC_RECALL_HERO MSG_ZGC_RECALL_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECALL_HERO>(stream);
msgName = "MSG_ZGC_RECALL_HERO";
Parser.Parse(MSG_ZGC_RECALL_HERO);
}
public object Deserialize_MSG_ZGC_RECALL_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECALL_HERO>(stream);
}

public void OnResponse_MSG_ZGC_HERO_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_LIST MSG_ZGC_HERO_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_LIST>(stream);
msgName = "MSG_ZGC_HERO_LIST";
Parser.Parse(MSG_ZGC_HERO_LIST);
}
public object Deserialize_MSG_ZGC_HERO_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_LIST>(stream);
}

public void OnResponse_MSG_ZGC_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_INFO MSG_ZGC_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_INFO>(stream);
msgName = "MSG_ZGC_HERO_INFO";
Parser.Parse(MSG_ZGC_HERO_INFO);
}
public object Deserialize_MSG_ZGC_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_INFO>(stream);
}

public void OnResponse_MSG_ZGC_HERO_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_CHANGE MSG_ZGC_HERO_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_CHANGE>(stream);
msgName = "MSG_ZGC_HERO_CHANGE";
Parser.Parse(MSG_ZGC_HERO_CHANGE);
}
public object Deserialize_MSG_ZGC_HERO_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_HERO_TALENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_TALENT MSG_ZGC_HERO_TALENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_TALENT>(stream);
msgName = "MSG_ZGC_HERO_TALENT";
Parser.Parse(MSG_ZGC_HERO_TALENT);
}
public object Deserialize_MSG_ZGC_HERO_TALENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_TALENT>(stream);
}

public void OnResponse_MSG_ZGC_HERO_LEVEL_UP(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_LEVEL_UP MSG_ZGC_HERO_LEVEL_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_LEVEL_UP>(stream);
msgName = "MSG_ZGC_HERO_LEVEL_UP";
Parser.Parse(MSG_ZGC_HERO_LEVEL_UP);
}
public object Deserialize_MSG_ZGC_HERO_LEVEL_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_LEVEL_UP>(stream);
}

public void OnResponse_MSG_ZGC_HERO_AWAKEN(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_AWAKEN MSG_ZGC_HERO_AWAKEN = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_AWAKEN>(stream);
msgName = "MSG_ZGC_HERO_AWAKEN";
Parser.Parse(MSG_ZGC_HERO_AWAKEN);
}
public object Deserialize_MSG_ZGC_HERO_AWAKEN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_AWAKEN>(stream);
}

public void OnResponse_MSG_ZGC_HERO_CHANGE_FOLLOWER(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_CHANGE_FOLLOWER MSG_ZGC_HERO_CHANGE_FOLLOWER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_CHANGE_FOLLOWER>(stream);
msgName = "MSG_ZGC_HERO_CHANGE_FOLLOWER";
Parser.Parse(MSG_ZGC_HERO_CHANGE_FOLLOWER);
}
public object Deserialize_MSG_ZGC_HERO_CHANGE_FOLLOWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_CHANGE_FOLLOWER>(stream);
}

public void OnResponse_MSG_ZGC_EQUIP_HERO_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIP_HERO_RESULT MSG_ZGC_EQUIP_HERO_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_HERO_RESULT>(stream);
msgName = "MSG_ZGC_EQUIP_HERO_RESULT";
Parser.Parse(MSG_ZGC_EQUIP_HERO_RESULT);
}
public object Deserialize_MSG_ZGC_EQUIP_HERO_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_HERO_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_HERO_TITLE_UP(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_TITLE_UP MSG_ZGC_HERO_TITLE_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_TITLE_UP>(stream);
msgName = "MSG_ZGC_HERO_TITLE_UP";
Parser.Parse(MSG_ZGC_HERO_TITLE_UP);
}
public object Deserialize_MSG_ZGC_HERO_TITLE_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_TITLE_UP>(stream);
}

public void OnResponse_MSG_ZGC_HERO_STEPS_UP(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_STEPS_UP MSG_ZGC_HERO_STEPS_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_STEPS_UP>(stream);
msgName = "MSG_ZGC_HERO_STEPS_UP";
Parser.Parse(MSG_ZGC_HERO_STEPS_UP);
}
public object Deserialize_MSG_ZGC_HERO_STEPS_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_STEPS_UP>(stream);
}

public void OnResponse_MSG_ZGC_HERO_REVERT(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_REVERT MSG_ZGC_HERO_REVERT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_REVERT>(stream);
msgName = "MSG_ZGC_HERO_REVERT";
Parser.Parse(MSG_ZGC_HERO_REVERT);
}
public object Deserialize_MSG_ZGC_HERO_REVERT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_REVERT>(stream);
}

public void OnResponse_MSG_ZGC_MAIN_HERO_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_MAIN_HERO_CHANGE MSG_ZGC_MAIN_HERO_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MAIN_HERO_CHANGE>(stream);
msgName = "MSG_ZGC_MAIN_HERO_CHANGE";
Parser.Parse(MSG_ZGC_MAIN_HERO_CHANGE);
}
public object Deserialize_MSG_ZGC_MAIN_HERO_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MAIN_HERO_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_INIT_HERO_POS(MemoryStream stream,out string msgName)
{
MSG_ZGC_INIT_HERO_POS MSG_ZGC_INIT_HERO_POS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INIT_HERO_POS>(stream);
msgName = "MSG_ZGC_INIT_HERO_POS";
Parser.Parse(MSG_ZGC_INIT_HERO_POS);
}
public object Deserialize_MSG_ZGC_INIT_HERO_POS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INIT_HERO_POS>(stream);
}

public void OnResponse_MSG_ZGC_HERO_POS(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_POS MSG_ZGC_HERO_POS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_POS>(stream);
msgName = "MSG_ZGC_HERO_POS";
Parser.Parse(MSG_ZGC_HERO_POS);
}
public object Deserialize_MSG_ZGC_HERO_POS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_POS>(stream);
}

public void OnResponse_MSG_ZGC_UPDATE_HERO_POS_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPDATE_HERO_POS_RESULT MSG_ZGC_UPDATE_HERO_POS_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_HERO_POS_RESULT>(stream);
msgName = "MSG_ZGC_UPDATE_HERO_POS_RESULT";
Parser.Parse(MSG_ZGC_UPDATE_HERO_POS_RESULT);
}
public object Deserialize_MSG_ZGC_UPDATE_HERO_POS_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_HERO_POS_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_HERO_GOD_INFO_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_GOD_INFO_LIST MSG_ZGC_HERO_GOD_INFO_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_GOD_INFO_LIST>(stream);
msgName = "MSG_ZGC_HERO_GOD_INFO_LIST";
Parser.Parse(MSG_ZGC_HERO_GOD_INFO_LIST);
}
public object Deserialize_MSG_ZGC_HERO_GOD_INFO_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_GOD_INFO_LIST>(stream);
}

public void OnResponse_MSG_ZGC_HERO_GOD_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_GOD_INFO MSG_ZGC_HERO_GOD_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_GOD_INFO>(stream);
msgName = "MSG_ZGC_HERO_GOD_INFO";
Parser.Parse(MSG_ZGC_HERO_GOD_INFO);
}
public object Deserialize_MSG_ZGC_HERO_GOD_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_GOD_INFO>(stream);
}

public void OnResponse_MSG_ZGC_HERO_GOD_UNLOCK(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_GOD_UNLOCK MSG_ZGC_HERO_GOD_UNLOCK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_GOD_UNLOCK>(stream);
msgName = "MSG_ZGC_HERO_GOD_UNLOCK";
Parser.Parse(MSG_ZGC_HERO_GOD_UNLOCK);
}
public object Deserialize_MSG_ZGC_HERO_GOD_UNLOCK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_GOD_UNLOCK>(stream);
}

public void OnResponse_MSG_ZGC_HERO_GOD_EQUIP(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_GOD_EQUIP MSG_ZGC_HERO_GOD_EQUIP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_GOD_EQUIP>(stream);
msgName = "MSG_ZGC_HERO_GOD_EQUIP";
Parser.Parse(MSG_ZGC_HERO_GOD_EQUIP);
}
public object Deserialize_MSG_ZGC_HERO_GOD_EQUIP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_GOD_EQUIP>(stream);
}

public void OnResponse_MSG_ZGC_ONEKEY_HERO_STEPS_UP(MemoryStream stream,out string msgName)
{
MSG_ZGC_ONEKEY_HERO_STEPS_UP MSG_ZGC_ONEKEY_HERO_STEPS_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONEKEY_HERO_STEPS_UP>(stream);
msgName = "MSG_ZGC_ONEKEY_HERO_STEPS_UP";
Parser.Parse(MSG_ZGC_ONEKEY_HERO_STEPS_UP);
}
public object Deserialize_MSG_ZGC_ONEKEY_HERO_STEPS_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONEKEY_HERO_STEPS_UP>(stream);
}

public void OnResponse_MSG_ZGC_CHOOSE_CAMP_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHOOSE_CAMP_RESULT MSG_ZGC_CHOOSE_CAMP_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHOOSE_CAMP_RESULT>(stream);
msgName = "MSG_ZGC_CHOOSE_CAMP_RESULT";
Parser.Parse(MSG_ZGC_CHOOSE_CAMP_RESULT);
}
public object Deserialize_MSG_ZGC_CHOOSE_CAMP_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHOOSE_CAMP_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_PANEL_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_PANEL_INFO MSG_ZGC_CAMP_PANEL_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_PANEL_INFO>(stream);
msgName = "MSG_ZGC_CAMP_PANEL_INFO";
Parser.Parse(MSG_ZGC_CAMP_PANEL_INFO);
}
public object Deserialize_MSG_ZGC_CAMP_PANEL_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_PANEL_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_INFO MSG_ZGC_CAMP_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_INFO>(stream);
msgName = "MSG_ZGC_CAMP_INFO";
Parser.Parse(MSG_ZGC_CAMP_INFO);
}
public object Deserialize_MSG_ZGC_CAMP_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_RANK_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_RANK_INFO MSG_ZGC_CAMP_RANK_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_RANK_INFO>(stream);
msgName = "MSG_ZGC_CAMP_RANK_INFO";
Parser.Parse(MSG_ZGC_CAMP_RANK_INFO);
}
public object Deserialize_MSG_ZGC_CAMP_RANK_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_RANK_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_ELECTION_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_ELECTION_INFO MSG_ZGC_CAMP_ELECTION_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_ELECTION_INFO>(stream);
msgName = "MSG_ZGC_CAMP_ELECTION_INFO";
Parser.Parse(MSG_ZGC_CAMP_ELECTION_INFO);
}
public object Deserialize_MSG_ZGC_CAMP_ELECTION_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_ELECTION_INFO>(stream);
}

public void OnResponse_MSG_ZGC_ELECTION_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_ELECTION_INFO MSG_ZGC_ELECTION_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ELECTION_INFO>(stream);
msgName = "MSG_ZGC_ELECTION_INFO";
Parser.Parse(MSG_ZGC_ELECTION_INFO);
}
public object Deserialize_MSG_ZGC_ELECTION_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ELECTION_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_BASE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_BASE MSG_ZGC_CAMP_BASE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_BASE>(stream);
msgName = "MSG_ZGC_CAMP_BASE";
Parser.Parse(MSG_ZGC_CAMP_BASE);
}
public object Deserialize_MSG_ZGC_CAMP_BASE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_BASE>(stream);
}

public void OnResponse_MSG_ZGC_GET_CAMP_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_CAMP_REWARD MSG_ZGC_GET_CAMP_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CAMP_REWARD>(stream);
msgName = "MSG_ZGC_GET_CAMP_REWARD";
Parser.Parse(MSG_ZGC_GET_CAMP_REWARD);
}
public object Deserialize_MSG_ZGC_GET_CAMP_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CAMP_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_WORSHIP_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_WORSHIP_INFO MSG_ZGC_CAMP_WORSHIP_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_WORSHIP_INFO>(stream);
msgName = "MSG_ZGC_CAMP_WORSHIP_INFO";
Parser.Parse(MSG_ZGC_CAMP_WORSHIP_INFO);
}
public object Deserialize_MSG_ZGC_CAMP_WORSHIP_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_WORSHIP_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_WORSHIP_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_WORSHIP_RESULT MSG_ZGC_CAMP_WORSHIP_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_WORSHIP_RESULT>(stream);
msgName = "MSG_ZGC_CAMP_WORSHIP_RESULT";
Parser.Parse(MSG_ZGC_CAMP_WORSHIP_RESULT);
}
public object Deserialize_MSG_ZGC_CAMP_WORSHIP_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_WORSHIP_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_VOTE_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_VOTE_RESULT MSG_ZGC_CAMP_VOTE_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_VOTE_RESULT>(stream);
msgName = "MSG_ZGC_CAMP_VOTE_RESULT";
Parser.Parse(MSG_ZGC_CAMP_VOTE_RESULT);
}
public object Deserialize_MSG_ZGC_CAMP_VOTE_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_VOTE_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_RUN_IN_ELECTION_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_RUN_IN_ELECTION_RESULT MSG_ZGC_RUN_IN_ELECTION_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RUN_IN_ELECTION_RESULT>(stream);
msgName = "MSG_ZGC_RUN_IN_ELECTION_RESULT";
Parser.Parse(MSG_ZGC_RUN_IN_ELECTION_RESULT);
}
public object Deserialize_MSG_ZGC_RUN_IN_ELECTION_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RUN_IN_ELECTION_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_GATHER(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_GATHER MSG_ZGC_CAMP_GATHER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_GATHER>(stream);
msgName = "MSG_ZGC_CAMP_GATHER";
Parser.Parse(MSG_ZGC_CAMP_GATHER);
}
public object Deserialize_MSG_ZGC_CAMP_GATHER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_GATHER>(stream);
}

public void OnResponse_MSG_ZGC_GATHER_DIALOGUE_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_ZGC_GATHER_DIALOGUE_COMPLETE MSG_ZGC_GATHER_DIALOGUE_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GATHER_DIALOGUE_COMPLETE>(stream);
msgName = "MSG_ZGC_GATHER_DIALOGUE_COMPLETE";
Parser.Parse(MSG_ZGC_GATHER_DIALOGUE_COMPLETE);
}
public object Deserialize_MSG_ZGC_GATHER_DIALOGUE_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GATHER_DIALOGUE_COMPLETE>(stream);
}

public void OnResponse_MSG_ZGC_OPEN_CAMP_BOX(MemoryStream stream,out string msgName)
{
MSG_ZGC_OPEN_CAMP_BOX MSG_ZGC_OPEN_CAMP_BOX = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_OPEN_CAMP_BOX>(stream);
msgName = "MSG_ZGC_OPEN_CAMP_BOX";
Parser.Parse(MSG_ZGC_OPEN_CAMP_BOX);
}
public object Deserialize_MSG_ZGC_OPEN_CAMP_BOX(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_OPEN_CAMP_BOX>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_WORSHIP_SHOW(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_WORSHIP_SHOW MSG_ZGC_CAMP_WORSHIP_SHOW = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_WORSHIP_SHOW>(stream);
msgName = "MSG_ZGC_CAMP_WORSHIP_SHOW";
Parser.Parse(MSG_ZGC_CAMP_WORSHIP_SHOW);
}
public object Deserialize_MSG_ZGC_CAMP_WORSHIP_SHOW(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_WORSHIP_SHOW>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE>(stream);
msgName = "MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE";
Parser.Parse(MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE);
}
public object Deserialize_MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE>(stream);
}

public void OnResponse_MSG_ZGC_GET_STARLEVEL(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_STARLEVEL MSG_ZGC_GET_STARLEVEL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_STARLEVEL>(stream);
msgName = "MSG_ZGC_GET_STARLEVEL";
Parser.Parse(MSG_ZGC_GET_STARLEVEL);
}
public object Deserialize_MSG_ZGC_GET_STARLEVEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_STARLEVEL>(stream);
}

public void OnResponse_MSG_ZGC_STAR_LEVELUP(MemoryStream stream,out string msgName)
{
MSG_ZGC_STAR_LEVELUP MSG_ZGC_STAR_LEVELUP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_STAR_LEVELUP>(stream);
msgName = "MSG_ZGC_STAR_LEVELUP";
Parser.Parse(MSG_ZGC_STAR_LEVELUP);
}
public object Deserialize_MSG_ZGC_STAR_LEVELUP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_STAR_LEVELUP>(stream);
}

public void OnResponse_MSG_ZGC_TEAM_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEAM_INFO MSG_ZGC_TEAM_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_INFO>(stream);
msgName = "MSG_ZGC_TEAM_INFO";
Parser.Parse(MSG_ZGC_TEAM_INFO);
}
public object Deserialize_MSG_ZGC_TEAM_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_INFO>(stream);
}

public void OnResponse_MSG_ZGC_TEAM_TYPE_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEAM_TYPE_LIST MSG_ZGC_TEAM_TYPE_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_TYPE_LIST>(stream);
msgName = "MSG_ZGC_TEAM_TYPE_LIST";
Parser.Parse(MSG_ZGC_TEAM_TYPE_LIST);
}
public object Deserialize_MSG_ZGC_TEAM_TYPE_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_TYPE_LIST>(stream);
}

public void OnResponse_MSG_ZGC_CREATE_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_CREATE_TEAM MSG_ZGC_CREATE_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CREATE_TEAM>(stream);
msgName = "MSG_ZGC_CREATE_TEAM";
Parser.Parse(MSG_ZGC_CREATE_TEAM);
}
public object Deserialize_MSG_ZGC_CREATE_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CREATE_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_JOIN_TEAM MSG_ZGC_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_JOIN_TEAM>(stream);
msgName = "MSG_ZGC_JOIN_TEAM";
Parser.Parse(MSG_ZGC_JOIN_TEAM);
}
public object Deserialize_MSG_ZGC_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_JOIN_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_NEW_TEAM_MEMBER_JOIN(MemoryStream stream,out string msgName)
{
MSG_ZGC_NEW_TEAM_MEMBER_JOIN MSG_ZGC_NEW_TEAM_MEMBER_JOIN = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_TEAM_MEMBER_JOIN>(stream);
msgName = "MSG_ZGC_NEW_TEAM_MEMBER_JOIN";
Parser.Parse(MSG_ZGC_NEW_TEAM_MEMBER_JOIN);
}
public object Deserialize_MSG_ZGC_NEW_TEAM_MEMBER_JOIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_TEAM_MEMBER_JOIN>(stream);
}

public void OnResponse_MSG_ZGC_TEAM_MEMBER_LEAVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEAM_MEMBER_LEAVE MSG_ZGC_TEAM_MEMBER_LEAVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_MEMBER_LEAVE>(stream);
msgName = "MSG_ZGC_TEAM_MEMBER_LEAVE";
Parser.Parse(MSG_ZGC_TEAM_MEMBER_LEAVE);
}
public object Deserialize_MSG_ZGC_TEAM_MEMBER_LEAVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_MEMBER_LEAVE>(stream);
}

public void OnResponse_MSG_ZGC_QUIT_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_QUIT_TEAM MSG_ZGC_QUIT_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_QUIT_TEAM>(stream);
msgName = "MSG_ZGC_QUIT_TEAM";
Parser.Parse(MSG_ZGC_QUIT_TEAM);
}
public object Deserialize_MSG_ZGC_QUIT_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_QUIT_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_KICK_TEAM_MEMBER(MemoryStream stream,out string msgName)
{
MSG_ZGC_KICK_TEAM_MEMBER MSG_ZGC_KICK_TEAM_MEMBER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_KICK_TEAM_MEMBER>(stream);
msgName = "MSG_ZGC_KICK_TEAM_MEMBER";
Parser.Parse(MSG_ZGC_KICK_TEAM_MEMBER);
}
public object Deserialize_MSG_ZGC_KICK_TEAM_MEMBER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_KICK_TEAM_MEMBER>(stream);
}

public void OnResponse_MSG_ZGC_TRANSFER_CAPTAIN(MemoryStream stream,out string msgName)
{
MSG_ZGC_TRANSFER_CAPTAIN MSG_ZGC_TRANSFER_CAPTAIN = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TRANSFER_CAPTAIN>(stream);
msgName = "MSG_ZGC_TRANSFER_CAPTAIN";
Parser.Parse(MSG_ZGC_TRANSFER_CAPTAIN);
}
public object Deserialize_MSG_ZGC_TRANSFER_CAPTAIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TRANSFER_CAPTAIN>(stream);
}

public void OnResponse_MSG_ZGC_CAPTAIN_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAPTAIN_CHANGE MSG_ZGC_CAPTAIN_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAPTAIN_CHANGE>(stream);
msgName = "MSG_ZGC_CAPTAIN_CHANGE";
Parser.Parse(MSG_ZGC_CAPTAIN_CHANGE);
}
public object Deserialize_MSG_ZGC_CAPTAIN_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAPTAIN_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_ASK_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_ASK_JOIN_TEAM MSG_ZGC_ASK_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ASK_JOIN_TEAM>(stream);
msgName = "MSG_ZGC_ASK_JOIN_TEAM";
Parser.Parse(MSG_ZGC_ASK_JOIN_TEAM);
}
public object Deserialize_MSG_ZGC_ASK_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ASK_JOIN_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_TEAM_MEMBER_OFFLINE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEAM_MEMBER_OFFLINE MSG_ZGC_TEAM_MEMBER_OFFLINE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_MEMBER_OFFLINE>(stream);
msgName = "MSG_ZGC_TEAM_MEMBER_OFFLINE";
Parser.Parse(MSG_ZGC_TEAM_MEMBER_OFFLINE);
}
public object Deserialize_MSG_ZGC_TEAM_MEMBER_OFFLINE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_MEMBER_OFFLINE>(stream);
}

public void OnResponse_MSG_ZGC_TEAM_MEMBER_ONLINE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEAM_MEMBER_ONLINE MSG_ZGC_TEAM_MEMBER_ONLINE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_MEMBER_ONLINE>(stream);
msgName = "MSG_ZGC_TEAM_MEMBER_ONLINE";
Parser.Parse(MSG_ZGC_TEAM_MEMBER_ONLINE);
}
public object Deserialize_MSG_ZGC_TEAM_MEMBER_ONLINE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_MEMBER_ONLINE>(stream);
}

public void OnResponse_MSG_ZGC_INVITE_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_INVITE_JOIN_TEAM MSG_ZGC_INVITE_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INVITE_JOIN_TEAM>(stream);
msgName = "MSG_ZGC_INVITE_JOIN_TEAM";
Parser.Parse(MSG_ZGC_INVITE_JOIN_TEAM);
}
public object Deserialize_MSG_ZGC_INVITE_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INVITE_JOIN_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_ASK_INVITE_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_ASK_INVITE_JOIN_TEAM MSG_ZGC_ASK_INVITE_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ASK_INVITE_JOIN_TEAM>(stream);
msgName = "MSG_ZGC_ASK_INVITE_JOIN_TEAM";
Parser.Parse(MSG_ZGC_ASK_INVITE_JOIN_TEAM);
}
public object Deserialize_MSG_ZGC_ASK_INVITE_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ASK_INVITE_JOIN_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_ANSWER_INVITE_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_ANSWER_INVITE_JOIN_TEAM MSG_ZGC_ANSWER_INVITE_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ANSWER_INVITE_JOIN_TEAM>(stream);
msgName = "MSG_ZGC_ANSWER_INVITE_JOIN_TEAM";
Parser.Parse(MSG_ZGC_ANSWER_INVITE_JOIN_TEAM);
}
public object Deserialize_MSG_ZGC_ANSWER_INVITE_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ANSWER_INVITE_JOIN_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_FOLLOW_CAPTAIN(MemoryStream stream,out string msgName)
{
MSG_ZGC_FOLLOW_CAPTAIN MSG_ZGC_FOLLOW_CAPTAIN = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FOLLOW_CAPTAIN>(stream);
msgName = "MSG_ZGC_FOLLOW_CAPTAIN";
Parser.Parse(MSG_ZGC_FOLLOW_CAPTAIN);
}
public object Deserialize_MSG_ZGC_FOLLOW_CAPTAIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FOLLOW_CAPTAIN>(stream);
}

public void OnResponse_MSG_ZGC_CHANGE_TEAM_TYPE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHANGE_TEAM_TYPE MSG_ZGC_CHANGE_TEAM_TYPE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_TEAM_TYPE>(stream);
msgName = "MSG_ZGC_CHANGE_TEAM_TYPE";
Parser.Parse(MSG_ZGC_CHANGE_TEAM_TYPE);
}
public object Deserialize_MSG_ZGC_CHANGE_TEAM_TYPE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHANGE_TEAM_TYPE>(stream);
}

public void OnResponse_MSG_ZGC_TEAM_RELIVE_TEAMMEMBER(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEAM_RELIVE_TEAMMEMBER MSG_ZGC_TEAM_RELIVE_TEAMMEMBER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_RELIVE_TEAMMEMBER>(stream);
msgName = "MSG_ZGC_TEAM_RELIVE_TEAMMEMBER";
Parser.Parse(MSG_ZGC_TEAM_RELIVE_TEAMMEMBER);
}
public object Deserialize_MSG_ZGC_TEAM_RELIVE_TEAMMEMBER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_RELIVE_TEAMMEMBER>(stream);
}

public void OnResponse_MSG_ZGC_NEED_TEAM_HELP(MemoryStream stream,out string msgName)
{
MSG_ZGC_NEED_TEAM_HELP MSG_ZGC_NEED_TEAM_HELP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEED_TEAM_HELP>(stream);
msgName = "MSG_ZGC_NEED_TEAM_HELP";
Parser.Parse(MSG_ZGC_NEED_TEAM_HELP);
}
public object Deserialize_MSG_ZGC_NEED_TEAM_HELP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEED_TEAM_HELP>(stream);
}

public void OnResponse_MSG_ZGC_REQUEST_TEAM_HELP(MemoryStream stream,out string msgName)
{
MSG_ZGC_REQUEST_TEAM_HELP MSG_ZGC_REQUEST_TEAM_HELP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REQUEST_TEAM_HELP>(stream);
msgName = "MSG_ZGC_REQUEST_TEAM_HELP";
Parser.Parse(MSG_ZGC_REQUEST_TEAM_HELP);
}
public object Deserialize_MSG_ZGC_REQUEST_TEAM_HELP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REQUEST_TEAM_HELP>(stream);
}

public void OnResponse_MSG_ZGC_RESPONSE_TEAM_HELP(MemoryStream stream,out string msgName)
{
MSG_ZGC_RESPONSE_TEAM_HELP MSG_ZGC_RESPONSE_TEAM_HELP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESPONSE_TEAM_HELP>(stream);
msgName = "MSG_ZGC_RESPONSE_TEAM_HELP";
Parser.Parse(MSG_ZGC_RESPONSE_TEAM_HELP);
}
public object Deserialize_MSG_ZGC_RESPONSE_TEAM_HELP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESPONSE_TEAM_HELP>(stream);
}

public void OnResponse_MSG_ZGC_RELIVE_HERO(MemoryStream stream,out string msgName)
{
MSG_ZGC_RELIVE_HERO MSG_ZGC_RELIVE_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RELIVE_HERO>(stream);
msgName = "MSG_ZGC_RELIVE_HERO";
Parser.Parse(MSG_ZGC_RELIVE_HERO);
}
public object Deserialize_MSG_ZGC_RELIVE_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RELIVE_HERO>(stream);
}

public void OnResponse_MSG_ZGC_TRY_FOLLOW_CAPTAIN(MemoryStream stream,out string msgName)
{
MSG_ZGC_TRY_FOLLOW_CAPTAIN MSG_ZGC_TRY_FOLLOW_CAPTAIN = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TRY_FOLLOW_CAPTAIN>(stream);
msgName = "MSG_ZGC_TRY_FOLLOW_CAPTAIN";
Parser.Parse(MSG_ZGC_TRY_FOLLOW_CAPTAIN);
}
public object Deserialize_MSG_ZGC_TRY_FOLLOW_CAPTAIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TRY_FOLLOW_CAPTAIN>(stream);
}

public void OnResponse_MSG_ZGC_QUIT_TEAM_INDUNGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_QUIT_TEAM_INDUNGEON MSG_ZGC_QUIT_TEAM_INDUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_QUIT_TEAM_INDUNGEON>(stream);
msgName = "MSG_ZGC_QUIT_TEAM_INDUNGEON";
Parser.Parse(MSG_ZGC_QUIT_TEAM_INDUNGEON);
}
public object Deserialize_MSG_ZGC_QUIT_TEAM_INDUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_QUIT_TEAM_INDUNGEON>(stream);
}

public void OnResponse_MSG_ZGC_MEMBER_LEAVE_MAP(MemoryStream stream,out string msgName)
{
MSG_ZGC_MEMBER_LEAVE_MAP MSG_ZGC_MEMBER_LEAVE_MAP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MEMBER_LEAVE_MAP>(stream);
msgName = "MSG_ZGC_MEMBER_LEAVE_MAP";
Parser.Parse(MSG_ZGC_MEMBER_LEAVE_MAP);
}
public object Deserialize_MSG_ZGC_MEMBER_LEAVE_MAP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MEMBER_LEAVE_MAP>(stream);
}

public void OnResponse_MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE>(stream);
msgName = "MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE";
Parser.Parse(MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE);
}
public object Deserialize_MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE>(stream);
}

public void OnResponse_MSG_ZGC_CREATE_DUGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_CREATE_DUGEON MSG_ZGC_CREATE_DUGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CREATE_DUGEON>(stream);
msgName = "MSG_ZGC_CREATE_DUGEON";
Parser.Parse(MSG_ZGC_CREATE_DUGEON);
}
public object Deserialize_MSG_ZGC_CREATE_DUGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CREATE_DUGEON>(stream);
}

public void OnResponse_MSG_ZGC_LEAVE_DUGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_LEAVE_DUGEON MSG_ZGC_LEAVE_DUGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LEAVE_DUGEON>(stream);
msgName = "MSG_ZGC_LEAVE_DUGEON";
Parser.Parse(MSG_ZGC_LEAVE_DUGEON);
}
public object Deserialize_MSG_ZGC_LEAVE_DUGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LEAVE_DUGEON>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_REWARD MSG_ZGC_DUNGEON_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_REWARD>(stream);
msgName = "MSG_ZGC_DUNGEON_REWARD";
Parser.Parse(MSG_ZGC_DUNGEON_REWARD);
}
public object Deserialize_MSG_ZGC_DUNGEON_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_STOPTIME(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_STOPTIME MSG_ZGC_DUNGEON_STOPTIME = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_STOPTIME>(stream);
msgName = "MSG_ZGC_DUNGEON_STOPTIME";
Parser.Parse(MSG_ZGC_DUNGEON_STOPTIME);
}
public object Deserialize_MSG_ZGC_DUNGEON_STOPTIME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_STOPTIME>(stream);
}

public void OnResponse_MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO>(stream);
msgName = "MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO";
Parser.Parse(MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO);
}
public object Deserialize_MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO>(stream);
}

public void OnResponse_MSG_ZGC_REENTER_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_REENTER_DUNGEON MSG_ZGC_REENTER_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REENTER_DUNGEON>(stream);
msgName = "MSG_ZGC_REENTER_DUNGEON";
Parser.Parse(MSG_ZGC_REENTER_DUNGEON);
}
public object Deserialize_MSG_ZGC_REENTER_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REENTER_DUNGEON>(stream);
}

public void OnResponse_MSG_ZGC_REVIVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_REVIVE MSG_ZGC_REVIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REVIVE>(stream);
msgName = "MSG_ZGC_REVIVE";
Parser.Parse(MSG_ZGC_REVIVE);
}
public object Deserialize_MSG_ZGC_REVIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REVIVE>(stream);
}

public void OnResponse_MSG_ZGC_BATTLE_END_TIME(MemoryStream stream,out string msgName)
{
MSG_ZGC_BATTLE_END_TIME MSG_ZGC_BATTLE_END_TIME = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_END_TIME>(stream);
msgName = "MSG_ZGC_BATTLE_END_TIME";
Parser.Parse(MSG_ZGC_BATTLE_END_TIME);
}
public object Deserialize_MSG_ZGC_BATTLE_END_TIME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_END_TIME>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_START(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_START MSG_ZGC_DUNGEON_START = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_START>(stream);
msgName = "MSG_ZGC_DUNGEON_START";
Parser.Parse(MSG_ZGC_DUNGEON_START);
}
public object Deserialize_MSG_ZGC_DUNGEON_START(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_START>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_LOADINGDONE(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_LOADINGDONE MSG_ZGC_DUNGEON_LOADINGDONE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_LOADINGDONE>(stream);
msgName = "MSG_ZGC_DUNGEON_LOADINGDONE";
Parser.Parse(MSG_ZGC_DUNGEON_LOADINGDONE);
}
public object Deserialize_MSG_ZGC_DUNGEON_LOADINGDONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_LOADINGDONE>(stream);
}

public void OnResponse_MSG_ZGC_TEAMMEMBER_LOADINGDONE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEAMMEMBER_LOADINGDONE MSG_ZGC_TEAMMEMBER_LOADINGDONE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAMMEMBER_LOADINGDONE>(stream);
msgName = "MSG_ZGC_TEAMMEMBER_LOADINGDONE";
Parser.Parse(MSG_ZGC_TEAMMEMBER_LOADINGDONE);
}
public object Deserialize_MSG_ZGC_TEAMMEMBER_LOADINGDONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEAMMEMBER_LOADINGDONE>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_BATTLE_STAGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_BATTLE_STAGE MSG_ZGC_DUNGEON_BATTLE_STAGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_BATTLE_STAGE>(stream);
msgName = "MSG_ZGC_DUNGEON_BATTLE_STAGE";
Parser.Parse(MSG_ZGC_DUNGEON_BATTLE_STAGE);
}
public object Deserialize_MSG_ZGC_DUNGEON_BATTLE_STAGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_BATTLE_STAGE>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_EQUIPED_HERO(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_EQUIPED_HERO MSG_ZGC_DUNGEON_EQUIPED_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_EQUIPED_HERO>(stream);
msgName = "MSG_ZGC_DUNGEON_EQUIPED_HERO";
Parser.Parse(MSG_ZGC_DUNGEON_EQUIPED_HERO);
}
public object Deserialize_MSG_ZGC_DUNGEON_EQUIPED_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_EQUIPED_HERO>(stream);
}

public void OnResponse_MSG_ZGC_EQUIP_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIP_HERO_INFO MSG_ZGC_EQUIP_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_HERO_INFO>(stream);
msgName = "MSG_ZGC_EQUIP_HERO_INFO";
Parser.Parse(MSG_ZGC_EQUIP_HERO_INFO);
}
public object Deserialize_MSG_ZGC_EQUIP_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_HERO_INFO>(stream);
}

public void OnResponse_MSG_ZGC_EQUIP_HERO_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIP_HERO_SOULRING MSG_ZGC_EQUIP_HERO_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_HERO_SOULRING>(stream);
msgName = "MSG_ZGC_EQUIP_HERO_SOULRING";
Parser.Parse(MSG_ZGC_EQUIP_HERO_SOULRING);
}
public object Deserialize_MSG_ZGC_EQUIP_HERO_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_HERO_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_MONSTER_GENERATED_WALK(MemoryStream stream,out string msgName)
{
MSG_ZGC_MONSTER_GENERATED_WALK MSG_ZGC_MONSTER_GENERATED_WALK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MONSTER_GENERATED_WALK>(stream);
msgName = "MSG_ZGC_MONSTER_GENERATED_WALK";
Parser.Parse(MSG_ZGC_MONSTER_GENERATED_WALK);
}
public object Deserialize_MSG_ZGC_MONSTER_GENERATED_WALK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_MONSTER_GENERATED_WALK>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_BATTLE_DATA(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_BATTLE_DATA MSG_ZGC_DUNGEON_BATTLE_DATA = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_BATTLE_DATA>(stream);
msgName = "MSG_ZGC_DUNGEON_BATTLE_DATA";
Parser.Parse(MSG_ZGC_DUNGEON_BATTLE_DATA);
}
public object Deserialize_MSG_ZGC_DUNGEON_BATTLE_DATA(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_BATTLE_DATA>(stream);
}

public void OnResponse_MSG_ZGC_BATTLE_DATA(MemoryStream stream,out string msgName)
{
MSG_ZGC_BATTLE_DATA MSG_ZGC_BATTLE_DATA = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_DATA>(stream);
msgName = "MSG_ZGC_BATTLE_DATA";
Parser.Parse(MSG_ZGC_BATTLE_DATA);
}
public object Deserialize_MSG_ZGC_BATTLE_DATA(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_DATA>(stream);
}

public void OnResponse_MSG_ZGC_REQUEST_QUIT_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_REQUEST_QUIT_DUNGEON MSG_ZGC_REQUEST_QUIT_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REQUEST_QUIT_DUNGEON>(stream);
msgName = "MSG_ZGC_REQUEST_QUIT_DUNGEON";
Parser.Parse(MSG_ZGC_REQUEST_QUIT_DUNGEON);
}
public object Deserialize_MSG_ZGC_REQUEST_QUIT_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REQUEST_QUIT_DUNGEON>(stream);
}

public void OnResponse_MSG_ZGC_INVITE_FRIEND_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_INVITE_FRIEND_JOIN_TEAM MSG_ZGC_INVITE_FRIEND_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INVITE_FRIEND_JOIN_TEAM>(stream);
msgName = "MSG_ZGC_INVITE_FRIEND_JOIN_TEAM";
Parser.Parse(MSG_ZGC_INVITE_FRIEND_JOIN_TEAM);
}
public object Deserialize_MSG_ZGC_INVITE_FRIEND_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INVITE_FRIEND_JOIN_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON>(stream);
msgName = "MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON";
Parser.Parse(MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON);
}
public object Deserialize_MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_SKIP_BATTLE(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_SKIP_BATTLE MSG_ZGC_DUNGEON_SKIP_BATTLE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_SKIP_BATTLE>(stream);
msgName = "MSG_ZGC_DUNGEON_SKIP_BATTLE";
Parser.Parse(MSG_ZGC_DUNGEON_SKIP_BATTLE);
}
public object Deserialize_MSG_ZGC_DUNGEON_SKIP_BATTLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_SKIP_BATTLE>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_SPEEDUP_END(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_SPEEDUP_END MSG_ZGC_DUNGEON_SPEEDUP_END = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_SPEEDUP_END>(stream);
msgName = "MSG_ZGC_DUNGEON_SPEEDUP_END";
Parser.Parse(MSG_ZGC_DUNGEON_SPEEDUP_END);
}
public object Deserialize_MSG_ZGC_DUNGEON_SPEEDUP_END(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_SPEEDUP_END>(stream);
}

public void OnResponse_MSG_ZGC_DUNGEON_SPEED_UP(MemoryStream stream,out string msgName)
{
MSG_ZGC_DUNGEON_SPEED_UP MSG_ZGC_DUNGEON_SPEED_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_SPEED_UP>(stream);
msgName = "MSG_ZGC_DUNGEON_SPEED_UP";
Parser.Parse(MSG_ZGC_DUNGEON_SPEED_UP);
}
public object Deserialize_MSG_ZGC_DUNGEON_SPEED_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DUNGEON_SPEED_UP>(stream);
}

public void OnResponse_MSG_ZGC_DESTROY_TEAM(MemoryStream stream,out string msgName)
{
MSG_ZGC_DESTROY_TEAM MSG_ZGC_DESTROY_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DESTROY_TEAM>(stream);
msgName = "MSG_ZGC_DESTROY_TEAM";
Parser.Parse(MSG_ZGC_DESTROY_TEAM);
}
public object Deserialize_MSG_ZGC_DESTROY_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DESTROY_TEAM>(stream);
}

public void OnResponse_MSG_ZGC_ABSORB_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_ABSORB_SOULRING MSG_ZGC_ABSORB_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ABSORB_SOULRING>(stream);
msgName = "MSG_ZGC_ABSORB_SOULRING";
Parser.Parse(MSG_ZGC_ABSORB_SOULRING);
}
public object Deserialize_MSG_ZGC_ABSORB_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ABSORB_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_HELP_ABSORB_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_HELP_ABSORB_SOULRING MSG_ZGC_HELP_ABSORB_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HELP_ABSORB_SOULRING>(stream);
msgName = "MSG_ZGC_HELP_ABSORB_SOULRING";
Parser.Parse(MSG_ZGC_HELP_ABSORB_SOULRING);
}
public object Deserialize_MSG_ZGC_HELP_ABSORB_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HELP_ABSORB_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_GET_ABSORBINFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_ABSORBINFO MSG_ZGC_GET_ABSORBINFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_ABSORBINFO>(stream);
msgName = "MSG_ZGC_GET_ABSORBINFO";
Parser.Parse(MSG_ZGC_GET_ABSORBINFO);
}
public object Deserialize_MSG_ZGC_GET_ABSORBINFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_ABSORBINFO>(stream);
}

public void OnResponse_MSG_ZGC_CANCEL_ABSORB(MemoryStream stream,out string msgName)
{
MSG_ZGC_CANCEL_ABSORB MSG_ZGC_CANCEL_ABSORB = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CANCEL_ABSORB>(stream);
msgName = "MSG_ZGC_CANCEL_ABSORB";
Parser.Parse(MSG_ZGC_CANCEL_ABSORB);
}
public object Deserialize_MSG_ZGC_CANCEL_ABSORB(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CANCEL_ABSORB>(stream);
}

public void OnResponse_MSG_ZGC_ABSORB_FINISH(MemoryStream stream,out string msgName)
{
MSG_ZGC_ABSORB_FINISH MSG_ZGC_ABSORB_FINISH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ABSORB_FINISH>(stream);
msgName = "MSG_ZGC_ABSORB_FINISH";
Parser.Parse(MSG_ZGC_ABSORB_FINISH);
}
public object Deserialize_MSG_ZGC_ABSORB_FINISH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ABSORB_FINISH>(stream);
}

public void OnResponse_MSG_ZGC_GET_HELP_THANKS_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_HELP_THANKS_LIST MSG_ZGC_GET_HELP_THANKS_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_HELP_THANKS_LIST>(stream);
msgName = "MSG_ZGC_GET_HELP_THANKS_LIST";
Parser.Parse(MSG_ZGC_GET_HELP_THANKS_LIST);
}
public object Deserialize_MSG_ZGC_GET_HELP_THANKS_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_HELP_THANKS_LIST>(stream);
}

public void OnResponse_MSG_ZGC_THANK_FRIEND(MemoryStream stream,out string msgName)
{
MSG_ZGC_THANK_FRIEND MSG_ZGC_THANK_FRIEND = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THANK_FRIEND>(stream);
msgName = "MSG_ZGC_THANK_FRIEND";
Parser.Parse(MSG_ZGC_THANK_FRIEND);
}
public object Deserialize_MSG_ZGC_THANK_FRIEND(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THANK_FRIEND>(stream);
}

public void OnResponse_MSG_ZGC_ENHANCE_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_ENHANCE_SOULRING MSG_ZGC_ENHANCE_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ENHANCE_SOULRING>(stream);
msgName = "MSG_ZGC_ENHANCE_SOULRING";
Parser.Parse(MSG_ZGC_ENHANCE_SOULRING);
}
public object Deserialize_MSG_ZGC_ENHANCE_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ENHANCE_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_GET_All_ABSORBINFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_All_ABSORBINFO MSG_ZGC_GET_All_ABSORBINFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_All_ABSORBINFO>(stream);
msgName = "MSG_ZGC_GET_All_ABSORBINFO";
Parser.Parse(MSG_ZGC_GET_All_ABSORBINFO);
}
public object Deserialize_MSG_ZGC_GET_All_ABSORBINFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_All_ABSORBINFO>(stream);
}

public void OnResponse_MSG_ZGC_GET_FRIEND_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_FRIEND_INFO MSG_ZGC_GET_FRIEND_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_FRIEND_INFO>(stream);
msgName = "MSG_ZGC_GET_FRIEND_INFO";
Parser.Parse(MSG_ZGC_GET_FRIEND_INFO);
}
public object Deserialize_MSG_ZGC_GET_FRIEND_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_FRIEND_INFO>(stream);
}

public void OnResponse_MSG_ZGC_ONEKEY_ENHANCE_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_ONEKEY_ENHANCE_SOULRING MSG_ZGC_ONEKEY_ENHANCE_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONEKEY_ENHANCE_SOULRING>(stream);
msgName = "MSG_ZGC_ONEKEY_ENHANCE_SOULRING";
Parser.Parse(MSG_ZGC_ONEKEY_ENHANCE_SOULRING);
}
public object Deserialize_MSG_ZGC_ONEKEY_ENHANCE_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONEKEY_ENHANCE_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_SHOW_HERO_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOW_HERO_SOULRING MSG_ZGC_SHOW_HERO_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_HERO_SOULRING>(stream);
msgName = "MSG_ZGC_SHOW_HERO_SOULRING";
Parser.Parse(MSG_ZGC_SHOW_HERO_SOULRING);
}
public object Deserialize_MSG_ZGC_SHOW_HERO_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_HERO_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_REPLACE_BETTER_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_REPLACE_BETTER_SOULRING MSG_ZGC_REPLACE_BETTER_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REPLACE_BETTER_SOULRING>(stream);
msgName = "MSG_ZGC_REPLACE_BETTER_SOULRING";
Parser.Parse(MSG_ZGC_REPLACE_BETTER_SOULRING);
}
public object Deserialize_MSG_ZGC_REPLACE_BETTER_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REPLACE_BETTER_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_EQUIP_EQUIPMENT_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIP_EQUIPMENT_RESULT MSG_ZGC_EQUIP_EQUIPMENT_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_EQUIPMENT_RESULT>(stream);
msgName = "MSG_ZGC_EQUIP_EQUIPMENT_RESULT";
Parser.Parse(MSG_ZGC_EQUIP_EQUIPMENT_RESULT);
}
public object Deserialize_MSG_ZGC_EQUIP_EQUIPMENT_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_EQUIPMENT_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_ITEM_EQUIPMENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_ITEM_EQUIPMENT MSG_ZGC_ITEM_EQUIPMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_EQUIPMENT>(stream);
msgName = "MSG_ZGC_ITEM_EQUIPMENT";
Parser.Parse(MSG_ZGC_ITEM_EQUIPMENT);
}
public object Deserialize_MSG_ZGC_ITEM_EQUIPMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ITEM_EQUIPMENT>(stream);
}

public void OnResponse_MSG_ZGC_EQUIPMENT_SLOT(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIPMENT_SLOT MSG_ZGC_EQUIPMENT_SLOT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIPMENT_SLOT>(stream);
msgName = "MSG_ZGC_EQUIPMENT_SLOT";
Parser.Parse(MSG_ZGC_EQUIPMENT_SLOT);
}
public object Deserialize_MSG_ZGC_EQUIPMENT_SLOT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIPMENT_SLOT>(stream);
}

public void OnResponse_MSG_ZGC_EQUIPMENT_INJECTION(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIPMENT_INJECTION MSG_ZGC_EQUIPMENT_INJECTION = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIPMENT_INJECTION>(stream);
msgName = "MSG_ZGC_EQUIPMENT_INJECTION";
Parser.Parse(MSG_ZGC_EQUIPMENT_INJECTION);
}
public object Deserialize_MSG_ZGC_EQUIPMENT_INJECTION(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIPMENT_INJECTION>(stream);
}

public void OnResponse_MSG_ZGC_EQUIPMENT_ENCHANTMENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIPMENT_ENCHANTMENT MSG_ZGC_EQUIPMENT_ENCHANTMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIPMENT_ENCHANTMENT>(stream);
msgName = "MSG_ZGC_EQUIPMENT_ENCHANTMENT";
Parser.Parse(MSG_ZGC_EQUIPMENT_ENCHANTMENT);
}
public object Deserialize_MSG_ZGC_EQUIPMENT_ENCHANTMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIPMENT_ENCHANTMENT>(stream);
}

public void OnResponse_MSG_ZGC_UPGRADE_EQUIPMENT_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPGRADE_EQUIPMENT_RESULT MSG_ZGC_UPGRADE_EQUIPMENT_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPGRADE_EQUIPMENT_RESULT>(stream);
msgName = "MSG_ZGC_UPGRADE_EQUIPMENT_RESULT";
Parser.Parse(MSG_ZGC_UPGRADE_EQUIPMENT_RESULT);
}
public object Deserialize_MSG_ZGC_UPGRADE_EQUIPMENT_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPGRADE_EQUIPMENT_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_EQUIPMENT_INJECTION_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIPMENT_INJECTION_RESULT MSG_ZGC_EQUIPMENT_INJECTION_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIPMENT_INJECTION_RESULT>(stream);
msgName = "MSG_ZGC_EQUIPMENT_INJECTION_RESULT";
Parser.Parse(MSG_ZGC_EQUIPMENT_INJECTION_RESULT);
}
public object Deserialize_MSG_ZGC_EQUIPMENT_INJECTION_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIPMENT_INJECTION_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_EQUIP_BETTER_EQUIPMENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_EQUIP_BETTER_EQUIPMENT MSG_ZGC_EQUIP_BETTER_EQUIPMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_BETTER_EQUIPMENT>(stream);
msgName = "MSG_ZGC_EQUIP_BETTER_EQUIPMENT";
Parser.Parse(MSG_ZGC_EQUIP_BETTER_EQUIPMENT);
}
public object Deserialize_MSG_ZGC_EQUIP_BETTER_EQUIPMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_EQUIP_BETTER_EQUIPMENT>(stream);
}

public void OnResponse_MSG_ZGC_HERO_NATURE(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_NATURE MSG_ZGC_HERO_NATURE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_NATURE>(stream);
msgName = "MSG_ZGC_HERO_NATURE";
Parser.Parse(MSG_ZGC_HERO_NATURE);
}
public object Deserialize_MSG_ZGC_HERO_NATURE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_NATURE>(stream);
}

public void OnResponse_MSG_ZGC_HERO_BATTLEPOWER(MemoryStream stream,out string msgName)
{
MSG_ZGC_HERO_BATTLEPOWER MSG_ZGC_HERO_BATTLEPOWER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_BATTLEPOWER>(stream);
msgName = "MSG_ZGC_HERO_BATTLEPOWER";
Parser.Parse(MSG_ZGC_HERO_BATTLEPOWER);
}
public object Deserialize_MSG_ZGC_HERO_BATTLEPOWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HERO_BATTLEPOWER>(stream);
}

public void OnResponse_MSG_ZGC_GET_HERO_POWER(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_HERO_POWER MSG_ZGC_GET_HERO_POWER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_HERO_POWER>(stream);
msgName = "MSG_ZGC_GET_HERO_POWER";
Parser.Parse(MSG_ZGC_GET_HERO_POWER);
}
public object Deserialize_MSG_ZGC_GET_HERO_POWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_HERO_POWER>(stream);
}

public void OnResponse_MSG_ZGC_DELEGATION_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_DELEGATION_LIST MSG_ZGC_DELEGATION_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATION_LIST>(stream);
msgName = "MSG_ZGC_DELEGATION_LIST";
Parser.Parse(MSG_ZGC_DELEGATION_LIST);
}
public object Deserialize_MSG_ZGC_DELEGATION_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATION_LIST>(stream);
}

public void OnResponse_MSG_ZGC_DELEGATE_HEROS(MemoryStream stream,out string msgName)
{
MSG_ZGC_DELEGATE_HEROS MSG_ZGC_DELEGATE_HEROS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATE_HEROS>(stream);
msgName = "MSG_ZGC_DELEGATE_HEROS";
Parser.Parse(MSG_ZGC_DELEGATE_HEROS);
}
public object Deserialize_MSG_ZGC_DELEGATE_HEROS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATE_HEROS>(stream);
}

public void OnResponse_MSG_ZGC_COMPLETE_DELEGATION(MemoryStream stream,out string msgName)
{
MSG_ZGC_COMPLETE_DELEGATION MSG_ZGC_COMPLETE_DELEGATION = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_COMPLETE_DELEGATION>(stream);
msgName = "MSG_ZGC_COMPLETE_DELEGATION";
Parser.Parse(MSG_ZGC_COMPLETE_DELEGATION);
}
public object Deserialize_MSG_ZGC_COMPLETE_DELEGATION(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_COMPLETE_DELEGATION>(stream);
}

public void OnResponse_MSG_ZGC_DELEGATION_REWARDS(MemoryStream stream,out string msgName)
{
MSG_ZGC_DELEGATION_REWARDS MSG_ZGC_DELEGATION_REWARDS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATION_REWARDS>(stream);
msgName = "MSG_ZGC_DELEGATION_REWARDS";
Parser.Parse(MSG_ZGC_DELEGATION_REWARDS);
}
public object Deserialize_MSG_ZGC_DELEGATION_REWARDS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATION_REWARDS>(stream);
}

public void OnResponse_MSG_ZGC_DELEGATION_DAILY_REFRESH(MemoryStream stream,out string msgName)
{
MSG_ZGC_DELEGATION_DAILY_REFRESH MSG_ZGC_DELEGATION_DAILY_REFRESH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATION_DAILY_REFRESH>(stream);
msgName = "MSG_ZGC_DELEGATION_DAILY_REFRESH";
Parser.Parse(MSG_ZGC_DELEGATION_DAILY_REFRESH);
}
public object Deserialize_MSG_ZGC_DELEGATION_DAILY_REFRESH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DELEGATION_DAILY_REFRESH>(stream);
}

public void OnResponse_MSG_ZGC_REFRESH_DELEGATION(MemoryStream stream,out string msgName)
{
MSG_ZGC_REFRESH_DELEGATION MSG_ZGC_REFRESH_DELEGATION = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REFRESH_DELEGATION>(stream);
msgName = "MSG_ZGC_REFRESH_DELEGATION";
Parser.Parse(MSG_ZGC_REFRESH_DELEGATION);
}
public object Deserialize_MSG_ZGC_REFRESH_DELEGATION(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REFRESH_DELEGATION>(stream);
}

public void OnResponse_MSG_ZGC_BUY_DELEGATION_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_BUY_DELEGATION_COUNT MSG_ZGC_BUY_DELEGATION_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_DELEGATION_COUNT>(stream);
msgName = "MSG_ZGC_BUY_DELEGATION_COUNT";
Parser.Parse(MSG_ZGC_BUY_DELEGATION_COUNT);
}
public object Deserialize_MSG_ZGC_BUY_DELEGATION_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_DELEGATION_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_HUNTING_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_HUNTING_INFO MSG_ZGC_HUNTING_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_INFO>(stream);
msgName = "MSG_ZGC_HUNTING_INFO";
Parser.Parse(MSG_ZGC_HUNTING_INFO);
}
public object Deserialize_MSG_ZGC_HUNTING_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_INFO>(stream);
}

public void OnResponse_MSG_ZGC_BATTLE_START_TIME(MemoryStream stream,out string msgName)
{
MSG_ZGC_BATTLE_START_TIME MSG_ZGC_BATTLE_START_TIME = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_START_TIME>(stream);
msgName = "MSG_ZGC_BATTLE_START_TIME";
Parser.Parse(MSG_ZGC_BATTLE_START_TIME);
}
public object Deserialize_MSG_ZGC_BATTLE_START_TIME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_START_TIME>(stream);
}

public void OnResponse_MSG_ZGC_HUNTING_DROP_SOULRING(MemoryStream stream,out string msgName)
{
MSG_ZGC_HUNTING_DROP_SOULRING MSG_ZGC_HUNTING_DROP_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_DROP_SOULRING>(stream);
msgName = "MSG_ZGC_HUNTING_DROP_SOULRING";
Parser.Parse(MSG_ZGC_HUNTING_DROP_SOULRING);
}
public object Deserialize_MSG_ZGC_HUNTING_DROP_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_DROP_SOULRING>(stream);
}

public void OnResponse_MSG_ZGC_HUNTING_CHALLENBGE_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_HUNTING_CHALLENBGE_COUNT MSG_ZGC_HUNTING_CHALLENBGE_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_CHALLENBGE_COUNT>(stream);
msgName = "MSG_ZGC_HUNTING_CHALLENBGE_COUNT";
Parser.Parse(MSG_ZGC_HUNTING_CHALLENBGE_COUNT);
}
public object Deserialize_MSG_ZGC_HUNTING_CHALLENBGE_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_CHALLENBGE_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_HUNTING_SWEEP(MemoryStream stream,out string msgName)
{
MSG_ZGC_HUNTING_SWEEP MSG_ZGC_HUNTING_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_SWEEP>(stream);
msgName = "MSG_ZGC_HUNTING_SWEEP";
Parser.Parse(MSG_ZGC_HUNTING_SWEEP);
}
public object Deserialize_MSG_ZGC_HUNTING_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_SWEEP>(stream);
}

public void OnResponse_MSG_ZGC_CONTINUE_HUNTING(MemoryStream stream,out string msgName)
{
MSG_ZGC_CONTINUE_HUNTING MSG_ZGC_CONTINUE_HUNTING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CONTINUE_HUNTING>(stream);
msgName = "MSG_ZGC_CONTINUE_HUNTING";
Parser.Parse(MSG_ZGC_CONTINUE_HUNTING);
}
public object Deserialize_MSG_ZGC_CONTINUE_HUNTING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CONTINUE_HUNTING>(stream);
}

public void OnResponse_MSG_ZGC_HUNTING_ACTICITY_SWEEP(MemoryStream stream,out string msgName)
{
MSG_ZGC_HUNTING_ACTICITY_SWEEP MSG_ZGC_HUNTING_ACTICITY_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_ACTICITY_SWEEP>(stream);
msgName = "MSG_ZGC_HUNTING_ACTICITY_SWEEP";
Parser.Parse(MSG_ZGC_HUNTING_ACTICITY_SWEEP);
}
public object Deserialize_MSG_ZGC_HUNTING_ACTICITY_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_ACTICITY_SWEEP>(stream);
}

public void OnResponse_MSG_ZGC_HUNTING_ACTICITY_UNLOCK(MemoryStream stream,out string msgName)
{
MSG_ZGC_HUNTING_ACTICITY_UNLOCK MSG_ZGC_HUNTING_ACTICITY_UNLOCK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_ACTICITY_UNLOCK>(stream);
msgName = "MSG_ZGC_HUNTING_ACTICITY_UNLOCK";
Parser.Parse(MSG_ZGC_HUNTING_ACTICITY_UNLOCK);
}
public object Deserialize_MSG_ZGC_HUNTING_ACTICITY_UNLOCK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HUNTING_ACTICITY_UNLOCK>(stream);
}

public void OnResponse_MSG_ZGC_INTERGRAL_BOSS_STATE(MemoryStream stream,out string msgName)
{
MSG_ZGC_INTERGRAL_BOSS_STATE MSG_ZGC_INTERGRAL_BOSS_STATE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERGRAL_BOSS_STATE>(stream);
msgName = "MSG_ZGC_INTERGRAL_BOSS_STATE";
Parser.Parse(MSG_ZGC_INTERGRAL_BOSS_STATE);
}
public object Deserialize_MSG_ZGC_INTERGRAL_BOSS_STATE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERGRAL_BOSS_STATE>(stream);
}

public void OnResponse_MSG_ZGC_INTERGRAL_BOSS_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_INTERGRAL_BOSS_INFO MSG_ZGC_INTERGRAL_BOSS_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERGRAL_BOSS_INFO>(stream);
msgName = "MSG_ZGC_INTERGRAL_BOSS_INFO";
Parser.Parse(MSG_ZGC_INTERGRAL_BOSS_INFO);
}
public object Deserialize_MSG_ZGC_INTERGRAL_BOSS_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERGRAL_BOSS_INFO>(stream);
}

public void OnResponse_MSG_ZGC_NPC_DISAPPEAR(MemoryStream stream,out string msgName)
{
MSG_ZGC_NPC_DISAPPEAR MSG_ZGC_NPC_DISAPPEAR = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_DISAPPEAR>(stream);
msgName = "MSG_ZGC_NPC_DISAPPEAR";
Parser.Parse(MSG_ZGC_NPC_DISAPPEAR);
}
public object Deserialize_MSG_ZGC_NPC_DISAPPEAR(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_DISAPPEAR>(stream);
}

public void OnResponse_MSG_ZGC_NPC_APPEAR(MemoryStream stream,out string msgName)
{
MSG_ZGC_NPC_APPEAR MSG_ZGC_NPC_APPEAR = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_APPEAR>(stream);
msgName = "MSG_ZGC_NPC_APPEAR";
Parser.Parse(MSG_ZGC_NPC_APPEAR);
}
public object Deserialize_MSG_ZGC_NPC_APPEAR(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NPC_APPEAR>(stream);
}

public void OnResponse_MSG_ZGC_INTERGRAL_BOSS_KILLINFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_INTERGRAL_BOSS_KILLINFO MSG_ZGC_INTERGRAL_BOSS_KILLINFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERGRAL_BOSS_KILLINFO>(stream);
msgName = "MSG_ZGC_INTERGRAL_BOSS_KILLINFO";
Parser.Parse(MSG_ZGC_INTERGRAL_BOSS_KILLINFO);
}
public object Deserialize_MSG_ZGC_INTERGRAL_BOSS_KILLINFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INTERGRAL_BOSS_KILLINFO>(stream);
}

public void OnResponse_MSG_ZGC_ARENA_MANAGER(MemoryStream stream,out string msgName)
{
MSG_ZGC_ARENA_MANAGER MSG_ZGC_ARENA_MANAGER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ARENA_MANAGER>(stream);
msgName = "MSG_ZGC_ARENA_MANAGER";
Parser.Parse(MSG_ZGC_ARENA_MANAGER);
}
public object Deserialize_MSG_ZGC_ARENA_MANAGER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ARENA_MANAGER>(stream);
}

public void OnResponse_MSG_ZGC_SAVE_DEFEMSIVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_SAVE_DEFEMSIVE MSG_ZGC_SAVE_DEFEMSIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SAVE_DEFEMSIVE>(stream);
msgName = "MSG_ZGC_SAVE_DEFEMSIVE";
Parser.Parse(MSG_ZGC_SAVE_DEFEMSIVE);
}
public object Deserialize_MSG_ZGC_SAVE_DEFEMSIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SAVE_DEFEMSIVE>(stream);
}

public void OnResponse_MSG_ZGC_RESET_ARENA_FIGHT_TIME(MemoryStream stream,out string msgName)
{
MSG_ZGC_RESET_ARENA_FIGHT_TIME MSG_ZGC_RESET_ARENA_FIGHT_TIME = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESET_ARENA_FIGHT_TIME>(stream);
msgName = "MSG_ZGC_RESET_ARENA_FIGHT_TIME";
Parser.Parse(MSG_ZGC_RESET_ARENA_FIGHT_TIME);
}
public object Deserialize_MSG_ZGC_RESET_ARENA_FIGHT_TIME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESET_ARENA_FIGHT_TIME>(stream);
}

public void OnResponse_MSG_ZGC_GET_RANK_LEVEL_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_RANK_LEVEL_REWARD MSG_ZGC_GET_RANK_LEVEL_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_RANK_LEVEL_REWARD>(stream);
msgName = "MSG_ZGC_GET_RANK_LEVEL_REWARD";
Parser.Parse(MSG_ZGC_GET_RANK_LEVEL_REWARD);
}
public object Deserialize_MSG_ZGC_GET_RANK_LEVEL_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_RANK_LEVEL_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_GET_ARENA_CHALLENGERS(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_ARENA_CHALLENGERS MSG_ZGC_GET_ARENA_CHALLENGERS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_ARENA_CHALLENGERS>(stream);
msgName = "MSG_ZGC_GET_ARENA_CHALLENGERS";
Parser.Parse(MSG_ZGC_GET_ARENA_CHALLENGERS);
}
public object Deserialize_MSG_ZGC_GET_ARENA_CHALLENGERS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_ARENA_CHALLENGERS>(stream);
}

public void OnResponse_MSG_ZGC_ARENA_RANK_INFO_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_ARENA_RANK_INFO_LIST MSG_ZGC_ARENA_RANK_INFO_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ARENA_RANK_INFO_LIST>(stream);
msgName = "MSG_ZGC_ARENA_RANK_INFO_LIST";
Parser.Parse(MSG_ZGC_ARENA_RANK_INFO_LIST);
}
public object Deserialize_MSG_ZGC_ARENA_RANK_INFO_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ARENA_RANK_INFO_LIST>(stream);
}

public void OnResponse_MSG_ZGC_ARENA_CHALLENGER_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_ARENA_CHALLENGER_HERO_INFO MSG_ZGC_ARENA_CHALLENGER_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ARENA_CHALLENGER_HERO_INFO>(stream);
msgName = "MSG_ZGC_ARENA_CHALLENGER_HERO_INFO";
Parser.Parse(MSG_ZGC_ARENA_CHALLENGER_HERO_INFO);
}
public object Deserialize_MSG_ZGC_ARENA_CHALLENGER_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ARENA_CHALLENGER_HERO_INFO>(stream);
}

public void OnResponse_MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO>(stream);
msgName = "MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO";
Parser.Parse(MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO);
}
public object Deserialize_MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO>(stream);
}

public void OnResponse_MSG_ZRZ_RETURN_ARENA_CHALLENGER(MemoryStream stream,out string msgName)
{
MSG_ZRZ_RETURN_ARENA_CHALLENGER MSG_ZRZ_RETURN_ARENA_CHALLENGER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZRZ_RETURN_ARENA_CHALLENGER>(stream);
msgName = "MSG_ZRZ_RETURN_ARENA_CHALLENGER";
Parser.Parse(MSG_ZRZ_RETURN_ARENA_CHALLENGER);
}
public object Deserialize_MSG_ZRZ_RETURN_ARENA_CHALLENGER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZRZ_RETURN_ARENA_CHALLENGER>(stream);
}

public void OnResponse_MSG_ZGC_CHALLENGER_RANK_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHALLENGER_RANK_CHANGE MSG_ZGC_CHALLENGER_RANK_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHALLENGER_RANK_CHANGE>(stream);
msgName = "MSG_ZGC_CHALLENGER_RANK_CHANGE";
Parser.Parse(MSG_ZGC_CHALLENGER_RANK_CHANGE);
}
public object Deserialize_MSG_ZGC_CHALLENGER_RANK_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHALLENGER_RANK_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_CHALLENGE_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHALLENGE_RESULT MSG_ZGC_CHALLENGE_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHALLENGE_RESULT>(stream);
msgName = "MSG_ZGC_CHALLENGE_RESULT";
Parser.Parse(MSG_ZGC_CHALLENGE_RESULT);
}
public object Deserialize_MSG_ZGC_CHALLENGE_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHALLENGE_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_SECRET_AREA_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_SECRET_AREA_INFO MSG_ZGC_SECRET_AREA_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_INFO>(stream);
msgName = "MSG_ZGC_SECRET_AREA_INFO";
Parser.Parse(MSG_ZGC_SECRET_AREA_INFO);
}
public object Deserialize_MSG_ZGC_SECRET_AREA_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_INFO>(stream);
}

public void OnResponse_MSG_ZGC_SECRET_AREA_SWEEP(MemoryStream stream,out string msgName)
{
MSG_ZGC_SECRET_AREA_SWEEP MSG_ZGC_SECRET_AREA_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_SWEEP>(stream);
msgName = "MSG_ZGC_SECRET_AREA_SWEEP";
Parser.Parse(MSG_ZGC_SECRET_AREA_SWEEP);
}
public object Deserialize_MSG_ZGC_SECRET_AREA_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_SWEEP>(stream);
}

public void OnResponse_MSG_ZGC_SECRET_AREA_RANK_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_SECRET_AREA_RANK_INFO MSG_ZGC_SECRET_AREA_RANK_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_RANK_INFO>(stream);
msgName = "MSG_ZGC_SECRET_AREA_RANK_INFO";
Parser.Parse(MSG_ZGC_SECRET_AREA_RANK_INFO);
}
public object Deserialize_MSG_ZGC_SECRET_AREA_RANK_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_RANK_INFO>(stream);
}

public void OnResponse_MSG_ZGC_SECRET_AREA_RANK_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_SECRET_AREA_RANK_LIST MSG_ZGC_SECRET_AREA_RANK_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_RANK_LIST>(stream);
msgName = "MSG_ZGC_SECRET_AREA_RANK_LIST";
Parser.Parse(MSG_ZGC_SECRET_AREA_RANK_LIST);
}
public object Deserialize_MSG_ZGC_SECRET_AREA_RANK_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_RANK_LIST>(stream);
}

public void OnResponse_MSG_ZGC_SECRET_AREA_CONT_FIGHT(MemoryStream stream,out string msgName)
{
MSG_ZGC_SECRET_AREA_CONT_FIGHT MSG_ZGC_SECRET_AREA_CONT_FIGHT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_CONT_FIGHT>(stream);
msgName = "MSG_ZGC_SECRET_AREA_CONT_FIGHT";
Parser.Parse(MSG_ZGC_SECRET_AREA_CONT_FIGHT);
}
public object Deserialize_MSG_ZGC_SECRET_AREA_CONT_FIGHT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SECRET_AREA_CONT_FIGHT>(stream);
}

public void OnResponse_MSG_ZGC_PASSCARD_PANEL_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_PASSCARD_PANEL_INFO MSG_ZGC_PASSCARD_PANEL_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_PANEL_INFO>(stream);
msgName = "MSG_ZGC_PASSCARD_PANEL_INFO";
Parser.Parse(MSG_ZGC_PASSCARD_PANEL_INFO);
}
public object Deserialize_MSG_ZGC_PASSCARD_PANEL_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_PANEL_INFO>(stream);
}

public void OnResponse_MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT>(stream);
msgName = "MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT";
Parser.Parse(MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT);
}
public object Deserialize_MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT>(stream);
msgName = "MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT";
Parser.Parse(MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT);
}
public object Deserialize_MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT>(stream);
msgName = "MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT";
Parser.Parse(MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT);
}
public object Deserialize_MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_PASSCARD_RECHARGE_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_PASSCARD_RECHARGE_RESULT MSG_ZGC_PASSCARD_RECHARGE_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_RECHARGE_RESULT>(stream);
msgName = "MSG_ZGC_PASSCARD_RECHARGE_RESULT";
Parser.Parse(MSG_ZGC_PASSCARD_RECHARGE_RESULT);
}
public object Deserialize_MSG_ZGC_PASSCARD_RECHARGE_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_RECHARGE_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_PASSCARD_TASK(MemoryStream stream,out string msgName)
{
MSG_ZGC_PASSCARD_TASK MSG_ZGC_PASSCARD_TASK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_TASK>(stream);
msgName = "MSG_ZGC_PASSCARD_TASK";
Parser.Parse(MSG_ZGC_PASSCARD_TASK);
}
public object Deserialize_MSG_ZGC_PASSCARD_TASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_TASK>(stream);
}

public void OnResponse_MSG_ZGC_UPDATE_PASSCARD_TASK(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPDATE_PASSCARD_TASK MSG_ZGC_UPDATE_PASSCARD_TASK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_PASSCARD_TASK>(stream);
msgName = "MSG_ZGC_UPDATE_PASSCARD_TASK";
Parser.Parse(MSG_ZGC_UPDATE_PASSCARD_TASK);
}
public object Deserialize_MSG_ZGC_UPDATE_PASSCARD_TASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_PASSCARD_TASK>(stream);
}

public void OnResponse_MSG_ZGC_PASSCARD_REWORDED_SEGMENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_PASSCARD_REWORDED_SEGMENT MSG_ZGC_PASSCARD_REWORDED_SEGMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_REWORDED_SEGMENT>(stream);
msgName = "MSG_ZGC_PASSCARD_REWORDED_SEGMENT";
Parser.Parse(MSG_ZGC_PASSCARD_REWORDED_SEGMENT);
}
public object Deserialize_MSG_ZGC_PASSCARD_REWORDED_SEGMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PASSCARD_REWORDED_SEGMENT>(stream);
}

public void OnResponse_MSG_ZGC_DRAW_HERO(MemoryStream stream,out string msgName)
{
MSG_ZGC_DRAW_HERO MSG_ZGC_DRAW_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DRAW_HERO>(stream);
msgName = "MSG_ZGC_DRAW_HERO";
Parser.Parse(MSG_ZGC_DRAW_HERO);
}
public object Deserialize_MSG_ZGC_DRAW_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DRAW_HERO>(stream);
}

public void OnResponse_MSG_ZGC_ACTIVATE_HERO_COMBO(MemoryStream stream,out string msgName)
{
MSG_ZGC_ACTIVATE_HERO_COMBO MSG_ZGC_ACTIVATE_HERO_COMBO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVATE_HERO_COMBO>(stream);
msgName = "MSG_ZGC_ACTIVATE_HERO_COMBO";
Parser.Parse(MSG_ZGC_ACTIVATE_HERO_COMBO);
}
public object Deserialize_MSG_ZGC_ACTIVATE_HERO_COMBO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ACTIVATE_HERO_COMBO>(stream);
}

public void OnResponse_MSG_ZGC_DRAW_MANAGER(MemoryStream stream,out string msgName)
{
MSG_ZGC_DRAW_MANAGER MSG_ZGC_DRAW_MANAGER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DRAW_MANAGER>(stream);
msgName = "MSG_ZGC_DRAW_MANAGER";
Parser.Parse(MSG_ZGC_DRAW_MANAGER);
}
public object Deserialize_MSG_ZGC_DRAW_MANAGER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DRAW_MANAGER>(stream);
}

public void OnResponse_MSG_ZGC_DRAW_ITEN(MemoryStream stream,out string msgName)
{
MSG_ZGC_DRAW_ITEN MSG_ZGC_DRAW_ITEN = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DRAW_ITEN>(stream);
msgName = "MSG_ZGC_DRAW_ITEN";
Parser.Parse(MSG_ZGC_DRAW_ITEN);
}
public object Deserialize_MSG_ZGC_DRAW_ITEN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_DRAW_ITEN>(stream);
}

public void OnResponse_MSG_ZGC_CHAPTER_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAPTER_INFO MSG_ZGC_CHAPTER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_INFO>(stream);
msgName = "MSG_ZGC_CHAPTER_INFO";
Parser.Parse(MSG_ZGC_CHAPTER_INFO);
}
public object Deserialize_MSG_ZGC_CHAPTER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CHAPTER_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAPTER_REWARD MSG_ZGC_CHAPTER_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_REWARD>(stream);
msgName = "MSG_ZGC_CHAPTER_REWARD";
Parser.Parse(MSG_ZGC_CHAPTER_REWARD);
}
public object Deserialize_MSG_ZGC_CHAPTER_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_CHAPTER_SWEEP(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAPTER_SWEEP MSG_ZGC_CHAPTER_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_SWEEP>(stream);
msgName = "MSG_ZGC_CHAPTER_SWEEP";
Parser.Parse(MSG_ZGC_CHAPTER_SWEEP);
}
public object Deserialize_MSG_ZGC_CHAPTER_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_SWEEP>(stream);
}

public void OnResponse_MSG_ZGC_CHAPTER_BUY_POWER(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAPTER_BUY_POWER MSG_ZGC_CHAPTER_BUY_POWER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_BUY_POWER>(stream);
msgName = "MSG_ZGC_CHAPTER_BUY_POWER";
Parser.Parse(MSG_ZGC_CHAPTER_BUY_POWER);
}
public object Deserialize_MSG_ZGC_CHAPTER_BUY_POWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_BUY_POWER>(stream);
}

public void OnResponse_MSG_ZGC_CHAPTER_NEXT_PAGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAPTER_NEXT_PAGE MSG_ZGC_CHAPTER_NEXT_PAGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_NEXT_PAGE>(stream);
msgName = "MSG_ZGC_CHAPTER_NEXT_PAGE";
Parser.Parse(MSG_ZGC_CHAPTER_NEXT_PAGE);
}
public object Deserialize_MSG_ZGC_CHAPTER_NEXT_PAGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_NEXT_PAGE>(stream);
}

public void OnResponse_MSG_ZGC_CHAPTER_REWATRD_REDDOT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHAPTER_REWATRD_REDDOT MSG_ZGC_CHAPTER_REWATRD_REDDOT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_REWATRD_REDDOT>(stream);
msgName = "MSG_ZGC_CHAPTER_REWATRD_REDDOT";
Parser.Parse(MSG_ZGC_CHAPTER_REWATRD_REDDOT);
}
public object Deserialize_MSG_ZGC_CHAPTER_REWATRD_REDDOT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHAPTER_REWATRD_REDDOT>(stream);
}

public void OnResponse_MSG_ZGC_BENEFIT_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_BENEFIT_INFO MSG_ZGC_BENEFIT_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BENEFIT_INFO>(stream);
msgName = "MSG_ZGC_BENEFIT_INFO";
Parser.Parse(MSG_ZGC_BENEFIT_INFO);
}
public object Deserialize_MSG_ZGC_BENEFIT_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BENEFIT_INFO>(stream);
}

public void OnResponse_MSG_ZGC_BENEFIT_SWEEP(MemoryStream stream,out string msgName)
{
MSG_ZGC_BENEFIT_SWEEP MSG_ZGC_BENEFIT_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BENEFIT_SWEEP>(stream);
msgName = "MSG_ZGC_BENEFIT_SWEEP";
Parser.Parse(MSG_ZGC_BENEFIT_SWEEP);
}
public object Deserialize_MSG_ZGC_BENEFIT_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BENEFIT_SWEEP>(stream);
}

public void OnResponse_MSG_ZGC_GOD_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_HERO_INFO MSG_ZGC_GOD_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_HERO_INFO>(stream);
msgName = "MSG_ZGC_GOD_HERO_INFO";
Parser.Parse(MSG_ZGC_GOD_HERO_INFO);
}
public object Deserialize_MSG_ZGC_GOD_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_HERO_INFO>(stream);
}

public void OnResponse_MSG_GOD_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_GOD_HERO_INFO MSG_GOD_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_GOD_HERO_INFO>(stream);
msgName = "MSG_GOD_HERO_INFO";
Parser.Parse(MSG_GOD_HERO_INFO);
}
public object Deserialize_MSG_GOD_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GOD_HERO_INFO>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_BUY_POWER(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_BUY_POWER MSG_ZGC_GOD_PATH_BUY_POWER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_BUY_POWER>(stream);
msgName = "MSG_ZGC_GOD_PATH_BUY_POWER";
Parser.Parse(MSG_ZGC_GOD_PATH_BUY_POWER);
}
public object Deserialize_MSG_ZGC_GOD_PATH_BUY_POWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_BUY_POWER>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START>(stream);
msgName = "MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START";
Parser.Parse(MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START);
}
public object Deserialize_MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_USE_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_USE_ITEM MSG_ZGC_GOD_PATH_USE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_USE_ITEM>(stream);
msgName = "MSG_ZGC_GOD_PATH_USE_ITEM";
Parser.Parse(MSG_ZGC_GOD_PATH_USE_ITEM);
}
public object Deserialize_MSG_ZGC_GOD_PATH_USE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_USE_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY>(stream);
msgName = "MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY";
Parser.Parse(MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY);
}
public object Deserialize_MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_TRAIN_BODY(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_TRAIN_BODY MSG_ZGC_GOD_PATH_TRAIN_BODY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_TRAIN_BODY>(stream);
msgName = "MSG_ZGC_GOD_PATH_TRAIN_BODY";
Parser.Parse(MSG_ZGC_GOD_PATH_TRAIN_BODY);
}
public object Deserialize_MSG_ZGC_GOD_PATH_TRAIN_BODY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_TRAIN_BODY>(stream);
}

public void OnResponse_MSG_ZGC_GOD_FINISH_STAGE_TASK(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_FINISH_STAGE_TASK MSG_ZGC_GOD_FINISH_STAGE_TASK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_FINISH_STAGE_TASK>(stream);
msgName = "MSG_ZGC_GOD_FINISH_STAGE_TASK";
Parser.Parse(MSG_ZGC_GOD_FINISH_STAGE_TASK);
}
public object Deserialize_MSG_ZGC_GOD_FINISH_STAGE_TASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_FINISH_STAGE_TASK>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE>(stream);
msgName = "MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE";
Parser.Parse(MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE);
}
public object Deserialize_MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART>(stream);
msgName = "MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART";
Parser.Parse(MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART);
}
public object Deserialize_MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART>(stream);
msgName = "MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART";
Parser.Parse(MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART);
}
public object Deserialize_MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW>(stream);
msgName = "MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW";
Parser.Parse(MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW);
}
public object Deserialize_MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_BUY_TRIDENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_BUY_TRIDENT MSG_ZGC_GOD_PATH_BUY_TRIDENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_BUY_TRIDENT>(stream);
msgName = "MSG_ZGC_GOD_PATH_BUY_TRIDENT";
Parser.Parse(MSG_ZGC_GOD_PATH_BUY_TRIDENT);
}
public object Deserialize_MSG_ZGC_GOD_PATH_BUY_TRIDENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_BUY_TRIDENT>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_USE_TRIDENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_USE_TRIDENT MSG_ZGC_GOD_PATH_USE_TRIDENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_USE_TRIDENT>(stream);
msgName = "MSG_ZGC_GOD_PATH_USE_TRIDENT";
Parser.Parse(MSG_ZGC_GOD_PATH_USE_TRIDENT);
}
public object Deserialize_MSG_ZGC_GOD_PATH_USE_TRIDENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_USE_TRIDENT>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_TRIDENT_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_TRIDENT_RESULT MSG_ZGC_GOD_PATH_TRIDENT_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_TRIDENT_RESULT>(stream);
msgName = "MSG_ZGC_GOD_PATH_TRIDENT_RESULT";
Parser.Parse(MSG_ZGC_GOD_PATH_TRIDENT_RESULT);
}
public object Deserialize_MSG_ZGC_GOD_PATH_TRIDENT_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_TRIDENT_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_PUSH_TRIDENT(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_PUSH_TRIDENT MSG_ZGC_GOD_PATH_PUSH_TRIDENT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_PUSH_TRIDENT>(stream);
msgName = "MSG_ZGC_GOD_PATH_PUSH_TRIDENT";
Parser.Parse(MSG_ZGC_GOD_PATH_PUSH_TRIDENT);
}
public object Deserialize_MSG_ZGC_GOD_PATH_PUSH_TRIDENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_PUSH_TRIDENT>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_LIGHT_PUZZLE(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_LIGHT_PUZZLE MSG_ZGC_GOD_PATH_LIGHT_PUZZLE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_LIGHT_PUZZLE>(stream);
msgName = "MSG_ZGC_GOD_PATH_LIGHT_PUZZLE";
Parser.Parse(MSG_ZGC_GOD_PATH_LIGHT_PUZZLE);
}
public object Deserialize_MSG_ZGC_GOD_PATH_LIGHT_PUZZLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_LIGHT_PUZZLE>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP>(stream);
msgName = "MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP";
Parser.Parse(MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP);
}
public object Deserialize_MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON>(stream);
msgName = "MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON";
Parser.Parse(MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON);
}
public object Deserialize_MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_ROCK(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_HEIGHT_ROCK MSG_ZGC_GOD_PATH_HEIGHT_ROCK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_ROCK>(stream);
msgName = "MSG_ZGC_GOD_PATH_HEIGHT_ROCK";
Parser.Parse(MSG_ZGC_GOD_PATH_HEIGHT_ROCK);
}
public object Deserialize_MSG_ZGC_GOD_PATH_HEIGHT_ROCK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_ROCK>(stream);
}

public void OnResponse_MSG_GOD_PATH_HEIGHT_ROCK_EVENT(MemoryStream stream,out string msgName)
{
MSG_GOD_PATH_HEIGHT_ROCK_EVENT MSG_GOD_PATH_HEIGHT_ROCK_EVENT = MessagePacker.ProtobufHelper.Deserialize<MSG_GOD_PATH_HEIGHT_ROCK_EVENT>(stream);
msgName = "MSG_GOD_PATH_HEIGHT_ROCK_EVENT";
Parser.Parse(MSG_GOD_PATH_HEIGHT_ROCK_EVENT);
}
public object Deserialize_MSG_GOD_PATH_HEIGHT_ROCK_EVENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_GOD_PATH_HEIGHT_ROCK_EVENT>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM>(stream);
msgName = "MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM";
Parser.Parse(MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM);
}
public object Deserialize_MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM>(stream);
msgName = "MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM";
Parser.Parse(MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM);
}
public object Deserialize_MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD>(stream);
msgName = "MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD";
Parser.Parse(MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD);
}
public object Deserialize_MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD>(stream);
msgName = "MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD";
Parser.Parse(MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD);
}
public object Deserialize_MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO>(stream);
msgName = "MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO";
Parser.Parse(MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO);
}
public object Deserialize_MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO>(stream);
}

public void OnResponse_MSG_ZGC_WELFARE_TRIGGER_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_WELFARE_TRIGGER_INFO MSG_ZGC_WELFARE_TRIGGER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_WELFARE_TRIGGER_INFO>(stream);
msgName = "MSG_ZGC_WELFARE_TRIGGER_INFO";
Parser.Parse(MSG_ZGC_WELFARE_TRIGGER_INFO);
}
public object Deserialize_MSG_ZGC_WELFARE_TRIGGER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_WELFARE_TRIGGER_INFO>(stream);
}

public void OnResponse_MSG_ZGC_WELFARE_TRIGGER_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_WELFARE_TRIGGER_CHANGE MSG_ZGC_WELFARE_TRIGGER_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_WELFARE_TRIGGER_CHANGE>(stream);
msgName = "MSG_ZGC_WELFARE_TRIGGER_CHANGE";
Parser.Parse(MSG_ZGC_WELFARE_TRIGGER_CHANGE);
}
public object Deserialize_MSG_ZGC_WELFARE_TRIGGER_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_WELFARE_TRIGGER_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_WELFARE_TRIGGER_STATE(MemoryStream stream,out string msgName)
{
MSG_ZGC_WELFARE_TRIGGER_STATE MSG_ZGC_WELFARE_TRIGGER_STATE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_WELFARE_TRIGGER_STATE>(stream);
msgName = "MSG_ZGC_WELFARE_TRIGGER_STATE";
Parser.Parse(MSG_ZGC_WELFARE_TRIGGER_STATE);
}
public object Deserialize_MSG_ZGC_WELFARE_TRIGGER_STATE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_WELFARE_TRIGGER_STATE>(stream);
}

public void OnResponse_MSG_ZGC_CROSS_BATTLE_MANAGER(MemoryStream stream,out string msgName)
{
MSG_ZGC_CROSS_BATTLE_MANAGER MSG_ZGC_CROSS_BATTLE_MANAGER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_BATTLE_MANAGER>(stream);
msgName = "MSG_ZGC_CROSS_BATTLE_MANAGER";
Parser.Parse(MSG_ZGC_CROSS_BATTLE_MANAGER);
}
public object Deserialize_MSG_ZGC_CROSS_BATTLE_MANAGER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_BATTLE_MANAGER>(stream);
}

public void OnResponse_MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE>(stream);
msgName = "MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE";
Parser.Parse(MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE);
}
public object Deserialize_MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE>(stream);
}

public void OnResponse_MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD>(stream);
msgName = "MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD";
Parser.Parse(MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD);
}
public object Deserialize_MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD>(stream);
msgName = "MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD";
Parser.Parse(MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD);
}
public object Deserialize_MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST>(stream);
msgName = "MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST";
Parser.Parse(MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST);
}
public object Deserialize_MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST>(stream);
}

public void OnResponse_MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS>(stream);
msgName = "MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS";
Parser.Parse(MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS);
}
public object Deserialize_MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS>(stream);
}

public void OnResponse_MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO>(stream);
msgName = "MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO";
Parser.Parse(MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO);
}
public object Deserialize_MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO>(stream);
}

public void OnResponse_MSG_ZGC_SHOW_CROSS_LEADER_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOW_CROSS_LEADER_INFO MSG_ZGC_SHOW_CROSS_LEADER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_CROSS_LEADER_INFO>(stream);
msgName = "MSG_ZGC_SHOW_CROSS_LEADER_INFO";
Parser.Parse(MSG_ZGC_SHOW_CROSS_LEADER_INFO);
}
public object Deserialize_MSG_ZGC_SHOW_CROSS_LEADER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_CROSS_LEADER_INFO>(stream);
}

public void OnResponse_MSG_ZGC_UPDATE_CROSS_QUEUE(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPDATE_CROSS_QUEUE MSG_ZGC_UPDATE_CROSS_QUEUE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_CROSS_QUEUE>(stream);
msgName = "MSG_ZGC_UPDATE_CROSS_QUEUE";
Parser.Parse(MSG_ZGC_UPDATE_CROSS_QUEUE);
}
public object Deserialize_MSG_ZGC_UPDATE_CROSS_QUEUE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_CROSS_QUEUE>(stream);
}

public void OnResponse_MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO>(stream);
msgName = "MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO";
Parser.Parse(MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO);
}
public object Deserialize_MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO>(stream);
msgName = "MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO";
Parser.Parse(MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO);
}
public object Deserialize_MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO>(stream);
}

public void OnResponse_MSG_ZGC_GET_CROSS_VIDEO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_CROSS_VIDEO MSG_ZGC_GET_CROSS_VIDEO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_VIDEO>(stream);
msgName = "MSG_ZGC_GET_CROSS_VIDEO";
Parser.Parse(MSG_ZGC_GET_CROSS_VIDEO);
}
public object Deserialize_MSG_ZGC_GET_CROSS_VIDEO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_VIDEO>(stream);
}

public void OnResponse_MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD>(stream);
msgName = "MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD";
Parser.Parse(MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD);
}
public object Deserialize_MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD>(stream);
msgName = "MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD";
Parser.Parse(MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD);
}
public object Deserialize_MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_GET_GUESSING_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_GUESSING_INFO MSG_ZGC_GET_GUESSING_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_GUESSING_INFO>(stream);
msgName = "MSG_ZGC_GET_GUESSING_INFO";
Parser.Parse(MSG_ZGC_GET_GUESSING_INFO);
}
public object Deserialize_MSG_ZGC_GET_GUESSING_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_GUESSING_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CROSS_GUESSING_CHOOSE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CROSS_GUESSING_CHOOSE MSG_ZGC_CROSS_GUESSING_CHOOSE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_GUESSING_CHOOSE>(stream);
msgName = "MSG_ZGC_CROSS_GUESSING_CHOOSE";
Parser.Parse(MSG_ZGC_CROSS_GUESSING_CHOOSE);
}
public object Deserialize_MSG_ZGC_CROSS_GUESSING_CHOOSE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CROSS_GUESSING_CHOOSE>(stream);
}

public void OnResponse_MSG_ZGC_WISHPOOL_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_WISHPOOL_INFO MSG_ZGC_WISHPOOL_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_WISHPOOL_INFO>(stream);
msgName = "MSG_ZGC_WISHPOOL_INFO";
Parser.Parse(MSG_ZGC_WISHPOOL_INFO);
}
public object Deserialize_MSG_ZGC_WISHPOOL_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_WISHPOOL_INFO>(stream);
}

public void OnResponse_MSG_ZGC_USINIG_WISHPOOL(MemoryStream stream,out string msgName)
{
MSG_ZGC_USINIG_WISHPOOL MSG_ZGC_USINIG_WISHPOOL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USINIG_WISHPOOL>(stream);
msgName = "MSG_ZGC_USINIG_WISHPOOL";
Parser.Parse(MSG_ZGC_USINIG_WISHPOOL);
}
public object Deserialize_MSG_ZGC_USINIG_WISHPOOL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USINIG_WISHPOOL>(stream);
}

public void OnResponse_MSG_ZGC_CAMPBUILD_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMPBUILD_INFO MSG_ZGC_CAMPBUILD_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBUILD_INFO>(stream);
msgName = "MSG_ZGC_CAMPBUILD_INFO";
Parser.Parse(MSG_ZGC_CAMPBUILD_INFO);
}
public object Deserialize_MSG_ZGC_CAMPBUILD_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBUILD_INFO>(stream);
}

public void OnResponse_MSG_ZGC_SYNC_CAMPBUILD_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_SYNC_CAMPBUILD_INFO MSG_ZGC_SYNC_CAMPBUILD_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_CAMPBUILD_INFO>(stream);
msgName = "MSG_ZGC_SYNC_CAMPBUILD_INFO";
Parser.Parse(MSG_ZGC_SYNC_CAMPBUILD_INFO);
}
public object Deserialize_MSG_ZGC_SYNC_CAMPBUILD_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_CAMPBUILD_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CAMPBUILD_GO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMPBUILD_GO MSG_ZGC_CAMPBUILD_GO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBUILD_GO>(stream);
msgName = "MSG_ZGC_CAMPBUILD_GO";
Parser.Parse(MSG_ZGC_CAMPBUILD_GO);
}
public object Deserialize_MSG_ZGC_CAMPBUILD_GO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBUILD_GO>(stream);
}

public void OnResponse_MSG_ZGC_BUY_CAMPBUILD_GO_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_BUY_CAMPBUILD_GO_COUNT MSG_ZGC_BUY_CAMPBUILD_GO_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_CAMPBUILD_GO_COUNT>(stream);
msgName = "MSG_ZGC_BUY_CAMPBUILD_GO_COUNT";
Parser.Parse(MSG_ZGC_BUY_CAMPBUILD_GO_COUNT);
}
public object Deserialize_MSG_ZGC_BUY_CAMPBUILD_GO_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_CAMPBUILD_GO_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_CAMPBUILD_RANK_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMPBUILD_RANK_LIST MSG_ZGC_CAMPBUILD_RANK_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBUILD_RANK_LIST>(stream);
msgName = "MSG_ZGC_CAMPBUILD_RANK_LIST";
Parser.Parse(MSG_ZGC_CAMPBUILD_RANK_LIST);
}
public object Deserialize_MSG_ZGC_CAMPBUILD_RANK_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBUILD_RANK_LIST>(stream);
}

public void OnResponse_MSG_ZGC_OPEN_CAMPBUILD_BOX(MemoryStream stream,out string msgName)
{
MSG_ZGC_OPEN_CAMPBUILD_BOX MSG_ZGC_OPEN_CAMPBUILD_BOX = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_OPEN_CAMPBUILD_BOX>(stream);
msgName = "MSG_ZGC_OPEN_CAMPBUILD_BOX";
Parser.Parse(MSG_ZGC_OPEN_CAMPBUILD_BOX);
}
public object Deserialize_MSG_ZGC_OPEN_CAMPBUILD_BOX(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_OPEN_CAMPBUILD_BOX>(stream);
}

public void OnResponse_MSG_ZGC_SYNC_CAMPBATTLE(MemoryStream stream,out string msgName)
{
MSG_ZGC_SYNC_CAMPBATTLE MSG_ZGC_SYNC_CAMPBATTLE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_CAMPBATTLE>(stream);
msgName = "MSG_ZGC_SYNC_CAMPBATTLE";
Parser.Parse(MSG_ZGC_SYNC_CAMPBATTLE);
}
public object Deserialize_MSG_ZGC_SYNC_CAMPBATTLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_CAMPBATTLE>(stream);
}

public void OnResponse_MSG_ZGC_FORT_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_FORT_INFO MSG_ZGC_FORT_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FORT_INFO>(stream);
msgName = "MSG_ZGC_FORT_INFO";
Parser.Parse(MSG_ZGC_FORT_INFO);
}
public object Deserialize_MSG_ZGC_FORT_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FORT_INFO>(stream);
}

public void OnResponse_MSG_ZGC_CAMPBATTLE_RANK_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMPBATTLE_RANK_LIST MSG_ZGC_CAMPBATTLE_RANK_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBATTLE_RANK_LIST>(stream);
msgName = "MSG_ZGC_CAMPBATTLE_RANK_LIST";
Parser.Parse(MSG_ZGC_CAMPBATTLE_RANK_LIST);
}
public object Deserialize_MSG_ZGC_CAMPBATTLE_RANK_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBATTLE_RANK_LIST>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_CREATE_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_CREATE_DUNGEON MSG_ZGC_CAMP_CREATE_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_CREATE_DUNGEON>(stream);
msgName = "MSG_ZGC_CAMP_CREATE_DUNGEON";
Parser.Parse(MSG_ZGC_CAMP_CREATE_DUNGEON);
}
public object Deserialize_MSG_ZGC_CAMP_CREATE_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_CREATE_DUNGEON>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_RANK_LIST_BY_TYPE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_RANK_LIST_BY_TYPE MSG_ZGC_CAMP_RANK_LIST_BY_TYPE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_RANK_LIST_BY_TYPE>(stream);
msgName = "MSG_ZGC_CAMP_RANK_LIST_BY_TYPE";
Parser.Parse(MSG_ZGC_CAMP_RANK_LIST_BY_TYPE);
}
public object Deserialize_MSG_ZGC_CAMP_RANK_LIST_BY_TYPE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_RANK_LIST_BY_TYPE>(stream);
}

public void OnResponse_MSG_ZGC_CHECK_IN_BATTLE_RANK(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHECK_IN_BATTLE_RANK MSG_ZGC_CHECK_IN_BATTLE_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHECK_IN_BATTLE_RANK>(stream);
msgName = "MSG_ZGC_CHECK_IN_BATTLE_RANK";
Parser.Parse(MSG_ZGC_CHECK_IN_BATTLE_RANK);
}
public object Deserialize_MSG_ZGC_CHECK_IN_BATTLE_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHECK_IN_BATTLE_RANK>(stream);
}

public void OnResponse_MSG_ZGC_USE_NATURE_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_USE_NATURE_ITEM MSG_ZGC_USE_NATURE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_NATURE_ITEM>(stream);
msgName = "MSG_ZGC_USE_NATURE_ITEM";
Parser.Parse(MSG_ZGC_USE_NATURE_ITEM);
}
public object Deserialize_MSG_ZGC_USE_NATURE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_NATURE_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_CAMP_BOX_COUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMP_BOX_COUNT MSG_ZGC_CAMP_BOX_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_BOX_COUNT>(stream);
msgName = "MSG_ZGC_CAMP_BOX_COUNT";
Parser.Parse(MSG_ZGC_CAMP_BOX_COUNT);
}
public object Deserialize_MSG_ZGC_CAMP_BOX_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMP_BOX_COUNT>(stream);
}

public void OnResponse_MSG_ZGC_UPDATE_DEFENSIVE_QUEUE(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPDATE_DEFENSIVE_QUEUE MSG_ZGC_UPDATE_DEFENSIVE_QUEUE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_DEFENSIVE_QUEUE>(stream);
msgName = "MSG_ZGC_UPDATE_DEFENSIVE_QUEUE";
Parser.Parse(MSG_ZGC_UPDATE_DEFENSIVE_QUEUE);
}
public object Deserialize_MSG_ZGC_UPDATE_DEFENSIVE_QUEUE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_DEFENSIVE_QUEUE>(stream);
}

public void OnResponse_MSG_ZGC_GIVEUP_FORT(MemoryStream stream,out string msgName)
{
MSG_ZGC_GIVEUP_FORT MSG_ZGC_GIVEUP_FORT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GIVEUP_FORT>(stream);
msgName = "MSG_ZGC_GIVEUP_FORT";
Parser.Parse(MSG_ZGC_GIVEUP_FORT);
}
public object Deserialize_MSG_ZGC_GIVEUP_FORT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GIVEUP_FORT>(stream);
}

public void OnResponse_MSG_ZGC_HOLD_FORT(MemoryStream stream,out string msgName)
{
MSG_ZGC_HOLD_FORT MSG_ZGC_HOLD_FORT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HOLD_FORT>(stream);
msgName = "MSG_ZGC_HOLD_FORT";
Parser.Parse(MSG_ZGC_HOLD_FORT);
}
public object Deserialize_MSG_ZGC_HOLD_FORT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_HOLD_FORT>(stream);
}

public void OnResponse_MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST>(stream);
msgName = "MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST";
Parser.Parse(MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST);
}
public object Deserialize_MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_INFO MSG_ZGC_TOWER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_INFO>(stream);
msgName = "MSG_ZGC_TOWER_INFO";
Parser.Parse(MSG_ZGC_TOWER_INFO);
}
public object Deserialize_MSG_ZGC_TOWER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_INFO>(stream);
}

public void OnResponse_MSG_TOWER_NODE_INFO(MemoryStream stream,out string msgName)
{
MSG_TOWER_NODE_INFO MSG_TOWER_NODE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_TOWER_NODE_INFO>(stream);
msgName = "MSG_TOWER_NODE_INFO";
Parser.Parse(MSG_TOWER_NODE_INFO);
}
public object Deserialize_MSG_TOWER_NODE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_TOWER_NODE_INFO>(stream);
}

public void OnResponse_MSG_TOWER_TASK_INFO(MemoryStream stream,out string msgName)
{
MSG_TOWER_TASK_INFO MSG_TOWER_TASK_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_TOWER_TASK_INFO>(stream);
msgName = "MSG_TOWER_TASK_INFO";
Parser.Parse(MSG_TOWER_TASK_INFO);
}
public object Deserialize_MSG_TOWER_TASK_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_TOWER_TASK_INFO>(stream);
}

public void OnResponse_MSG_TOWER_TASK_ITEM_INFO(MemoryStream stream,out string msgName)
{
MSG_TOWER_TASK_ITEM_INFO MSG_TOWER_TASK_ITEM_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_TOWER_TASK_ITEM_INFO>(stream);
msgName = "MSG_TOWER_TASK_ITEM_INFO";
Parser.Parse(MSG_TOWER_TASK_ITEM_INFO);
}
public object Deserialize_MSG_TOWER_TASK_ITEM_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_TOWER_TASK_ITEM_INFO>(stream);
}

public void OnResponse_MSG_TOWER_HERO_HP(MemoryStream stream,out string msgName)
{
MSG_TOWER_HERO_HP MSG_TOWER_HERO_HP = MessagePacker.ProtobufHelper.Deserialize<MSG_TOWER_HERO_HP>(stream);
msgName = "MSG_TOWER_HERO_HP";
Parser.Parse(MSG_TOWER_HERO_HP);
}
public object Deserialize_MSG_TOWER_HERO_HP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_TOWER_HERO_HP>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_REWARD MSG_ZGC_TOWER_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_REWARD>(stream);
msgName = "MSG_ZGC_TOWER_REWARD";
Parser.Parse(MSG_ZGC_TOWER_REWARD);
}
public object Deserialize_MSG_ZGC_TOWER_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_TIME(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_TIME MSG_ZGC_TOWER_TIME = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_TIME>(stream);
msgName = "MSG_ZGC_TOWER_TIME";
Parser.Parse(MSG_ZGC_TOWER_TIME);
}
public object Deserialize_MSG_ZGC_TOWER_TIME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_TIME>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_EXECUTE_TASK(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_EXECUTE_TASK MSG_ZGC_TOWER_EXECUTE_TASK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_EXECUTE_TASK>(stream);
msgName = "MSG_ZGC_TOWER_EXECUTE_TASK";
Parser.Parse(MSG_ZGC_TOWER_EXECUTE_TASK);
}
public object Deserialize_MSG_ZGC_TOWER_EXECUTE_TASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_EXECUTE_TASK>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_SELECT_BUFF(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_SELECT_BUFF MSG_ZGC_TOWER_SELECT_BUFF = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_SELECT_BUFF>(stream);
msgName = "MSG_ZGC_TOWER_SELECT_BUFF";
Parser.Parse(MSG_ZGC_TOWER_SELECT_BUFF);
}
public object Deserialize_MSG_ZGC_TOWER_SELECT_BUFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_SELECT_BUFF>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_BUFF(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_BUFF MSG_ZGC_TOWER_BUFF = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_BUFF>(stream);
msgName = "MSG_ZGC_TOWER_BUFF";
Parser.Parse(MSG_ZGC_TOWER_BUFF);
}
public object Deserialize_MSG_ZGC_TOWER_BUFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_BUFF>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_RANDOM_BUFF(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_RANDOM_BUFF MSG_ZGC_TOWER_RANDOM_BUFF = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_RANDOM_BUFF>(stream);
msgName = "MSG_ZGC_TOWER_RANDOM_BUFF";
Parser.Parse(MSG_ZGC_TOWER_RANDOM_BUFF);
}
public object Deserialize_MSG_ZGC_TOWER_RANDOM_BUFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_RANDOM_BUFF>(stream);
}

public void OnResponse_MSG_ZGC_UPDATE_TOWER_HERO_POS(MemoryStream stream,out string msgName)
{
MSG_ZGC_UPDATE_TOWER_HERO_POS MSG_ZGC_UPDATE_TOWER_HERO_POS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_TOWER_HERO_POS>(stream);
msgName = "MSG_ZGC_UPDATE_TOWER_HERO_POS";
Parser.Parse(MSG_ZGC_UPDATE_TOWER_HERO_POS);
}
public object Deserialize_MSG_ZGC_UPDATE_TOWER_HERO_POS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_UPDATE_TOWER_HERO_POS>(stream);
}

public void OnResponse_MSG_ZGC_INIT_TOWER_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_INIT_TOWER_HERO_INFO MSG_ZGC_INIT_TOWER_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INIT_TOWER_HERO_INFO>(stream);
msgName = "MSG_ZGC_INIT_TOWER_HERO_INFO";
Parser.Parse(MSG_ZGC_INIT_TOWER_HERO_INFO);
}
public object Deserialize_MSG_ZGC_INIT_TOWER_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_INIT_TOWER_HERO_INFO>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_HERO_ENERGY(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_HERO_ENERGY MSG_ZGC_TOWER_HERO_ENERGY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_HERO_ENERGY>(stream);
msgName = "MSG_ZGC_TOWER_HERO_ENERGY";
Parser.Parse(MSG_ZGC_TOWER_HERO_ENERGY);
}
public object Deserialize_MSG_ZGC_TOWER_HERO_ENERGY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_HERO_ENERGY>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_HERO_REVIVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_HERO_REVIVE MSG_ZGC_TOWER_HERO_REVIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_HERO_REVIVE>(stream);
msgName = "MSG_ZGC_TOWER_HERO_REVIVE";
Parser.Parse(MSG_ZGC_TOWER_HERO_REVIVE);
}
public object Deserialize_MSG_ZGC_TOWER_HERO_REVIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_HERO_REVIVE>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_DUNGOEN_GROWTH(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_DUNGOEN_GROWTH MSG_ZGC_TOWER_DUNGOEN_GROWTH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_DUNGOEN_GROWTH>(stream);
msgName = "MSG_ZGC_TOWER_DUNGOEN_GROWTH";
Parser.Parse(MSG_ZGC_TOWER_DUNGOEN_GROWTH);
}
public object Deserialize_MSG_ZGC_TOWER_DUNGOEN_GROWTH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_DUNGOEN_GROWTH>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH>(stream);
msgName = "MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH";
Parser.Parse(MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH);
}
public object Deserialize_MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH>(stream);
}

public void OnResponse_MSG_ZGC_TOWER_SHOP_ITEM(MemoryStream stream,out string msgName)
{
MSG_ZGC_TOWER_SHOP_ITEM MSG_ZGC_TOWER_SHOP_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_SHOP_ITEM>(stream);
msgName = "MSG_ZGC_TOWER_SHOP_ITEM";
Parser.Parse(MSG_ZGC_TOWER_SHOP_ITEM);
}
public object Deserialize_MSG_ZGC_TOWER_SHOP_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TOWER_SHOP_ITEM>(stream);
}

public void OnResponse_MSG_ZGC_RANK_LIST_BY_TYPE(MemoryStream stream,out string msgName)
{
MSG_ZGC_RANK_LIST_BY_TYPE MSG_ZGC_RANK_LIST_BY_TYPE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANK_LIST_BY_TYPE>(stream);
msgName = "MSG_ZGC_RANK_LIST_BY_TYPE";
Parser.Parse(MSG_ZGC_RANK_LIST_BY_TYPE);
}
public object Deserialize_MSG_ZGC_RANK_LIST_BY_TYPE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANK_LIST_BY_TYPE>(stream);
}

public void OnResponse_MSG_ZGC_NEW_RANK_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_NEW_RANK_REWARD MSG_ZGC_NEW_RANK_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_RANK_REWARD>(stream);
msgName = "MSG_ZGC_NEW_RANK_REWARD";
Parser.Parse(MSG_ZGC_NEW_RANK_REWARD);
}
public object Deserialize_MSG_ZGC_NEW_RANK_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_NEW_RANK_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_RANK_REWARD_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_RANK_REWARD_LIST MSG_ZGC_RANK_REWARD_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANK_REWARD_LIST>(stream);
msgName = "MSG_ZGC_RANK_REWARD_LIST";
Parser.Parse(MSG_ZGC_RANK_REWARD_LIST);
}
public object Deserialize_MSG_ZGC_RANK_REWARD_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANK_REWARD_LIST>(stream);
}

public void OnResponse_MSG_ZGC_GET_RANK_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_RANK_REWARD MSG_ZGC_GET_RANK_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_RANK_REWARD>(stream);
msgName = "MSG_ZGC_GET_RANK_REWARD";
Parser.Parse(MSG_ZGC_GET_RANK_REWARD);
}
public object Deserialize_MSG_ZGC_GET_RANK_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_RANK_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_RANK_REWARD_PAGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_RANK_REWARD_PAGE MSG_ZGC_RANK_REWARD_PAGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANK_REWARD_PAGE>(stream);
msgName = "MSG_ZGC_RANK_REWARD_PAGE";
Parser.Parse(MSG_ZGC_RANK_REWARD_PAGE);
}
public object Deserialize_MSG_ZGC_RANK_REWARD_PAGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANK_REWARD_PAGE>(stream);
}

public void OnResponse_MSG_ZGC_TRANSFER_ENTER_MAP(MemoryStream stream,out string msgName)
{
MSG_ZGC_TRANSFER_ENTER_MAP MSG_ZGC_TRANSFER_ENTER_MAP = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TRANSFER_ENTER_MAP>(stream);
msgName = "MSG_ZGC_TRANSFER_ENTER_MAP";
Parser.Parse(MSG_ZGC_TRANSFER_ENTER_MAP);
}
public object Deserialize_MSG_ZGC_TRANSFER_ENTER_MAP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TRANSFER_ENTER_MAP>(stream);
}

public void OnResponse_MSG_ZGC_AUTOPATHFINDING(MemoryStream stream,out string msgName)
{
MSG_ZGC_AUTOPATHFINDING MSG_ZGC_AUTOPATHFINDING = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_AUTOPATHFINDING>(stream);
msgName = "MSG_ZGC_AUTOPATHFINDING";
Parser.Parse(MSG_ZGC_AUTOPATHFINDING);
}
public object Deserialize_MSG_ZGC_AUTOPATHFINDING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_AUTOPATHFINDING>(stream);
}

public void OnResponse_MSG_ZGC_ONHOOK_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_ONHOOK_INFO MSG_ZGC_ONHOOK_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONHOOK_INFO>(stream);
msgName = "MSG_ZGC_ONHOOK_INFO";
Parser.Parse(MSG_ZGC_ONHOOK_INFO);
}
public object Deserialize_MSG_ZGC_ONHOOK_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONHOOK_INFO>(stream);
}

public void OnResponse_MSG_ZGC_ONHOOK_GET_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_ONHOOK_GET_REWARD MSG_ZGC_ONHOOK_GET_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONHOOK_GET_REWARD>(stream);
msgName = "MSG_ZGC_ONHOOK_GET_REWARD";
Parser.Parse(MSG_ZGC_ONHOOK_GET_REWARD);
}
public object Deserialize_MSG_ZGC_ONHOOK_GET_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONHOOK_GET_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_PUSHFIGURE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_PUSHFIGURE_INFO MSG_ZGC_PUSHFIGURE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PUSHFIGURE_INFO>(stream);
msgName = "MSG_ZGC_PUSHFIGURE_INFO";
Parser.Parse(MSG_ZGC_PUSHFIGURE_INFO);
}
public object Deserialize_MSG_ZGC_PUSHFIGURE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PUSHFIGURE_INFO>(stream);
}

public void OnResponse_MSG_ZGC_PUSHFIGURE_FINISHTASK(MemoryStream stream,out string msgName)
{
MSG_ZGC_PUSHFIGURE_FINISHTASK MSG_ZGC_PUSHFIGURE_FINISHTASK = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PUSHFIGURE_FINISHTASK>(stream);
msgName = "MSG_ZGC_PUSHFIGURE_FINISHTASK";
Parser.Parse(MSG_ZGC_PUSHFIGURE_FINISHTASK);
}
public object Deserialize_MSG_ZGC_PUSHFIGURE_FINISHTASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_PUSHFIGURE_FINISHTASK>(stream);
}

public void OnResponse_MSG_ZGC_OPEN_RESONANCE_GRID(MemoryStream stream,out string msgName)
{
MSG_ZGC_OPEN_RESONANCE_GRID MSG_ZGC_OPEN_RESONANCE_GRID = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_OPEN_RESONANCE_GRID>(stream);
msgName = "MSG_ZGC_OPEN_RESONANCE_GRID";
Parser.Parse(MSG_ZGC_OPEN_RESONANCE_GRID);
}
public object Deserialize_MSG_ZGC_OPEN_RESONANCE_GRID(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_OPEN_RESONANCE_GRID>(stream);
}

public void OnResponse_MSG_ZGC_ADD_RESONANCE(MemoryStream stream,out string msgName)
{
MSG_ZGC_ADD_RESONANCE MSG_ZGC_ADD_RESONANCE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ADD_RESONANCE>(stream);
msgName = "MSG_ZGC_ADD_RESONANCE";
Parser.Parse(MSG_ZGC_ADD_RESONANCE);
}
public object Deserialize_MSG_ZGC_ADD_RESONANCE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ADD_RESONANCE>(stream);
}

public void OnResponse_MSG_ZGC_SUB_RESONANCE(MemoryStream stream,out string msgName)
{
MSG_ZGC_SUB_RESONANCE MSG_ZGC_SUB_RESONANCE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SUB_RESONANCE>(stream);
msgName = "MSG_ZGC_SUB_RESONANCE";
Parser.Parse(MSG_ZGC_SUB_RESONANCE);
}
public object Deserialize_MSG_ZGC_SUB_RESONANCE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SUB_RESONANCE>(stream);
}

public void OnResponse_MSG_ZGC_RESONANCE_GRID_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_RESONANCE_GRID_INFO MSG_ZGC_RESONANCE_GRID_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESONANCE_GRID_INFO>(stream);
msgName = "MSG_ZGC_RESONANCE_GRID_INFO";
Parser.Parse(MSG_ZGC_RESONANCE_GRID_INFO);
}
public object Deserialize_MSG_ZGC_RESONANCE_GRID_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESONANCE_GRID_INFO>(stream);
}

public void OnResponse_MSG_ZGC_RESONANCE_LEVEL(MemoryStream stream,out string msgName)
{
MSG_ZGC_RESONANCE_LEVEL MSG_ZGC_RESONANCE_LEVEL = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESONANCE_LEVEL>(stream);
msgName = "MSG_ZGC_RESONANCE_LEVEL";
Parser.Parse(MSG_ZGC_RESONANCE_LEVEL);
}
public object Deserialize_MSG_ZGC_RESONANCE_LEVEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESONANCE_LEVEL>(stream);
}

public void OnResponse_MSG_ZGC_GIFT_CODE_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GIFT_CODE_REWARD MSG_ZGC_GIFT_CODE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GIFT_CODE_REWARD>(stream);
msgName = "MSG_ZGC_GIFT_CODE_REWARD";
Parser.Parse(MSG_ZGC_GIFT_CODE_REWARD);
}
public object Deserialize_MSG_ZGC_GIFT_CODE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GIFT_CODE_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_CHECK_CODE_UNIQUE(MemoryStream stream,out string msgName)
{
MSG_ZGC_CHECK_CODE_UNIQUE MSG_ZGC_CHECK_CODE_UNIQUE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHECK_CODE_UNIQUE>(stream);
msgName = "MSG_ZGC_CHECK_CODE_UNIQUE";
Parser.Parse(MSG_ZGC_CHECK_CODE_UNIQUE);
}
public object Deserialize_MSG_ZGC_CHECK_CODE_UNIQUE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CHECK_CODE_UNIQUE>(stream);
}

public void OnResponse_MSG_ZGC_GIFT_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_GIFT_INFO MSG_ZGC_GIFT_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GIFT_INFO>(stream);
msgName = "MSG_ZGC_GIFT_INFO";
Parser.Parse(MSG_ZGC_GIFT_INFO);
}
public object Deserialize_MSG_ZGC_GIFT_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GIFT_INFO>(stream);
}

public void OnResponse_MSG_ZGC_RECHARGE_GIFT(MemoryStream stream,out string msgName)
{
MSG_ZGC_RECHARGE_GIFT MSG_ZGC_RECHARGE_GIFT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_GIFT>(stream);
msgName = "MSG_ZGC_RECHARGE_GIFT";
Parser.Parse(MSG_ZGC_RECHARGE_GIFT);
}
public object Deserialize_MSG_ZGC_RECHARGE_GIFT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECHARGE_GIFT>(stream);
}

public void OnResponse_MSG_ZGC_REFRESH_GIFT(MemoryStream stream,out string msgName)
{
MSG_ZGC_REFRESH_GIFT MSG_ZGC_REFRESH_GIFT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REFRESH_GIFT>(stream);
msgName = "MSG_ZGC_REFRESH_GIFT";
Parser.Parse(MSG_ZGC_REFRESH_GIFT);
}
public object Deserialize_MSG_ZGC_REFRESH_GIFT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_REFRESH_GIFT>(stream);
}

public void OnResponse_MSG_ZGC_TEST_RECHARGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_TEST_RECHARGE MSG_ZGC_TEST_RECHARGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEST_RECHARGE>(stream);
msgName = "MSG_ZGC_TEST_RECHARGE";
Parser.Parse(MSG_ZGC_TEST_RECHARGE);
}
public object Deserialize_MSG_ZGC_TEST_RECHARGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TEST_RECHARGE>(stream);
}

public void OnResponse_MSG_ZGC_RECEIVE_RECHARGE_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_RECEIVE_RECHARGE_REWARD MSG_ZGC_RECEIVE_RECHARGE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECEIVE_RECHARGE_REWARD>(stream);
msgName = "MSG_ZGC_RECEIVE_RECHARGE_REWARD";
Parser.Parse(MSG_ZGC_RECEIVE_RECHARGE_REWARD);
}
public object Deserialize_MSG_ZGC_RECEIVE_RECHARGE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RECEIVE_RECHARGE_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_GIFT_OPEN(MemoryStream stream,out string msgName)
{
MSG_ZGC_GIFT_OPEN MSG_ZGC_GIFT_OPEN = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GIFT_OPEN>(stream);
msgName = "MSG_ZGC_GIFT_OPEN";
Parser.Parse(MSG_ZGC_GIFT_OPEN);
}
public object Deserialize_MSG_ZGC_GIFT_OPEN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GIFT_OPEN>(stream);
}

public void OnResponse_MSG_ZGC_LIMIT_TIME_GIFTS(MemoryStream stream,out string msgName)
{
MSG_ZGC_LIMIT_TIME_GIFTS MSG_ZGC_LIMIT_TIME_GIFTS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LIMIT_TIME_GIFTS>(stream);
msgName = "MSG_ZGC_LIMIT_TIME_GIFTS";
Parser.Parse(MSG_ZGC_LIMIT_TIME_GIFTS);
}
public object Deserialize_MSG_ZGC_LIMIT_TIME_GIFTS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LIMIT_TIME_GIFTS>(stream);
}

public void OnResponse_MSG_ZGC_USE_RECHARGE_TOKEN(MemoryStream stream,out string msgName)
{
MSG_ZGC_USE_RECHARGE_TOKEN MSG_ZGC_USE_RECHARGE_TOKEN = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_RECHARGE_TOKEN>(stream);
msgName = "MSG_ZGC_USE_RECHARGE_TOKEN";
Parser.Parse(MSG_ZGC_USE_RECHARGE_TOKEN);
}
public object Deserialize_MSG_ZGC_USE_RECHARGE_TOKEN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_USE_RECHARGE_TOKEN>(stream);
}

public void OnResponse_MSG_ZGC_RESET_DOUBLE_FLAG(MemoryStream stream,out string msgName)
{
MSG_ZGC_RESET_DOUBLE_FLAG MSG_ZGC_RESET_DOUBLE_FLAG = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESET_DOUBLE_FLAG>(stream);
msgName = "MSG_ZGC_RESET_DOUBLE_FLAG";
Parser.Parse(MSG_ZGC_RESET_DOUBLE_FLAG);
}
public object Deserialize_MSG_ZGC_RESET_DOUBLE_FLAG(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESET_DOUBLE_FLAG>(stream);
}

public void OnResponse_MSG_ZGC_RESET_RECHARGE_DISCOUNT(MemoryStream stream,out string msgName)
{
MSG_ZGC_RESET_RECHARGE_DISCOUNT MSG_ZGC_RESET_RECHARGE_DISCOUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESET_RECHARGE_DISCOUNT>(stream);
msgName = "MSG_ZGC_RESET_RECHARGE_DISCOUNT";
Parser.Parse(MSG_ZGC_RESET_RECHARGE_DISCOUNT);
}
public object Deserialize_MSG_ZGC_RESET_RECHARGE_DISCOUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RESET_RECHARGE_DISCOUNT>(stream);
}

public void OnResponse_MSG_ZGC_BROTHERS_INVITE(MemoryStream stream,out string msgName)
{
MSG_ZGC_BROTHERS_INVITE MSG_ZGC_BROTHERS_INVITE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BROTHERS_INVITE>(stream);
msgName = "MSG_ZGC_BROTHERS_INVITE";
Parser.Parse(MSG_ZGC_BROTHERS_INVITE);
}
public object Deserialize_MSG_ZGC_BROTHERS_INVITE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BROTHERS_INVITE>(stream);
}

public void OnResponse_MSG_ZGC_BROTHERS_RESPONSE(MemoryStream stream,out string msgName)
{
MSG_ZGC_BROTHERS_RESPONSE MSG_ZGC_BROTHERS_RESPONSE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BROTHERS_RESPONSE>(stream);
msgName = "MSG_ZGC_BROTHERS_RESPONSE";
Parser.Parse(MSG_ZGC_BROTHERS_RESPONSE);
}
public object Deserialize_MSG_ZGC_BROTHERS_RESPONSE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BROTHERS_RESPONSE>(stream);
}

public void OnResponse_MSG_ZGC_SYNC_BROTHERS_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_SYNC_BROTHERS_LIST MSG_ZGC_SYNC_BROTHERS_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_BROTHERS_LIST>(stream);
msgName = "MSG_ZGC_SYNC_BROTHERS_LIST";
Parser.Parse(MSG_ZGC_SYNC_BROTHERS_LIST);
}
public object Deserialize_MSG_ZGC_SYNC_BROTHERS_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_BROTHERS_LIST>(stream);
}

public void OnResponse_MSG_ZGC_SYNC_BROTHERS_INVITER_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_SYNC_BROTHERS_INVITER_LIST MSG_ZGC_SYNC_BROTHERS_INVITER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_BROTHERS_INVITER_LIST>(stream);
msgName = "MSG_ZGC_SYNC_BROTHERS_INVITER_LIST";
Parser.Parse(MSG_ZGC_SYNC_BROTHERS_INVITER_LIST);
}
public object Deserialize_MSG_ZGC_SYNC_BROTHERS_INVITER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_BROTHERS_INVITER_LIST>(stream);
}

public void OnResponse_MSG_ZGC_BROTHERS_REMOVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_BROTHERS_REMOVE MSG_ZGC_BROTHERS_REMOVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BROTHERS_REMOVE>(stream);
msgName = "MSG_ZGC_BROTHERS_REMOVE";
Parser.Parse(MSG_ZGC_BROTHERS_REMOVE);
}
public object Deserialize_MSG_ZGC_BROTHERS_REMOVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BROTHERS_REMOVE>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_INVITE(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_INVITE MSG_ZGC_FRIEND_INVITE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_INVITE>(stream);
msgName = "MSG_ZGC_FRIEND_INVITE";
Parser.Parse(MSG_ZGC_FRIEND_INVITE);
}
public object Deserialize_MSG_ZGC_FRIEND_INVITE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_INVITE>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_RESPONSE(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_RESPONSE MSG_ZGC_FRIEND_RESPONSE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_RESPONSE>(stream);
msgName = "MSG_ZGC_FRIEND_RESPONSE";
Parser.Parse(MSG_ZGC_FRIEND_RESPONSE);
}
public object Deserialize_MSG_ZGC_FRIEND_RESPONSE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_RESPONSE>(stream);
}

public void OnResponse_MSG_ZGC_SYNC_FRIEND_INVITER_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_SYNC_FRIEND_INVITER_LIST MSG_ZGC_SYNC_FRIEND_INVITER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_FRIEND_INVITER_LIST>(stream);
msgName = "MSG_ZGC_SYNC_FRIEND_INVITER_LIST";
Parser.Parse(MSG_ZGC_SYNC_FRIEND_INVITER_LIST);
}
public object Deserialize_MSG_ZGC_SYNC_FRIEND_INVITER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SYNC_FRIEND_INVITER_LIST>(stream);
}

public void OnResponse_MSG_ZGC_FRIEND_REMOVE(MemoryStream stream,out string msgName)
{
MSG_ZGC_FRIEND_REMOVE MSG_ZGC_FRIEND_REMOVE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_REMOVE>(stream);
msgName = "MSG_ZGC_FRIEND_REMOVE";
Parser.Parse(MSG_ZGC_FRIEND_REMOVE);
}
public object Deserialize_MSG_ZGC_FRIEND_REMOVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_FRIEND_REMOVE>(stream);
}

public void OnResponse_MSG_ZGC_ONEKEY_IGNORE_INVITER(MemoryStream stream,out string msgName)
{
MSG_ZGC_ONEKEY_IGNORE_INVITER MSG_ZGC_ONEKEY_IGNORE_INVITER = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONEKEY_IGNORE_INVITER>(stream);
msgName = "MSG_ZGC_ONEKEY_IGNORE_INVITER";
Parser.Parse(MSG_ZGC_ONEKEY_IGNORE_INVITER);
}
public object Deserialize_MSG_ZGC_ONEKEY_IGNORE_INVITER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_ONEKEY_IGNORE_INVITER>(stream);
}

public void OnResponse_MSG_ZGC_SHOVEL_GAME_REWARDS(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOVEL_GAME_REWARDS MSG_ZGC_SHOVEL_GAME_REWARDS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOVEL_GAME_REWARDS>(stream);
msgName = "MSG_ZGC_SHOVEL_GAME_REWARDS";
Parser.Parse(MSG_ZGC_SHOVEL_GAME_REWARDS);
}
public object Deserialize_MSG_ZGC_SHOVEL_GAME_REWARDS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOVEL_GAME_REWARDS>(stream);
}

public void OnResponse_MSG_ZGC_LIGHT_TREASURE_PUZZLE(MemoryStream stream,out string msgName)
{
MSG_ZGC_LIGHT_TREASURE_PUZZLE MSG_ZGC_LIGHT_TREASURE_PUZZLE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LIGHT_TREASURE_PUZZLE>(stream);
msgName = "MSG_ZGC_LIGHT_TREASURE_PUZZLE";
Parser.Parse(MSG_ZGC_LIGHT_TREASURE_PUZZLE);
}
public object Deserialize_MSG_ZGC_LIGHT_TREASURE_PUZZLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_LIGHT_TREASURE_PUZZLE>(stream);
}

public void OnResponse_MSG_ZGC_RANDOM_PUZZLE(MemoryStream stream,out string msgName)
{
MSG_ZGC_RANDOM_PUZZLE MSG_ZGC_RANDOM_PUZZLE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANDOM_PUZZLE>(stream);
msgName = "MSG_ZGC_RANDOM_PUZZLE";
Parser.Parse(MSG_ZGC_RANDOM_PUZZLE);
}
public object Deserialize_MSG_ZGC_RANDOM_PUZZLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_RANDOM_PUZZLE>(stream);
}

public void OnResponse_MSG_ZGC_TREASURE_PUZZLE_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_TREASURE_PUZZLE_REWARD MSG_ZGC_TREASURE_PUZZLE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TREASURE_PUZZLE_REWARD>(stream);
msgName = "MSG_ZGC_TREASURE_PUZZLE_REWARD";
Parser.Parse(MSG_ZGC_TREASURE_PUZZLE_REWARD);
}
public object Deserialize_MSG_ZGC_TREASURE_PUZZLE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_TREASURE_PUZZLE_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_SHOVEL_TREASURE_FLY(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOVEL_TREASURE_FLY MSG_ZGC_SHOVEL_TREASURE_FLY = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOVEL_TREASURE_FLY>(stream);
msgName = "MSG_ZGC_SHOVEL_TREASURE_FLY";
Parser.Parse(MSG_ZGC_SHOVEL_TREASURE_FLY);
}
public object Deserialize_MSG_ZGC_SHOVEL_TREASURE_FLY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOVEL_TREASURE_FLY>(stream);
}

public void OnResponse_MSG_ZGC_SHOVEL_GAME_START(MemoryStream stream,out string msgName)
{
MSG_ZGC_SHOVEL_GAME_START MSG_ZGC_SHOVEL_GAME_START = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOVEL_GAME_START>(stream);
msgName = "MSG_ZGC_SHOVEL_GAME_START";
Parser.Parse(MSG_ZGC_SHOVEL_GAME_START);
}
public object Deserialize_MSG_ZGC_SHOVEL_GAME_START(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_SHOVEL_GAME_START>(stream);
}

public void OnResponse_MSG_ZGC_CONTRIBUTION_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_CONTRIBUTION_INFO MSG_ZGC_CONTRIBUTION_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CONTRIBUTION_INFO>(stream);
msgName = "MSG_ZGC_CONTRIBUTION_INFO";
Parser.Parse(MSG_ZGC_CONTRIBUTION_INFO);
}
public object Deserialize_MSG_ZGC_CONTRIBUTION_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_CONTRIBUTION_INFO>(stream);
}

public void OnResponse_MSG_ZGC_GET_CONTRIBUTION_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_CONTRIBUTION_REWARD MSG_ZGC_GET_CONTRIBUTION_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CONTRIBUTION_REWARD>(stream);
msgName = "MSG_ZGC_GET_CONTRIBUTION_REWARD";
Parser.Parse(MSG_ZGC_GET_CONTRIBUTION_REWARD);
}
public object Deserialize_MSG_ZGC_GET_CONTRIBUTION_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_CONTRIBUTION_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_THEME_PASS_LIST(MemoryStream stream,out string msgName)
{
MSG_ZGC_THEME_PASS_LIST MSG_ZGC_THEME_PASS_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THEME_PASS_LIST>(stream);
msgName = "MSG_ZGC_THEME_PASS_LIST";
Parser.Parse(MSG_ZGC_THEME_PASS_LIST);
}
public object Deserialize_MSG_ZGC_THEME_PASS_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THEME_PASS_LIST>(stream);
}

public void OnResponse_MSG_ZGC_GET_THEMEPASS_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_THEMEPASS_REWARD MSG_ZGC_GET_THEMEPASS_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_THEMEPASS_REWARD>(stream);
msgName = "MSG_ZGC_GET_THEMEPASS_REWARD";
Parser.Parse(MSG_ZGC_GET_THEMEPASS_REWARD);
}
public object Deserialize_MSG_ZGC_GET_THEMEPASS_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_THEMEPASS_REWARD>(stream);
}

public void OnResponse_MSG_ZGC_BUY_THEMEPASS_RESULT(MemoryStream stream,out string msgName)
{
MSG_ZGC_BUY_THEMEPASS_RESULT MSG_ZGC_BUY_THEMEPASS_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_THEMEPASS_RESULT>(stream);
msgName = "MSG_ZGC_BUY_THEMEPASS_RESULT";
Parser.Parse(MSG_ZGC_BUY_THEMEPASS_RESULT);
}
public object Deserialize_MSG_ZGC_BUY_THEMEPASS_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BUY_THEMEPASS_RESULT>(stream);
}

public void OnResponse_MSG_ZGC_THEMEPASS_EXP_CHANGE(MemoryStream stream,out string msgName)
{
MSG_ZGC_THEMEPASS_EXP_CHANGE MSG_ZGC_THEMEPASS_EXP_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THEMEPASS_EXP_CHANGE>(stream);
msgName = "MSG_ZGC_THEMEPASS_EXP_CHANGE";
Parser.Parse(MSG_ZGC_THEMEPASS_EXP_CHANGE);
}
public object Deserialize_MSG_ZGC_THEMEPASS_EXP_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THEMEPASS_EXP_CHANGE>(stream);
}

public void OnResponse_MSG_ZGC_VIDEO_BTTLE_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_VIDEO_BTTLE_INFO MSG_ZGC_VIDEO_BTTLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_VIDEO_BTTLE_INFO>(stream);
msgName = "MSG_ZGC_VIDEO_BTTLE_INFO";
Parser.Parse(MSG_ZGC_VIDEO_BTTLE_INFO);
}
public object Deserialize_MSG_ZGC_VIDEO_BTTLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_VIDEO_BTTLE_INFO>(stream);
}

public void OnResponse_MSG_ZGC_VIDEO_SHOW_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_VIDEO_SHOW_INFO MSG_ZGC_VIDEO_SHOW_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_VIDEO_SHOW_INFO>(stream);
msgName = "MSG_ZGC_VIDEO_SHOW_INFO";
Parser.Parse(MSG_ZGC_VIDEO_SHOW_INFO);
}
public object Deserialize_MSG_ZGC_VIDEO_SHOW_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_VIDEO_SHOW_INFO>(stream);
}

public void OnResponse_MSG_ZGC_BATTLE_FPS(MemoryStream stream,out string msgName)
{
MSG_ZGC_BATTLE_FPS MSG_ZGC_BATTLE_FPS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_FPS>(stream);
msgName = "MSG_ZGC_BATTLE_FPS";
Parser.Parse(MSG_ZGC_BATTLE_FPS);
}
public object Deserialize_MSG_ZGC_BATTLE_FPS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_FPS>(stream);
}

public void OnResponse_MSG_ZGC_BATTLE_RESULT_FPS(MemoryStream stream,out string msgName)
{
MSG_ZGC_BATTLE_RESULT_FPS MSG_ZGC_BATTLE_RESULT_FPS = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_RESULT_FPS>(stream);
msgName = "MSG_ZGC_BATTLE_RESULT_FPS";
Parser.Parse(MSG_ZGC_BATTLE_RESULT_FPS);
}
public object Deserialize_MSG_ZGC_BATTLE_RESULT_FPS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_BATTLE_RESULT_FPS>(stream);
}

public void OnResponse_MSG_ZGC_VIDEO_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_VIDEO_INFO MSG_ZGC_VIDEO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_VIDEO_INFO>(stream);
msgName = "MSG_ZGC_VIDEO_INFO";
Parser.Parse(MSG_ZGC_VIDEO_INFO);
}
public object Deserialize_MSG_ZGC_VIDEO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_VIDEO_INFO>(stream);
}

public void OnResponse_MSG_ZGC_THEME_BOSS_INFO(MemoryStream stream,out string msgName)
{
MSG_ZGC_THEME_BOSS_INFO MSG_ZGC_THEME_BOSS_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THEME_BOSS_INFO>(stream);
msgName = "MSG_ZGC_THEME_BOSS_INFO";
Parser.Parse(MSG_ZGC_THEME_BOSS_INFO);
}
public object Deserialize_MSG_ZGC_THEME_BOSS_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THEME_BOSS_INFO>(stream);
}

public void OnResponse_MSG_ZGC_THEMEBOSS_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_ZGC_THEMEBOSS_DUNGEON MSG_ZGC_THEMEBOSS_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THEMEBOSS_DUNGEON>(stream);
msgName = "MSG_ZGC_THEMEBOSS_DUNGEON";
Parser.Parse(MSG_ZGC_THEMEBOSS_DUNGEON);
}
public object Deserialize_MSG_ZGC_THEMEBOSS_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_THEMEBOSS_DUNGEON>(stream);
}

public void OnResponse_MSG_ZGC_GET_THEMEBOSS_REWARD(MemoryStream stream,out string msgName)
{
MSG_ZGC_GET_THEMEBOSS_REWARD MSG_ZGC_GET_THEMEBOSS_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_THEMEBOSS_REWARD>(stream);
msgName = "MSG_ZGC_GET_THEMEBOSS_REWARD";
Parser.Parse(MSG_ZGC_GET_THEMEBOSS_REWARD);
}
public object Deserialize_MSG_ZGC_GET_THEMEBOSS_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_ZGC_GET_THEMEBOSS_REWARD>(stream);
}

MSG_CG_CHARACTER_LIST msg_MSG_CG_CHARACTER_LIST;

public object Init_MSG_CG_CHARACTER_LIST()
{
msg_MSG_CG_CHARACTER_LIST = new MSG_CG_CHARACTER_LIST();
return msg_MSG_CG_CHARACTER_LIST;
}
public object Get_MSG_CG_CHARACTER_LIST()
{
return msg_MSG_CG_CHARACTER_LIST;
}
public object New_MSG_CG_CHARACTER_LIST()
{
return msg_MSG_CG_CHARACTER_LIST;
}
public void OnResponse_MSG_CG_CHARACTER_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_CHARACTER_LIST MSG_CG_CHARACTER_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHARACTER_LIST>(stream);
msgName = "MSG_CG_CHARACTER_LIST";
Parser.Parse(MSG_CG_CHARACTER_LIST);
}
public object Deserialize_MSG_CG_CHARACTER_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHARACTER_LIST>(stream);
}

MSG_CG_CREATE_CHARACTER msg_MSG_CG_CREATE_CHARACTER;

public object Init_MSG_CG_CREATE_CHARACTER()
{
msg_MSG_CG_CREATE_CHARACTER = new MSG_CG_CREATE_CHARACTER();
return msg_MSG_CG_CREATE_CHARACTER;
}
public object Get_MSG_CG_CREATE_CHARACTER()
{
return msg_MSG_CG_CREATE_CHARACTER;
}
public object New_MSG_CG_CREATE_CHARACTER()
{
return msg_MSG_CG_CREATE_CHARACTER;
}
public void OnResponse_MSG_CG_CREATE_CHARACTER(MemoryStream stream,out string msgName)
{
MSG_CG_CREATE_CHARACTER MSG_CG_CREATE_CHARACTER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CREATE_CHARACTER>(stream);
msgName = "MSG_CG_CREATE_CHARACTER";
Parser.Parse(MSG_CG_CREATE_CHARACTER);
}
public object Deserialize_MSG_CG_CREATE_CHARACTER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CREATE_CHARACTER>(stream);
}

MSG_CG_TO_ZONE msg_MSG_CG_TO_ZONE;

public object Init_MSG_CG_TO_ZONE()
{
msg_MSG_CG_TO_ZONE = new MSG_CG_TO_ZONE();
return msg_MSG_CG_TO_ZONE;
}
public object Get_MSG_CG_TO_ZONE()
{
return msg_MSG_CG_TO_ZONE;
}
public object New_MSG_CG_TO_ZONE()
{
return msg_MSG_CG_TO_ZONE;
}
public void OnResponse_MSG_CG_TO_ZONE(MemoryStream stream,out string msgName)
{
MSG_CG_TO_ZONE MSG_CG_TO_ZONE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TO_ZONE>(stream);
msgName = "MSG_CG_TO_ZONE";
Parser.Parse(MSG_CG_TO_ZONE);
}
public object Deserialize_MSG_CG_TO_ZONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TO_ZONE>(stream);
}

MSG_CG_MAP_LOADING_DONE msg_MSG_CG_MAP_LOADING_DONE;

public object Init_MSG_CG_MAP_LOADING_DONE()
{
msg_MSG_CG_MAP_LOADING_DONE = new MSG_CG_MAP_LOADING_DONE();
return msg_MSG_CG_MAP_LOADING_DONE;
}
public object Get_MSG_CG_MAP_LOADING_DONE()
{
return msg_MSG_CG_MAP_LOADING_DONE;
}
public object New_MSG_CG_MAP_LOADING_DONE()
{
return msg_MSG_CG_MAP_LOADING_DONE;
}
public void OnResponse_MSG_CG_MAP_LOADING_DONE(MemoryStream stream,out string msgName)
{
MSG_CG_MAP_LOADING_DONE MSG_CG_MAP_LOADING_DONE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_MAP_LOADING_DONE>(stream);
msgName = "MSG_CG_MAP_LOADING_DONE";
Parser.Parse(MSG_CG_MAP_LOADING_DONE);
}
public object Deserialize_MSG_CG_MAP_LOADING_DONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_MAP_LOADING_DONE>(stream);
}

MSG_CG_HEARTBEAT msg_MSG_CG_HEARTBEAT;

public object Init_MSG_CG_HEARTBEAT()
{
msg_MSG_CG_HEARTBEAT = new MSG_CG_HEARTBEAT();
return msg_MSG_CG_HEARTBEAT;
}
public object Get_MSG_CG_HEARTBEAT()
{
return msg_MSG_CG_HEARTBEAT;
}
public object New_MSG_CG_HEARTBEAT()
{
return msg_MSG_CG_HEARTBEAT;
}
public void OnResponse_MSG_CG_HEARTBEAT(MemoryStream stream,out string msgName)
{
MSG_CG_HEARTBEAT MSG_CG_HEARTBEAT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HEARTBEAT>(stream);
msgName = "MSG_CG_HEARTBEAT";
Parser.Parse(MSG_CG_HEARTBEAT);
}
public object Deserialize_MSG_CG_HEARTBEAT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HEARTBEAT>(stream);
}

MSG_CG_SHIP_STEP msg_MSG_CG_SHIP_STEP;

public object Init_MSG_CG_SHIP_STEP()
{
msg_MSG_CG_SHIP_STEP = new MSG_CG_SHIP_STEP();
return msg_MSG_CG_SHIP_STEP;
}
public object Get_MSG_CG_SHIP_STEP()
{
return msg_MSG_CG_SHIP_STEP;
}
public object New_MSG_CG_SHIP_STEP()
{
return msg_MSG_CG_SHIP_STEP;
}
public void OnResponse_MSG_CG_SHIP_STEP(MemoryStream stream,out string msgName)
{
MSG_CG_SHIP_STEP MSG_CG_SHIP_STEP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHIP_STEP>(stream);
msgName = "MSG_CG_SHIP_STEP";
Parser.Parse(MSG_CG_SHIP_STEP);
}
public object Deserialize_MSG_CG_SHIP_STEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHIP_STEP>(stream);
}

MSG_CG_CHARACTER_MOVE msg_MSG_CG_CHARACTER_MOVE;

public object Init_MSG_CG_CHARACTER_MOVE()
{
msg_MSG_CG_CHARACTER_MOVE = new MSG_CG_CHARACTER_MOVE();
return msg_MSG_CG_CHARACTER_MOVE;
}
public object Get_MSG_CG_CHARACTER_MOVE()
{
return msg_MSG_CG_CHARACTER_MOVE;
}
public object New_MSG_CG_CHARACTER_MOVE()
{
return msg_MSG_CG_CHARACTER_MOVE;
}
public void OnResponse_MSG_CG_CHARACTER_MOVE(MemoryStream stream,out string msgName)
{
MSG_CG_CHARACTER_MOVE MSG_CG_CHARACTER_MOVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHARACTER_MOVE>(stream);
msgName = "MSG_CG_CHARACTER_MOVE";
Parser.Parse(MSG_CG_CHARACTER_MOVE);
}
public object Deserialize_MSG_CG_CHARACTER_MOVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHARACTER_MOVE>(stream);
}

MSG_CG_MOVE_ZONE msg_MSG_CG_MOVE_ZONE;

public object Init_MSG_CG_MOVE_ZONE()
{
msg_MSG_CG_MOVE_ZONE = new MSG_CG_MOVE_ZONE();
return msg_MSG_CG_MOVE_ZONE;
}
public object Get_MSG_CG_MOVE_ZONE()
{
return msg_MSG_CG_MOVE_ZONE;
}
public object New_MSG_CG_MOVE_ZONE()
{
return msg_MSG_CG_MOVE_ZONE;
}
public void OnResponse_MSG_CG_MOVE_ZONE(MemoryStream stream,out string msgName)
{
MSG_CG_MOVE_ZONE MSG_CG_MOVE_ZONE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_MOVE_ZONE>(stream);
msgName = "MSG_CG_MOVE_ZONE";
Parser.Parse(MSG_CG_MOVE_ZONE);
}
public object Deserialize_MSG_CG_MOVE_ZONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_MOVE_ZONE>(stream);
}

MSG_CG_AUTOPATHFINDING msg_MSG_CG_AUTOPATHFINDING;

public object Init_MSG_CG_AUTOPATHFINDING()
{
msg_MSG_CG_AUTOPATHFINDING = new MSG_CG_AUTOPATHFINDING();
return msg_MSG_CG_AUTOPATHFINDING;
}
public object Get_MSG_CG_AUTOPATHFINDING()
{
return msg_MSG_CG_AUTOPATHFINDING;
}
public object New_MSG_CG_AUTOPATHFINDING()
{
return msg_MSG_CG_AUTOPATHFINDING;
}
public void OnResponse_MSG_CG_AUTOPATHFINDING(MemoryStream stream,out string msgName)
{
MSG_CG_AUTOPATHFINDING MSG_CG_AUTOPATHFINDING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_AUTOPATHFINDING>(stream);
msgName = "MSG_CG_AUTOPATHFINDING";
Parser.Parse(MSG_CG_AUTOPATHFINDING);
}
public object Deserialize_MSG_CG_AUTOPATHFINDING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_AUTOPATHFINDING>(stream);
}

MSG_CG_GEOGRAPHY msg_MSG_CG_GEOGRAPHY;

public object Init_MSG_CG_GEOGRAPHY()
{
msg_MSG_CG_GEOGRAPHY = new MSG_CG_GEOGRAPHY();
return msg_MSG_CG_GEOGRAPHY;
}
public object Get_MSG_CG_GEOGRAPHY()
{
return msg_MSG_CG_GEOGRAPHY;
}
public object New_MSG_CG_GEOGRAPHY()
{
return msg_MSG_CG_GEOGRAPHY;
}
public void OnResponse_MSG_CG_GEOGRAPHY(MemoryStream stream,out string msgName)
{
MSG_CG_GEOGRAPHY MSG_CG_GEOGRAPHY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GEOGRAPHY>(stream);
msgName = "MSG_CG_GEOGRAPHY";
Parser.Parse(MSG_CG_GEOGRAPHY);
}
public object Deserialize_MSG_CG_GEOGRAPHY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GEOGRAPHY>(stream);
}

MSG_CG_RECONNECT_LOGIN msg_MSG_CG_RECONNECT_LOGIN;

public object Init_MSG_CG_RECONNECT_LOGIN()
{
msg_MSG_CG_RECONNECT_LOGIN = new MSG_CG_RECONNECT_LOGIN();
return msg_MSG_CG_RECONNECT_LOGIN;
}
public object Get_MSG_CG_RECONNECT_LOGIN()
{
return msg_MSG_CG_RECONNECT_LOGIN;
}
public object New_MSG_CG_RECONNECT_LOGIN()
{
return msg_MSG_CG_RECONNECT_LOGIN;
}
public void OnResponse_MSG_CG_RECONNECT_LOGIN(MemoryStream stream,out string msgName)
{
MSG_CG_RECONNECT_LOGIN MSG_CG_RECONNECT_LOGIN = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECONNECT_LOGIN>(stream);
msgName = "MSG_CG_RECONNECT_LOGIN";
Parser.Parse(MSG_CG_RECONNECT_LOGIN);
}
public object Deserialize_MSG_CG_RECONNECT_LOGIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECONNECT_LOGIN>(stream);
}

MSG_CG_CROSS_PORTAL msg_MSG_CG_CROSS_PORTAL;

public object Init_MSG_CG_CROSS_PORTAL()
{
msg_MSG_CG_CROSS_PORTAL = new MSG_CG_CROSS_PORTAL();
return msg_MSG_CG_CROSS_PORTAL;
}
public object Get_MSG_CG_CROSS_PORTAL()
{
return msg_MSG_CG_CROSS_PORTAL;
}
public object New_MSG_CG_CROSS_PORTAL()
{
return msg_MSG_CG_CROSS_PORTAL;
}
public void OnResponse_MSG_CG_CROSS_PORTAL(MemoryStream stream,out string msgName)
{
MSG_CG_CROSS_PORTAL MSG_CG_CROSS_PORTAL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CROSS_PORTAL>(stream);
msgName = "MSG_CG_CROSS_PORTAL";
Parser.Parse(MSG_CG_CROSS_PORTAL);
}
public object Deserialize_MSG_CG_CROSS_PORTAL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CROSS_PORTAL>(stream);
}

MSG_CG_GET_BLOWFISHKEY msg_MSG_CG_GET_BLOWFISHKEY;

public object Init_MSG_CG_GET_BLOWFISHKEY()
{
msg_MSG_CG_GET_BLOWFISHKEY = new MSG_CG_GET_BLOWFISHKEY();
return msg_MSG_CG_GET_BLOWFISHKEY;
}
public object Get_MSG_CG_GET_BLOWFISHKEY()
{
return msg_MSG_CG_GET_BLOWFISHKEY;
}
public object New_MSG_CG_GET_BLOWFISHKEY()
{
return msg_MSG_CG_GET_BLOWFISHKEY;
}
public void OnResponse_MSG_CG_GET_BLOWFISHKEY(MemoryStream stream,out string msgName)
{
MSG_CG_GET_BLOWFISHKEY MSG_CG_GET_BLOWFISHKEY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_BLOWFISHKEY>(stream);
msgName = "MSG_CG_GET_BLOWFISHKEY";
Parser.Parse(MSG_CG_GET_BLOWFISHKEY);
}
public object Deserialize_MSG_CG_GET_BLOWFISHKEY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_BLOWFISHKEY>(stream);
}

MSG_CG_SUGGEST msg_MSG_CG_SUGGEST;

public object Init_MSG_CG_SUGGEST()
{
msg_MSG_CG_SUGGEST = new MSG_CG_SUGGEST();
return msg_MSG_CG_SUGGEST;
}
public object Get_MSG_CG_SUGGEST()
{
return msg_MSG_CG_SUGGEST;
}
public object New_MSG_CG_SUGGEST()
{
return msg_MSG_CG_SUGGEST;
}
public void OnResponse_MSG_CG_SUGGEST(MemoryStream stream,out string msgName)
{
MSG_CG_SUGGEST MSG_CG_SUGGEST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SUGGEST>(stream);
msgName = "MSG_CG_SUGGEST";
Parser.Parse(MSG_CG_SUGGEST);
}
public object Deserialize_MSG_CG_SUGGEST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SUGGEST>(stream);
}

MSG_CG_LOGOUT msg_MSG_CG_LOGOUT;

public object Init_MSG_CG_LOGOUT()
{
msg_MSG_CG_LOGOUT = new MSG_CG_LOGOUT();
return msg_MSG_CG_LOGOUT;
}
public object Get_MSG_CG_LOGOUT()
{
return msg_MSG_CG_LOGOUT;
}
public object New_MSG_CG_LOGOUT()
{
return msg_MSG_CG_LOGOUT;
}
public void OnResponse_MSG_CG_LOGOUT(MemoryStream stream,out string msgName)
{
MSG_CG_LOGOUT MSG_CG_LOGOUT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LOGOUT>(stream);
msgName = "MSG_CG_LOGOUT";
Parser.Parse(MSG_CG_LOGOUT);
}
public object Deserialize_MSG_CG_LOGOUT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LOGOUT>(stream);
}

MSG_CG_SAVE_GUIDE_ID msg_MSG_CG_SAVE_GUIDE_ID;

public object Init_MSG_CG_SAVE_GUIDE_ID()
{
msg_MSG_CG_SAVE_GUIDE_ID = new MSG_CG_SAVE_GUIDE_ID();
return msg_MSG_CG_SAVE_GUIDE_ID;
}
public object Get_MSG_CG_SAVE_GUIDE_ID()
{
return msg_MSG_CG_SAVE_GUIDE_ID;
}
public object New_MSG_CG_SAVE_GUIDE_ID()
{
return msg_MSG_CG_SAVE_GUIDE_ID;
}
public void OnResponse_MSG_CG_SAVE_GUIDE_ID(MemoryStream stream,out string msgName)
{
MSG_CG_SAVE_GUIDE_ID MSG_CG_SAVE_GUIDE_ID = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_GUIDE_ID>(stream);
msgName = "MSG_CG_SAVE_GUIDE_ID";
Parser.Parse(MSG_CG_SAVE_GUIDE_ID);
}
public object Deserialize_MSG_CG_SAVE_GUIDE_ID(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_GUIDE_ID>(stream);
}

MSG_CG_SAVE_MAIN_LINE_ID msg_MSG_CG_SAVE_MAIN_LINE_ID;

public object Init_MSG_CG_SAVE_MAIN_LINE_ID()
{
msg_MSG_CG_SAVE_MAIN_LINE_ID = new MSG_CG_SAVE_MAIN_LINE_ID();
return msg_MSG_CG_SAVE_MAIN_LINE_ID;
}
public object Get_MSG_CG_SAVE_MAIN_LINE_ID()
{
return msg_MSG_CG_SAVE_MAIN_LINE_ID;
}
public object New_MSG_CG_SAVE_MAIN_LINE_ID()
{
return msg_MSG_CG_SAVE_MAIN_LINE_ID;
}
public void OnResponse_MSG_CG_SAVE_MAIN_LINE_ID(MemoryStream stream,out string msgName)
{
MSG_CG_SAVE_MAIN_LINE_ID MSG_CG_SAVE_MAIN_LINE_ID = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_MAIN_LINE_ID>(stream);
msgName = "MSG_CG_SAVE_MAIN_LINE_ID";
Parser.Parse(MSG_CG_SAVE_MAIN_LINE_ID);
}
public object Deserialize_MSG_CG_SAVE_MAIN_LINE_ID(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_MAIN_LINE_ID>(stream);
}

MSG_CG_SAVE_GAME_COMMENT msg_MSG_CG_SAVE_GAME_COMMENT;

public object Init_MSG_CG_SAVE_GAME_COMMENT()
{
msg_MSG_CG_SAVE_GAME_COMMENT = new MSG_CG_SAVE_GAME_COMMENT();
return msg_MSG_CG_SAVE_GAME_COMMENT;
}
public object Get_MSG_CG_SAVE_GAME_COMMENT()
{
return msg_MSG_CG_SAVE_GAME_COMMENT;
}
public object New_MSG_CG_SAVE_GAME_COMMENT()
{
return msg_MSG_CG_SAVE_GAME_COMMENT;
}
public void OnResponse_MSG_CG_SAVE_GAME_COMMENT(MemoryStream stream,out string msgName)
{
MSG_CG_SAVE_GAME_COMMENT MSG_CG_SAVE_GAME_COMMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_GAME_COMMENT>(stream);
msgName = "MSG_CG_SAVE_GAME_COMMENT";
Parser.Parse(MSG_CG_SAVE_GAME_COMMENT);
}
public object Deserialize_MSG_CG_SAVE_GAME_COMMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_GAME_COMMENT>(stream);
}

MSG_CG_CHANGE_CHANNEL msg_MSG_CG_CHANGE_CHANNEL;

public object Init_MSG_CG_CHANGE_CHANNEL()
{
msg_MSG_CG_CHANGE_CHANNEL = new MSG_CG_CHANGE_CHANNEL();
return msg_MSG_CG_CHANGE_CHANNEL;
}
public object Get_MSG_CG_CHANGE_CHANNEL()
{
return msg_MSG_CG_CHANGE_CHANNEL;
}
public object New_MSG_CG_CHANGE_CHANNEL()
{
return msg_MSG_CG_CHANGE_CHANNEL;
}
public void OnResponse_MSG_CG_CHANGE_CHANNEL(MemoryStream stream,out string msgName)
{
MSG_CG_CHANGE_CHANNEL MSG_CG_CHANGE_CHANNEL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHANGE_CHANNEL>(stream);
msgName = "MSG_CG_CHANGE_CHANNEL";
Parser.Parse(MSG_CG_CHANGE_CHANNEL);
}
public object Deserialize_MSG_CG_CHANGE_CHANNEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHANGE_CHANNEL>(stream);
}

MSG_CG_LOGIN msg_MSG_CG_LOGIN;

public object Init_MSG_CG_LOGIN()
{
msg_MSG_CG_LOGIN = new MSG_CG_LOGIN();
return msg_MSG_CG_LOGIN;
}
public object Get_MSG_CG_LOGIN()
{
return msg_MSG_CG_LOGIN;
}
public object New_MSG_CG_LOGIN()
{
return msg_MSG_CG_LOGIN;
}
public void OnResponse_MSG_CG_LOGIN(MemoryStream stream,out string msgName)
{
MSG_CG_LOGIN MSG_CG_LOGIN = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LOGIN>(stream);
msgName = "MSG_CG_LOGIN";
Parser.Parse(MSG_CG_LOGIN);
}
public object Deserialize_MSG_CG_LOGIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LOGIN>(stream);
}

MSG_CG_ITEM_USE msg_MSG_CG_ITEM_USE;

public object Init_MSG_CG_ITEM_USE()
{
msg_MSG_CG_ITEM_USE = new MSG_CG_ITEM_USE();
return msg_MSG_CG_ITEM_USE;
}
public object Get_MSG_CG_ITEM_USE()
{
return msg_MSG_CG_ITEM_USE;
}
public object New_MSG_CG_ITEM_USE()
{
return msg_MSG_CG_ITEM_USE;
}
public void OnResponse_MSG_CG_ITEM_USE(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_USE MSG_CG_ITEM_USE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_USE>(stream);
msgName = "MSG_CG_ITEM_USE";
Parser.Parse(MSG_CG_ITEM_USE);
}
public object Deserialize_MSG_CG_ITEM_USE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_USE>(stream);
}

MSG_CG_ITEM_SELL msg_MSG_CG_ITEM_SELL;

public object Init_MSG_CG_ITEM_SELL()
{
msg_MSG_CG_ITEM_SELL = new MSG_CG_ITEM_SELL();
return msg_MSG_CG_ITEM_SELL;
}
public object Get_MSG_CG_ITEM_SELL()
{
return msg_MSG_CG_ITEM_SELL;
}
public object New_MSG_CG_ITEM_SELL()
{
return msg_MSG_CG_ITEM_SELL;
}
public void OnResponse_MSG_CG_ITEM_SELL(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_SELL MSG_CG_ITEM_SELL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_SELL>(stream);
msgName = "MSG_CG_ITEM_SELL";
Parser.Parse(MSG_CG_ITEM_SELL);
}
public object Deserialize_MSG_CG_ITEM_SELL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_SELL>(stream);
}

MSG_CG_ITEM_BUY msg_MSG_CG_ITEM_BUY;

public object Init_MSG_CG_ITEM_BUY()
{
msg_MSG_CG_ITEM_BUY = new MSG_CG_ITEM_BUY();
return msg_MSG_CG_ITEM_BUY;
}
public object Get_MSG_CG_ITEM_BUY()
{
return msg_MSG_CG_ITEM_BUY;
}
public object New_MSG_CG_ITEM_BUY()
{
return msg_MSG_CG_ITEM_BUY;
}
public void OnResponse_MSG_CG_ITEM_BUY(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_BUY MSG_CG_ITEM_BUY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_BUY>(stream);
msgName = "MSG_CG_ITEM_BUY";
Parser.Parse(MSG_CG_ITEM_BUY);
}
public object Deserialize_MSG_CG_ITEM_BUY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_BUY>(stream);
}

MSG_CG_USE_FIREWORKS msg_MSG_CG_USE_FIREWORKS;

public object Init_MSG_CG_USE_FIREWORKS()
{
msg_MSG_CG_USE_FIREWORKS = new MSG_CG_USE_FIREWORKS();
return msg_MSG_CG_USE_FIREWORKS;
}
public object Get_MSG_CG_USE_FIREWORKS()
{
return msg_MSG_CG_USE_FIREWORKS;
}
public object New_MSG_CG_USE_FIREWORKS()
{
return msg_MSG_CG_USE_FIREWORKS;
}
public void OnResponse_MSG_CG_USE_FIREWORKS(MemoryStream stream,out string msgName)
{
MSG_CG_USE_FIREWORKS MSG_CG_USE_FIREWORKS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USE_FIREWORKS>(stream);
msgName = "MSG_CG_USE_FIREWORKS";
Parser.Parse(MSG_CG_USE_FIREWORKS);
}
public object Deserialize_MSG_CG_USE_FIREWORKS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USE_FIREWORKS>(stream);
}

MSG_CG_ITEM_ID_NUM msg_MSG_CG_ITEM_ID_NUM;

public object Init_MSG_CG_ITEM_ID_NUM()
{
msg_MSG_CG_ITEM_ID_NUM = new MSG_CG_ITEM_ID_NUM();
return msg_MSG_CG_ITEM_ID_NUM;
}
public object Get_MSG_CG_ITEM_ID_NUM()
{
return msg_MSG_CG_ITEM_ID_NUM;
}
public object New_MSG_CG_ITEM_ID_NUM()
{
return msg_MSG_CG_ITEM_ID_NUM;
}
public void OnResponse_MSG_CG_ITEM_ID_NUM(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_ID_NUM MSG_CG_ITEM_ID_NUM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_ID_NUM>(stream);
msgName = "MSG_CG_ITEM_ID_NUM";
Parser.Parse(MSG_CG_ITEM_ID_NUM);
}
public object Deserialize_MSG_CG_ITEM_ID_NUM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_ID_NUM>(stream);
}

MSG_CG_ITEM_COMPOSE msg_MSG_CG_ITEM_COMPOSE;

public object Init_MSG_CG_ITEM_COMPOSE()
{
msg_MSG_CG_ITEM_COMPOSE = new MSG_CG_ITEM_COMPOSE();
return msg_MSG_CG_ITEM_COMPOSE;
}
public object Get_MSG_CG_ITEM_COMPOSE()
{
return msg_MSG_CG_ITEM_COMPOSE;
}
public object New_MSG_CG_ITEM_COMPOSE()
{
return msg_MSG_CG_ITEM_COMPOSE;
}
public void OnResponse_MSG_CG_ITEM_COMPOSE(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_COMPOSE MSG_CG_ITEM_COMPOSE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_COMPOSE>(stream);
msgName = "MSG_CG_ITEM_COMPOSE";
Parser.Parse(MSG_CG_ITEM_COMPOSE);
}
public object Deserialize_MSG_CG_ITEM_COMPOSE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_COMPOSE>(stream);
}

MSG_CG_ITEM_RESOLVE msg_MSG_CG_ITEM_RESOLVE;

public object Init_MSG_CG_ITEM_RESOLVE()
{
msg_MSG_CG_ITEM_RESOLVE = new MSG_CG_ITEM_RESOLVE();
return msg_MSG_CG_ITEM_RESOLVE;
}
public object Get_MSG_CG_ITEM_RESOLVE()
{
return msg_MSG_CG_ITEM_RESOLVE;
}
public object New_MSG_CG_ITEM_RESOLVE()
{
return msg_MSG_CG_ITEM_RESOLVE;
}
public void OnResponse_MSG_CG_ITEM_RESOLVE(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_RESOLVE MSG_CG_ITEM_RESOLVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_RESOLVE>(stream);
msgName = "MSG_CG_ITEM_RESOLVE";
Parser.Parse(MSG_CG_ITEM_RESOLVE);
}
public object Deserialize_MSG_CG_ITEM_RESOLVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_RESOLVE>(stream);
}

MSG_CG_SMELT_SOULBONE msg_MSG_CG_SMELT_SOULBONE;

public object Init_MSG_CG_SMELT_SOULBONE()
{
msg_MSG_CG_SMELT_SOULBONE = new MSG_CG_SMELT_SOULBONE();
return msg_MSG_CG_SMELT_SOULBONE;
}
public object Get_MSG_CG_SMELT_SOULBONE()
{
return msg_MSG_CG_SMELT_SOULBONE;
}
public object New_MSG_CG_SMELT_SOULBONE()
{
return msg_MSG_CG_SMELT_SOULBONE;
}
public void OnResponse_MSG_CG_SMELT_SOULBONE(MemoryStream stream,out string msgName)
{
MSG_CG_SMELT_SOULBONE MSG_CG_SMELT_SOULBONE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SMELT_SOULBONE>(stream);
msgName = "MSG_CG_SMELT_SOULBONE";
Parser.Parse(MSG_CG_SMELT_SOULBONE);
}
public object Deserialize_MSG_CG_SMELT_SOULBONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SMELT_SOULBONE>(stream);
}

MSG_CG_SOULBONE msg_MSG_CG_SOULBONE;

public object Init_MSG_CG_SOULBONE()
{
msg_MSG_CG_SOULBONE = new MSG_CG_SOULBONE();
return msg_MSG_CG_SOULBONE;
}
public object Get_MSG_CG_SOULBONE()
{
return msg_MSG_CG_SOULBONE;
}
public object New_MSG_CG_SOULBONE()
{
return msg_MSG_CG_SOULBONE;
}
public void OnResponse_MSG_CG_SOULBONE(MemoryStream stream,out string msgName)
{
MSG_CG_SOULBONE MSG_CG_SOULBONE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SOULBONE>(stream);
msgName = "MSG_CG_SOULBONE";
Parser.Parse(MSG_CG_SOULBONE);
}
public object Deserialize_MSG_CG_SOULBONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SOULBONE>(stream);
}

MSG_CG_EQUIP_SOULBONE msg_MSG_CG_EQUIP_SOULBONE;

public object Init_MSG_CG_EQUIP_SOULBONE()
{
msg_MSG_CG_EQUIP_SOULBONE = new MSG_CG_EQUIP_SOULBONE();
return msg_MSG_CG_EQUIP_SOULBONE;
}
public object Get_MSG_CG_EQUIP_SOULBONE()
{
return msg_MSG_CG_EQUIP_SOULBONE;
}
public object New_MSG_CG_EQUIP_SOULBONE()
{
return msg_MSG_CG_EQUIP_SOULBONE;
}
public void OnResponse_MSG_CG_EQUIP_SOULBONE(MemoryStream stream,out string msgName)
{
MSG_CG_EQUIP_SOULBONE MSG_CG_EQUIP_SOULBONE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EQUIP_SOULBONE>(stream);
msgName = "MSG_CG_EQUIP_SOULBONE";
Parser.Parse(MSG_CG_EQUIP_SOULBONE);
}
public object Deserialize_MSG_CG_EQUIP_SOULBONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EQUIP_SOULBONE>(stream);
}

MSG_CG_ITEM_FORGE msg_MSG_CG_ITEM_FORGE;

public object Init_MSG_CG_ITEM_FORGE()
{
msg_MSG_CG_ITEM_FORGE = new MSG_CG_ITEM_FORGE();
return msg_MSG_CG_ITEM_FORGE;
}
public object Get_MSG_CG_ITEM_FORGE()
{
return msg_MSG_CG_ITEM_FORGE;
}
public object New_MSG_CG_ITEM_FORGE()
{
return msg_MSG_CG_ITEM_FORGE;
}
public void OnResponse_MSG_CG_ITEM_FORGE(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_FORGE MSG_CG_ITEM_FORGE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_FORGE>(stream);
msgName = "MSG_CG_ITEM_FORGE";
Parser.Parse(MSG_CG_ITEM_FORGE);
}
public object Deserialize_MSG_CG_ITEM_FORGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_FORGE>(stream);
}

MSG_CG_BAGSPACE_INC msg_MSG_CG_BAGSPACE_INC;

public object Init_MSG_CG_BAGSPACE_INC()
{
msg_MSG_CG_BAGSPACE_INC = new MSG_CG_BAGSPACE_INC();
return msg_MSG_CG_BAGSPACE_INC;
}
public object Get_MSG_CG_BAGSPACE_INC()
{
return msg_MSG_CG_BAGSPACE_INC;
}
public object New_MSG_CG_BAGSPACE_INC()
{
return msg_MSG_CG_BAGSPACE_INC;
}
public void OnResponse_MSG_CG_BAGSPACE_INC(MemoryStream stream,out string msgName)
{
MSG_CG_BAGSPACE_INC MSG_CG_BAGSPACE_INC = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BAGSPACE_INC>(stream);
msgName = "MSG_CG_BAGSPACE_INC";
Parser.Parse(MSG_CG_BAGSPACE_INC);
}
public object Deserialize_MSG_CG_BAGSPACE_INC(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BAGSPACE_INC>(stream);
}

MSG_CG_ITEM_BATCH_RESOLVE msg_MSG_CG_ITEM_BATCH_RESOLVE;

public object Init_MSG_CG_ITEM_BATCH_RESOLVE()
{
msg_MSG_CG_ITEM_BATCH_RESOLVE = new MSG_CG_ITEM_BATCH_RESOLVE();
return msg_MSG_CG_ITEM_BATCH_RESOLVE;
}
public object Get_MSG_CG_ITEM_BATCH_RESOLVE()
{
return msg_MSG_CG_ITEM_BATCH_RESOLVE;
}
public object New_MSG_CG_ITEM_BATCH_RESOLVE()
{
return msg_MSG_CG_ITEM_BATCH_RESOLVE;
}
public void OnResponse_MSG_CG_ITEM_BATCH_RESOLVE(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_BATCH_RESOLVE MSG_CG_ITEM_BATCH_RESOLVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_BATCH_RESOLVE>(stream);
msgName = "MSG_CG_ITEM_BATCH_RESOLVE";
Parser.Parse(MSG_CG_ITEM_BATCH_RESOLVE);
}
public object Deserialize_MSG_CG_ITEM_BATCH_RESOLVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_BATCH_RESOLVE>(stream);
}

MSG_CG_ITEM_USE_BATCH msg_MSG_CG_ITEM_USE_BATCH;

public object Init_MSG_CG_ITEM_USE_BATCH()
{
msg_MSG_CG_ITEM_USE_BATCH = new MSG_CG_ITEM_USE_BATCH();
return msg_MSG_CG_ITEM_USE_BATCH;
}
public object Get_MSG_CG_ITEM_USE_BATCH()
{
return msg_MSG_CG_ITEM_USE_BATCH;
}
public object New_MSG_CG_ITEM_USE_BATCH()
{
return msg_MSG_CG_ITEM_USE_BATCH;
}
public void OnResponse_MSG_CG_ITEM_USE_BATCH(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_USE_BATCH MSG_CG_ITEM_USE_BATCH = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_USE_BATCH>(stream);
msgName = "MSG_CG_ITEM_USE_BATCH";
Parser.Parse(MSG_CG_ITEM_USE_BATCH);
}
public object Deserialize_MSG_CG_ITEM_USE_BATCH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_USE_BATCH>(stream);
}

MSG_CG_ITEM_USER_INFO msg_MSG_CG_ITEM_USER_INFO;

public object Init_MSG_CG_ITEM_USER_INFO()
{
msg_MSG_CG_ITEM_USER_INFO = new MSG_CG_ITEM_USER_INFO();
return msg_MSG_CG_ITEM_USER_INFO;
}
public object Get_MSG_CG_ITEM_USER_INFO()
{
return msg_MSG_CG_ITEM_USER_INFO;
}
public object New_MSG_CG_ITEM_USER_INFO()
{
return msg_MSG_CG_ITEM_USER_INFO;
}
public void OnResponse_MSG_CG_ITEM_USER_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_ITEM_USER_INFO MSG_CG_ITEM_USER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_USER_INFO>(stream);
msgName = "MSG_CG_ITEM_USER_INFO";
Parser.Parse(MSG_CG_ITEM_USER_INFO);
}
public object Deserialize_MSG_CG_ITEM_USER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ITEM_USER_INFO>(stream);
}

MSG_CG_RECEIVE_ITEM msg_MSG_CG_RECEIVE_ITEM;

public object Init_MSG_CG_RECEIVE_ITEM()
{
msg_MSG_CG_RECEIVE_ITEM = new MSG_CG_RECEIVE_ITEM();
return msg_MSG_CG_RECEIVE_ITEM;
}
public object Get_MSG_CG_RECEIVE_ITEM()
{
return msg_MSG_CG_RECEIVE_ITEM;
}
public object New_MSG_CG_RECEIVE_ITEM()
{
return msg_MSG_CG_RECEIVE_ITEM;
}
public void OnResponse_MSG_CG_RECEIVE_ITEM(MemoryStream stream,out string msgName)
{
MSG_CG_RECEIVE_ITEM MSG_CG_RECEIVE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECEIVE_ITEM>(stream);
msgName = "MSG_CG_RECEIVE_ITEM";
Parser.Parse(MSG_CG_RECEIVE_ITEM);
}
public object Deserialize_MSG_CG_RECEIVE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECEIVE_ITEM>(stream);
}

MSG_CG_EMAIL_READ msg_MSG_CG_EMAIL_READ;

public object Init_MSG_CG_EMAIL_READ()
{
msg_MSG_CG_EMAIL_READ = new MSG_CG_EMAIL_READ();
return msg_MSG_CG_EMAIL_READ;
}
public object Get_MSG_CG_EMAIL_READ()
{
return msg_MSG_CG_EMAIL_READ;
}
public object New_MSG_CG_EMAIL_READ()
{
return msg_MSG_CG_EMAIL_READ;
}
public void OnResponse_MSG_CG_EMAIL_READ(MemoryStream stream,out string msgName)
{
MSG_CG_EMAIL_READ MSG_CG_EMAIL_READ = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EMAIL_READ>(stream);
msgName = "MSG_CG_EMAIL_READ";
Parser.Parse(MSG_CG_EMAIL_READ);
}
public object Deserialize_MSG_CG_EMAIL_READ(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EMAIL_READ>(stream);
}

MSG_CG_PICKUP_ATTACHMENT msg_MSG_CG_PICKUP_ATTACHMENT;

public object Init_MSG_CG_PICKUP_ATTACHMENT()
{
msg_MSG_CG_PICKUP_ATTACHMENT = new MSG_CG_PICKUP_ATTACHMENT();
return msg_MSG_CG_PICKUP_ATTACHMENT;
}
public object Get_MSG_CG_PICKUP_ATTACHMENT()
{
return msg_MSG_CG_PICKUP_ATTACHMENT;
}
public object New_MSG_CG_PICKUP_ATTACHMENT()
{
return msg_MSG_CG_PICKUP_ATTACHMENT;
}
public void OnResponse_MSG_CG_PICKUP_ATTACHMENT(MemoryStream stream,out string msgName)
{
MSG_CG_PICKUP_ATTACHMENT MSG_CG_PICKUP_ATTACHMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_PICKUP_ATTACHMENT>(stream);
msgName = "MSG_CG_PICKUP_ATTACHMENT";
Parser.Parse(MSG_CG_PICKUP_ATTACHMENT);
}
public object Deserialize_MSG_CG_PICKUP_ATTACHMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_PICKUP_ATTACHMENT>(stream);
}

MSG_CG_EMAIL_OPENE_BOX msg_MSG_CG_EMAIL_OPENE_BOX;

public object Init_MSG_CG_EMAIL_OPENE_BOX()
{
msg_MSG_CG_EMAIL_OPENE_BOX = new MSG_CG_EMAIL_OPENE_BOX();
return msg_MSG_CG_EMAIL_OPENE_BOX;
}
public object Get_MSG_CG_EMAIL_OPENE_BOX()
{
return msg_MSG_CG_EMAIL_OPENE_BOX;
}
public object New_MSG_CG_EMAIL_OPENE_BOX()
{
return msg_MSG_CG_EMAIL_OPENE_BOX;
}
public void OnResponse_MSG_CG_EMAIL_OPENE_BOX(MemoryStream stream,out string msgName)
{
MSG_CG_EMAIL_OPENE_BOX MSG_CG_EMAIL_OPENE_BOX = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EMAIL_OPENE_BOX>(stream);
msgName = "MSG_CG_EMAIL_OPENE_BOX";
Parser.Parse(MSG_CG_EMAIL_OPENE_BOX);
}
public object Deserialize_MSG_CG_EMAIL_OPENE_BOX(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EMAIL_OPENE_BOX>(stream);
}

MSG_CG_SHOP_INFO msg_MSG_CG_SHOP_INFO;

public object Init_MSG_CG_SHOP_INFO()
{
msg_MSG_CG_SHOP_INFO = new MSG_CG_SHOP_INFO();
return msg_MSG_CG_SHOP_INFO;
}
public object Get_MSG_CG_SHOP_INFO()
{
return msg_MSG_CG_SHOP_INFO;
}
public object New_MSG_CG_SHOP_INFO()
{
return msg_MSG_CG_SHOP_INFO;
}
public void OnResponse_MSG_CG_SHOP_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_SHOP_INFO MSG_CG_SHOP_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_INFO>(stream);
msgName = "MSG_CG_SHOP_INFO";
Parser.Parse(MSG_CG_SHOP_INFO);
}
public object Deserialize_MSG_CG_SHOP_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_INFO>(stream);
}

MSG_CG_SHOP_BUY_ITEM msg_MSG_CG_SHOP_BUY_ITEM;

public object Init_MSG_CG_SHOP_BUY_ITEM()
{
msg_MSG_CG_SHOP_BUY_ITEM = new MSG_CG_SHOP_BUY_ITEM();
return msg_MSG_CG_SHOP_BUY_ITEM;
}
public object Get_MSG_CG_SHOP_BUY_ITEM()
{
return msg_MSG_CG_SHOP_BUY_ITEM;
}
public object New_MSG_CG_SHOP_BUY_ITEM()
{
return msg_MSG_CG_SHOP_BUY_ITEM;
}
public void OnResponse_MSG_CG_SHOP_BUY_ITEM(MemoryStream stream,out string msgName)
{
MSG_CG_SHOP_BUY_ITEM MSG_CG_SHOP_BUY_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_BUY_ITEM>(stream);
msgName = "MSG_CG_SHOP_BUY_ITEM";
Parser.Parse(MSG_CG_SHOP_BUY_ITEM);
}
public object Deserialize_MSG_CG_SHOP_BUY_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_BUY_ITEM>(stream);
}

MSG_CG_SHOP_REFRESH msg_MSG_CG_SHOP_REFRESH;

public object Init_MSG_CG_SHOP_REFRESH()
{
msg_MSG_CG_SHOP_REFRESH = new MSG_CG_SHOP_REFRESH();
return msg_MSG_CG_SHOP_REFRESH;
}
public object Get_MSG_CG_SHOP_REFRESH()
{
return msg_MSG_CG_SHOP_REFRESH;
}
public object New_MSG_CG_SHOP_REFRESH()
{
return msg_MSG_CG_SHOP_REFRESH;
}
public void OnResponse_MSG_CG_SHOP_REFRESH(MemoryStream stream,out string msgName)
{
MSG_CG_SHOP_REFRESH MSG_CG_SHOP_REFRESH = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_REFRESH>(stream);
msgName = "MSG_CG_SHOP_REFRESH";
Parser.Parse(MSG_CG_SHOP_REFRESH);
}
public object Deserialize_MSG_CG_SHOP_REFRESH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_REFRESH>(stream);
}

MSG_CG_SHOP_SOULBONE_BONUS msg_MSG_CG_SHOP_SOULBONE_BONUS;

public object Init_MSG_CG_SHOP_SOULBONE_BONUS()
{
msg_MSG_CG_SHOP_SOULBONE_BONUS = new MSG_CG_SHOP_SOULBONE_BONUS();
return msg_MSG_CG_SHOP_SOULBONE_BONUS;
}
public object Get_MSG_CG_SHOP_SOULBONE_BONUS()
{
return msg_MSG_CG_SHOP_SOULBONE_BONUS;
}
public object New_MSG_CG_SHOP_SOULBONE_BONUS()
{
return msg_MSG_CG_SHOP_SOULBONE_BONUS;
}
public void OnResponse_MSG_CG_SHOP_SOULBONE_BONUS(MemoryStream stream,out string msgName)
{
MSG_CG_SHOP_SOULBONE_BONUS MSG_CG_SHOP_SOULBONE_BONUS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_SOULBONE_BONUS>(stream);
msgName = "MSG_CG_SHOP_SOULBONE_BONUS";
Parser.Parse(MSG_CG_SHOP_SOULBONE_BONUS);
}
public object Deserialize_MSG_CG_SHOP_SOULBONE_BONUS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_SOULBONE_BONUS>(stream);
}

MSG_CG_SHOP_SOULBONE_REWARD msg_MSG_CG_SHOP_SOULBONE_REWARD;

public object Init_MSG_CG_SHOP_SOULBONE_REWARD()
{
msg_MSG_CG_SHOP_SOULBONE_REWARD = new MSG_CG_SHOP_SOULBONE_REWARD();
return msg_MSG_CG_SHOP_SOULBONE_REWARD;
}
public object Get_MSG_CG_SHOP_SOULBONE_REWARD()
{
return msg_MSG_CG_SHOP_SOULBONE_REWARD;
}
public object New_MSG_CG_SHOP_SOULBONE_REWARD()
{
return msg_MSG_CG_SHOP_SOULBONE_REWARD;
}
public void OnResponse_MSG_CG_SHOP_SOULBONE_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_SHOP_SOULBONE_REWARD MSG_CG_SHOP_SOULBONE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_SOULBONE_REWARD>(stream);
msgName = "MSG_CG_SHOP_SOULBONE_REWARD";
Parser.Parse(MSG_CG_SHOP_SOULBONE_REWARD);
}
public object Deserialize_MSG_CG_SHOP_SOULBONE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOP_SOULBONE_REWARD>(stream);
}

MSG_CG_BUY_SHOP_ITEM msg_MSG_CG_BUY_SHOP_ITEM;

public object Init_MSG_CG_BUY_SHOP_ITEM()
{
msg_MSG_CG_BUY_SHOP_ITEM = new MSG_CG_BUY_SHOP_ITEM();
return msg_MSG_CG_BUY_SHOP_ITEM;
}
public object Get_MSG_CG_BUY_SHOP_ITEM()
{
return msg_MSG_CG_BUY_SHOP_ITEM;
}
public object New_MSG_CG_BUY_SHOP_ITEM()
{
return msg_MSG_CG_BUY_SHOP_ITEM;
}
public void OnResponse_MSG_CG_BUY_SHOP_ITEM(MemoryStream stream,out string msgName)
{
MSG_CG_BUY_SHOP_ITEM MSG_CG_BUY_SHOP_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_SHOP_ITEM>(stream);
msgName = "MSG_CG_BUY_SHOP_ITEM";
Parser.Parse(MSG_CG_BUY_SHOP_ITEM);
}
public object Deserialize_MSG_CG_BUY_SHOP_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_SHOP_ITEM>(stream);
}

MSG_CG_SAVE_ORDER msg_MSG_CG_SAVE_ORDER;

public object Init_MSG_CG_SAVE_ORDER()
{
msg_MSG_CG_SAVE_ORDER = new MSG_CG_SAVE_ORDER();
return msg_MSG_CG_SAVE_ORDER;
}
public object Get_MSG_CG_SAVE_ORDER()
{
return msg_MSG_CG_SAVE_ORDER;
}
public object New_MSG_CG_SAVE_ORDER()
{
return msg_MSG_CG_SAVE_ORDER;
}
public void OnResponse_MSG_CG_SAVE_ORDER(MemoryStream stream,out string msgName)
{
MSG_CG_SAVE_ORDER MSG_CG_SAVE_ORDER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_ORDER>(stream);
msgName = "MSG_CG_SAVE_ORDER";
Parser.Parse(MSG_CG_SAVE_ORDER);
}
public object Deserialize_MSG_CG_SAVE_ORDER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_ORDER>(stream);
}

MSG_CG_GET_RECHARGE_HISTORY msg_MSG_CG_GET_RECHARGE_HISTORY;

public object Init_MSG_CG_GET_RECHARGE_HISTORY()
{
msg_MSG_CG_GET_RECHARGE_HISTORY = new MSG_CG_GET_RECHARGE_HISTORY();
return msg_MSG_CG_GET_RECHARGE_HISTORY;
}
public object Get_MSG_CG_GET_RECHARGE_HISTORY()
{
return msg_MSG_CG_GET_RECHARGE_HISTORY;
}
public object New_MSG_CG_GET_RECHARGE_HISTORY()
{
return msg_MSG_CG_GET_RECHARGE_HISTORY;
}
public void OnResponse_MSG_CG_GET_RECHARGE_HISTORY(MemoryStream stream,out string msgName)
{
MSG_CG_GET_RECHARGE_HISTORY MSG_CG_GET_RECHARGE_HISTORY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RECHARGE_HISTORY>(stream);
msgName = "MSG_CG_GET_RECHARGE_HISTORY";
Parser.Parse(MSG_CG_GET_RECHARGE_HISTORY);
}
public object Deserialize_MSG_CG_GET_RECHARGE_HISTORY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RECHARGE_HISTORY>(stream);
}

MSG_CG_DELETE_RECHARGE_HISTORY msg_MSG_CG_DELETE_RECHARGE_HISTORY;

public object Init_MSG_CG_DELETE_RECHARGE_HISTORY()
{
msg_MSG_CG_DELETE_RECHARGE_HISTORY = new MSG_CG_DELETE_RECHARGE_HISTORY();
return msg_MSG_CG_DELETE_RECHARGE_HISTORY;
}
public object Get_MSG_CG_DELETE_RECHARGE_HISTORY()
{
return msg_MSG_CG_DELETE_RECHARGE_HISTORY;
}
public object New_MSG_CG_DELETE_RECHARGE_HISTORY()
{
return msg_MSG_CG_DELETE_RECHARGE_HISTORY;
}
public void OnResponse_MSG_CG_DELETE_RECHARGE_HISTORY(MemoryStream stream,out string msgName)
{
MSG_CG_DELETE_RECHARGE_HISTORY MSG_CG_DELETE_RECHARGE_HISTORY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DELETE_RECHARGE_HISTORY>(stream);
msgName = "MSG_CG_DELETE_RECHARGE_HISTORY";
Parser.Parse(MSG_CG_DELETE_RECHARGE_HISTORY);
}
public object Deserialize_MSG_CG_DELETE_RECHARGE_HISTORY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DELETE_RECHARGE_HISTORY>(stream);
}

MSG_CG_DEBUG_RECHARGE msg_MSG_CG_DEBUG_RECHARGE;

public object Init_MSG_CG_DEBUG_RECHARGE()
{
msg_MSG_CG_DEBUG_RECHARGE = new MSG_CG_DEBUG_RECHARGE();
return msg_MSG_CG_DEBUG_RECHARGE;
}
public object Get_MSG_CG_DEBUG_RECHARGE()
{
return msg_MSG_CG_DEBUG_RECHARGE;
}
public object New_MSG_CG_DEBUG_RECHARGE()
{
return msg_MSG_CG_DEBUG_RECHARGE;
}
public void OnResponse_MSG_CG_DEBUG_RECHARGE(MemoryStream stream,out string msgName)
{
MSG_CG_DEBUG_RECHARGE MSG_CG_DEBUG_RECHARGE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DEBUG_RECHARGE>(stream);
msgName = "MSG_CG_DEBUG_RECHARGE";
Parser.Parse(MSG_CG_DEBUG_RECHARGE);
}
public object Deserialize_MSG_CG_DEBUG_RECHARGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DEBUG_RECHARGE>(stream);
}

MSG_CG_BUY_RECHARGE_GIFT msg_MSG_CG_BUY_RECHARGE_GIFT;

public object Init_MSG_CG_BUY_RECHARGE_GIFT()
{
msg_MSG_CG_BUY_RECHARGE_GIFT = new MSG_CG_BUY_RECHARGE_GIFT();
return msg_MSG_CG_BUY_RECHARGE_GIFT;
}
public object Get_MSG_CG_BUY_RECHARGE_GIFT()
{
return msg_MSG_CG_BUY_RECHARGE_GIFT;
}
public object New_MSG_CG_BUY_RECHARGE_GIFT()
{
return msg_MSG_CG_BUY_RECHARGE_GIFT;
}
public void OnResponse_MSG_CG_BUY_RECHARGE_GIFT(MemoryStream stream,out string msgName)
{
MSG_CG_BUY_RECHARGE_GIFT MSG_CG_BUY_RECHARGE_GIFT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_RECHARGE_GIFT>(stream);
msgName = "MSG_CG_BUY_RECHARGE_GIFT";
Parser.Parse(MSG_CG_BUY_RECHARGE_GIFT);
}
public object Deserialize_MSG_CG_BUY_RECHARGE_GIFT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_RECHARGE_GIFT>(stream);
}

MSG_CG_RECEIVE_RECHARGE_REWARD msg_MSG_CG_RECEIVE_RECHARGE_REWARD;

public object Init_MSG_CG_RECEIVE_RECHARGE_REWARD()
{
msg_MSG_CG_RECEIVE_RECHARGE_REWARD = new MSG_CG_RECEIVE_RECHARGE_REWARD();
return msg_MSG_CG_RECEIVE_RECHARGE_REWARD;
}
public object Get_MSG_CG_RECEIVE_RECHARGE_REWARD()
{
return msg_MSG_CG_RECEIVE_RECHARGE_REWARD;
}
public object New_MSG_CG_RECEIVE_RECHARGE_REWARD()
{
return msg_MSG_CG_RECEIVE_RECHARGE_REWARD;
}
public void OnResponse_MSG_CG_RECEIVE_RECHARGE_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_RECEIVE_RECHARGE_REWARD MSG_CG_RECEIVE_RECHARGE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECEIVE_RECHARGE_REWARD>(stream);
msgName = "MSG_CG_RECEIVE_RECHARGE_REWARD";
Parser.Parse(MSG_CG_RECEIVE_RECHARGE_REWARD);
}
public object Deserialize_MSG_CG_RECEIVE_RECHARGE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECEIVE_RECHARGE_REWARD>(stream);
}

MSG_CG_USE_RECHARGE_TOKEN msg_MSG_CG_USE_RECHARGE_TOKEN;

public object Init_MSG_CG_USE_RECHARGE_TOKEN()
{
msg_MSG_CG_USE_RECHARGE_TOKEN = new MSG_CG_USE_RECHARGE_TOKEN();
return msg_MSG_CG_USE_RECHARGE_TOKEN;
}
public object Get_MSG_CG_USE_RECHARGE_TOKEN()
{
return msg_MSG_CG_USE_RECHARGE_TOKEN;
}
public object New_MSG_CG_USE_RECHARGE_TOKEN()
{
return msg_MSG_CG_USE_RECHARGE_TOKEN;
}
public void OnResponse_MSG_CG_USE_RECHARGE_TOKEN(MemoryStream stream,out string msgName)
{
MSG_CG_USE_RECHARGE_TOKEN MSG_CG_USE_RECHARGE_TOKEN = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USE_RECHARGE_TOKEN>(stream);
msgName = "MSG_CG_USE_RECHARGE_TOKEN";
Parser.Parse(MSG_CG_USE_RECHARGE_TOKEN);
}
public object Deserialize_MSG_CG_USE_RECHARGE_TOKEN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USE_RECHARGE_TOKEN>(stream);
}

MSG_CG_GET_ORDER_ID msg_MSG_CG_GET_ORDER_ID;

public object Init_MSG_CG_GET_ORDER_ID()
{
msg_MSG_CG_GET_ORDER_ID = new MSG_CG_GET_ORDER_ID();
return msg_MSG_CG_GET_ORDER_ID;
}
public object Get_MSG_CG_GET_ORDER_ID()
{
return msg_MSG_CG_GET_ORDER_ID;
}
public object New_MSG_CG_GET_ORDER_ID()
{
return msg_MSG_CG_GET_ORDER_ID;
}
public void OnResponse_MSG_CG_GET_ORDER_ID(MemoryStream stream,out string msgName)
{
MSG_CG_GET_ORDER_ID MSG_CG_GET_ORDER_ID = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_ORDER_ID>(stream);
msgName = "MSG_CG_GET_ORDER_ID";
Parser.Parse(MSG_CG_GET_ORDER_ID);
}
public object Deserialize_MSG_CG_GET_ORDER_ID(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_ORDER_ID>(stream);
}

MSG_CG_FRIEND_RECOMMEND msg_MSG_CG_FRIEND_RECOMMEND;

public object Init_MSG_CG_FRIEND_RECOMMEND()
{
msg_MSG_CG_FRIEND_RECOMMEND = new MSG_CG_FRIEND_RECOMMEND();
return msg_MSG_CG_FRIEND_RECOMMEND;
}
public object Get_MSG_CG_FRIEND_RECOMMEND()
{
return msg_MSG_CG_FRIEND_RECOMMEND;
}
public object New_MSG_CG_FRIEND_RECOMMEND()
{
return msg_MSG_CG_FRIEND_RECOMMEND;
}
public void OnResponse_MSG_CG_FRIEND_RECOMMEND(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_RECOMMEND MSG_CG_FRIEND_RECOMMEND = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_RECOMMEND>(stream);
msgName = "MSG_CG_FRIEND_RECOMMEND";
Parser.Parse(MSG_CG_FRIEND_RECOMMEND);
}
public object Deserialize_MSG_CG_FRIEND_RECOMMEND(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_RECOMMEND>(stream);
}

MSG_CG_FRIEND_SEARCH msg_MSG_CG_FRIEND_SEARCH;

public object Init_MSG_CG_FRIEND_SEARCH()
{
msg_MSG_CG_FRIEND_SEARCH = new MSG_CG_FRIEND_SEARCH();
return msg_MSG_CG_FRIEND_SEARCH;
}
public object Get_MSG_CG_FRIEND_SEARCH()
{
return msg_MSG_CG_FRIEND_SEARCH;
}
public object New_MSG_CG_FRIEND_SEARCH()
{
return msg_MSG_CG_FRIEND_SEARCH;
}
public void OnResponse_MSG_CG_FRIEND_SEARCH(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_SEARCH MSG_CG_FRIEND_SEARCH = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_SEARCH>(stream);
msgName = "MSG_CG_FRIEND_SEARCH";
Parser.Parse(MSG_CG_FRIEND_SEARCH);
}
public object Deserialize_MSG_CG_FRIEND_SEARCH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_SEARCH>(stream);
}

MSG_CG_FRIEND_ADD msg_MSG_CG_FRIEND_ADD;

public object Init_MSG_CG_FRIEND_ADD()
{
msg_MSG_CG_FRIEND_ADD = new MSG_CG_FRIEND_ADD();
return msg_MSG_CG_FRIEND_ADD;
}
public object Get_MSG_CG_FRIEND_ADD()
{
return msg_MSG_CG_FRIEND_ADD;
}
public object New_MSG_CG_FRIEND_ADD()
{
return msg_MSG_CG_FRIEND_ADD;
}
public void OnResponse_MSG_CG_FRIEND_ADD(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_ADD MSG_CG_FRIEND_ADD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_ADD>(stream);
msgName = "MSG_CG_FRIEND_ADD";
Parser.Parse(MSG_CG_FRIEND_ADD);
}
public object Deserialize_MSG_CG_FRIEND_ADD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_ADD>(stream);
}

MSG_CG_FRIEND_DELETE msg_MSG_CG_FRIEND_DELETE;

public object Init_MSG_CG_FRIEND_DELETE()
{
msg_MSG_CG_FRIEND_DELETE = new MSG_CG_FRIEND_DELETE();
return msg_MSG_CG_FRIEND_DELETE;
}
public object Get_MSG_CG_FRIEND_DELETE()
{
return msg_MSG_CG_FRIEND_DELETE;
}
public object New_MSG_CG_FRIEND_DELETE()
{
return msg_MSG_CG_FRIEND_DELETE;
}
public void OnResponse_MSG_CG_FRIEND_DELETE(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_DELETE MSG_CG_FRIEND_DELETE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_DELETE>(stream);
msgName = "MSG_CG_FRIEND_DELETE";
Parser.Parse(MSG_CG_FRIEND_DELETE);
}
public object Deserialize_MSG_CG_FRIEND_DELETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_DELETE>(stream);
}

MSG_CG_FRIEND_RECENT_LIST msg_MSG_CG_FRIEND_RECENT_LIST;

public object Init_MSG_CG_FRIEND_RECENT_LIST()
{
msg_MSG_CG_FRIEND_RECENT_LIST = new MSG_CG_FRIEND_RECENT_LIST();
return msg_MSG_CG_FRIEND_RECENT_LIST;
}
public object Get_MSG_CG_FRIEND_RECENT_LIST()
{
return msg_MSG_CG_FRIEND_RECENT_LIST;
}
public object New_MSG_CG_FRIEND_RECENT_LIST()
{
return msg_MSG_CG_FRIEND_RECENT_LIST;
}
public void OnResponse_MSG_CG_FRIEND_RECENT_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_RECENT_LIST MSG_CG_FRIEND_RECENT_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_RECENT_LIST>(stream);
msgName = "MSG_CG_FRIEND_RECENT_LIST";
Parser.Parse(MSG_CG_FRIEND_RECENT_LIST);
}
public object Deserialize_MSG_CG_FRIEND_RECENT_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_RECENT_LIST>(stream);
}

MSG_CG_FRIEND_BLACK_LIST msg_MSG_CG_FRIEND_BLACK_LIST;

public object Init_MSG_CG_FRIEND_BLACK_LIST()
{
msg_MSG_CG_FRIEND_BLACK_LIST = new MSG_CG_FRIEND_BLACK_LIST();
return msg_MSG_CG_FRIEND_BLACK_LIST;
}
public object Get_MSG_CG_FRIEND_BLACK_LIST()
{
return msg_MSG_CG_FRIEND_BLACK_LIST;
}
public object New_MSG_CG_FRIEND_BLACK_LIST()
{
return msg_MSG_CG_FRIEND_BLACK_LIST;
}
public void OnResponse_MSG_CG_FRIEND_BLACK_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_BLACK_LIST MSG_CG_FRIEND_BLACK_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_BLACK_LIST>(stream);
msgName = "MSG_CG_FRIEND_BLACK_LIST";
Parser.Parse(MSG_CG_FRIEND_BLACK_LIST);
}
public object Deserialize_MSG_CG_FRIEND_BLACK_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_BLACK_LIST>(stream);
}

MSG_CG_FRIEND_LIST msg_MSG_CG_FRIEND_LIST;

public object Init_MSG_CG_FRIEND_LIST()
{
msg_MSG_CG_FRIEND_LIST = new MSG_CG_FRIEND_LIST();
return msg_MSG_CG_FRIEND_LIST;
}
public object Get_MSG_CG_FRIEND_LIST()
{
return msg_MSG_CG_FRIEND_LIST;
}
public object New_MSG_CG_FRIEND_LIST()
{
return msg_MSG_CG_FRIEND_LIST;
}
public void OnResponse_MSG_CG_FRIEND_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_LIST MSG_CG_FRIEND_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_LIST>(stream);
msgName = "MSG_CG_FRIEND_LIST";
Parser.Parse(MSG_CG_FRIEND_LIST);
}
public object Deserialize_MSG_CG_FRIEND_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_LIST>(stream);
}

MSG_CG_FRIEND_BLACK_ADD msg_MSG_CG_FRIEND_BLACK_ADD;

public object Init_MSG_CG_FRIEND_BLACK_ADD()
{
msg_MSG_CG_FRIEND_BLACK_ADD = new MSG_CG_FRIEND_BLACK_ADD();
return msg_MSG_CG_FRIEND_BLACK_ADD;
}
public object Get_MSG_CG_FRIEND_BLACK_ADD()
{
return msg_MSG_CG_FRIEND_BLACK_ADD;
}
public object New_MSG_CG_FRIEND_BLACK_ADD()
{
return msg_MSG_CG_FRIEND_BLACK_ADD;
}
public void OnResponse_MSG_CG_FRIEND_BLACK_ADD(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_BLACK_ADD MSG_CG_FRIEND_BLACK_ADD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_BLACK_ADD>(stream);
msgName = "MSG_CG_FRIEND_BLACK_ADD";
Parser.Parse(MSG_CG_FRIEND_BLACK_ADD);
}
public object Deserialize_MSG_CG_FRIEND_BLACK_ADD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_BLACK_ADD>(stream);
}

MSG_CG_FRIEND_BLACK_DEL msg_MSG_CG_FRIEND_BLACK_DEL;

public object Init_MSG_CG_FRIEND_BLACK_DEL()
{
msg_MSG_CG_FRIEND_BLACK_DEL = new MSG_CG_FRIEND_BLACK_DEL();
return msg_MSG_CG_FRIEND_BLACK_DEL;
}
public object Get_MSG_CG_FRIEND_BLACK_DEL()
{
return msg_MSG_CG_FRIEND_BLACK_DEL;
}
public object New_MSG_CG_FRIEND_BLACK_DEL()
{
return msg_MSG_CG_FRIEND_BLACK_DEL;
}
public void OnResponse_MSG_CG_FRIEND_BLACK_DEL(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_BLACK_DEL MSG_CG_FRIEND_BLACK_DEL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_BLACK_DEL>(stream);
msgName = "MSG_CG_FRIEND_BLACK_DEL";
Parser.Parse(MSG_CG_FRIEND_BLACK_DEL);
}
public object Deserialize_MSG_CG_FRIEND_BLACK_DEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_BLACK_DEL>(stream);
}

MSG_CG_FRIEND_HEART_GIVE msg_MSG_CG_FRIEND_HEART_GIVE;

public object Init_MSG_CG_FRIEND_HEART_GIVE()
{
msg_MSG_CG_FRIEND_HEART_GIVE = new MSG_CG_FRIEND_HEART_GIVE();
return msg_MSG_CG_FRIEND_HEART_GIVE;
}
public object Get_MSG_CG_FRIEND_HEART_GIVE()
{
return msg_MSG_CG_FRIEND_HEART_GIVE;
}
public object New_MSG_CG_FRIEND_HEART_GIVE()
{
return msg_MSG_CG_FRIEND_HEART_GIVE;
}
public void OnResponse_MSG_CG_FRIEND_HEART_GIVE(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_HEART_GIVE MSG_CG_FRIEND_HEART_GIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_HEART_GIVE>(stream);
msgName = "MSG_CG_FRIEND_HEART_GIVE";
Parser.Parse(MSG_CG_FRIEND_HEART_GIVE);
}
public object Deserialize_MSG_CG_FRIEND_HEART_GIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_HEART_GIVE>(stream);
}

MSG_CG_FRIEND_HEART_COUNT_BUY msg_MSG_CG_FRIEND_HEART_COUNT_BUY;

public object Init_MSG_CG_FRIEND_HEART_COUNT_BUY()
{
msg_MSG_CG_FRIEND_HEART_COUNT_BUY = new MSG_CG_FRIEND_HEART_COUNT_BUY();
return msg_MSG_CG_FRIEND_HEART_COUNT_BUY;
}
public object Get_MSG_CG_FRIEND_HEART_COUNT_BUY()
{
return msg_MSG_CG_FRIEND_HEART_COUNT_BUY;
}
public object New_MSG_CG_FRIEND_HEART_COUNT_BUY()
{
return msg_MSG_CG_FRIEND_HEART_COUNT_BUY;
}
public void OnResponse_MSG_CG_FRIEND_HEART_COUNT_BUY(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_HEART_COUNT_BUY MSG_CG_FRIEND_HEART_COUNT_BUY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_HEART_COUNT_BUY>(stream);
msgName = "MSG_CG_FRIEND_HEART_COUNT_BUY";
Parser.Parse(MSG_CG_FRIEND_HEART_COUNT_BUY);
}
public object Deserialize_MSG_CG_FRIEND_HEART_COUNT_BUY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_HEART_COUNT_BUY>(stream);
}

MSG_CG_REPAY_FRIENDS_HEART msg_MSG_CG_REPAY_FRIENDS_HEART;

public object Init_MSG_CG_REPAY_FRIENDS_HEART()
{
msg_MSG_CG_REPAY_FRIENDS_HEART = new MSG_CG_REPAY_FRIENDS_HEART();
return msg_MSG_CG_REPAY_FRIENDS_HEART;
}
public object Get_MSG_CG_REPAY_FRIENDS_HEART()
{
return msg_MSG_CG_REPAY_FRIENDS_HEART;
}
public object New_MSG_CG_REPAY_FRIENDS_HEART()
{
return msg_MSG_CG_REPAY_FRIENDS_HEART;
}
public void OnResponse_MSG_CG_REPAY_FRIENDS_HEART(MemoryStream stream,out string msgName)
{
MSG_CG_REPAY_FRIENDS_HEART MSG_CG_REPAY_FRIENDS_HEART = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_REPAY_FRIENDS_HEART>(stream);
msgName = "MSG_CG_REPAY_FRIENDS_HEART";
Parser.Parse(MSG_CG_REPAY_FRIENDS_HEART);
}
public object Deserialize_MSG_CG_REPAY_FRIENDS_HEART(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_REPAY_FRIENDS_HEART>(stream);
}

MSG_CG_CREATE_GUILD msg_MSG_CG_CREATE_GUILD;

public object Init_MSG_CG_CREATE_GUILD()
{
msg_MSG_CG_CREATE_GUILD = new MSG_CG_CREATE_GUILD();
return msg_MSG_CG_CREATE_GUILD;
}
public object Get_MSG_CG_CREATE_GUILD()
{
return msg_MSG_CG_CREATE_GUILD;
}
public object New_MSG_CG_CREATE_GUILD()
{
return msg_MSG_CG_CREATE_GUILD;
}
public void OnResponse_MSG_CG_CREATE_GUILD(MemoryStream stream,out string msgName)
{
MSG_CG_CREATE_GUILD MSG_CG_CREATE_GUILD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CREATE_GUILD>(stream);
msgName = "MSG_CG_CREATE_GUILD";
Parser.Parse(MSG_CG_CREATE_GUILD);
}
public object Deserialize_MSG_CG_CREATE_GUILD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CREATE_GUILD>(stream);
}

MSG_CG_CHAT_REPORT msg_MSG_CG_CHAT_REPORT;

public object Init_MSG_CG_CHAT_REPORT()
{
msg_MSG_CG_CHAT_REPORT = new MSG_CG_CHAT_REPORT();
return msg_MSG_CG_CHAT_REPORT;
}
public object Get_MSG_CG_CHAT_REPORT()
{
return msg_MSG_CG_CHAT_REPORT;
}
public object New_MSG_CG_CHAT_REPORT()
{
return msg_MSG_CG_CHAT_REPORT;
}
public void OnResponse_MSG_CG_CHAT_REPORT(MemoryStream stream,out string msgName)
{
MSG_CG_CHAT_REPORT MSG_CG_CHAT_REPORT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAT_REPORT>(stream);
msgName = "MSG_CG_CHAT_REPORT";
Parser.Parse(MSG_CG_CHAT_REPORT);
}
public object Deserialize_MSG_CG_CHAT_REPORT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAT_REPORT>(stream);
}

MSG_CG_NEARBY_EMOJI msg_MSG_CG_NEARBY_EMOJI;

public object Init_MSG_CG_NEARBY_EMOJI()
{
msg_MSG_CG_NEARBY_EMOJI = new MSG_CG_NEARBY_EMOJI();
return msg_MSG_CG_NEARBY_EMOJI;
}
public object Get_MSG_CG_NEARBY_EMOJI()
{
return msg_MSG_CG_NEARBY_EMOJI;
}
public object New_MSG_CG_NEARBY_EMOJI()
{
return msg_MSG_CG_NEARBY_EMOJI;
}
public void OnResponse_MSG_CG_NEARBY_EMOJI(MemoryStream stream,out string msgName)
{
MSG_CG_NEARBY_EMOJI MSG_CG_NEARBY_EMOJI = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_NEARBY_EMOJI>(stream);
msgName = "MSG_CG_NEARBY_EMOJI";
Parser.Parse(MSG_CG_NEARBY_EMOJI);
}
public object Deserialize_MSG_CG_NEARBY_EMOJI(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_NEARBY_EMOJI>(stream);
}

MSG_CG_TIP_OFF msg_MSG_CG_TIP_OFF;

public object Init_MSG_CG_TIP_OFF()
{
msg_MSG_CG_TIP_OFF = new MSG_CG_TIP_OFF();
return msg_MSG_CG_TIP_OFF;
}
public object Get_MSG_CG_TIP_OFF()
{
return msg_MSG_CG_TIP_OFF;
}
public object New_MSG_CG_TIP_OFF()
{
return msg_MSG_CG_TIP_OFF;
}
public void OnResponse_MSG_CG_TIP_OFF(MemoryStream stream,out string msgName)
{
MSG_CG_TIP_OFF MSG_CG_TIP_OFF = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TIP_OFF>(stream);
msgName = "MSG_CG_TIP_OFF";
Parser.Parse(MSG_CG_TIP_OFF);
}
public object Deserialize_MSG_CG_TIP_OFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TIP_OFF>(stream);
}

MSG_CG_ACTIVITY_CHAT_BUBBLE msg_MSG_CG_ACTIVITY_CHAT_BUBBLE;

public object Init_MSG_CG_ACTIVITY_CHAT_BUBBLE()
{
msg_MSG_CG_ACTIVITY_CHAT_BUBBLE = new MSG_CG_ACTIVITY_CHAT_BUBBLE();
return msg_MSG_CG_ACTIVITY_CHAT_BUBBLE;
}
public object Get_MSG_CG_ACTIVITY_CHAT_BUBBLE()
{
return msg_MSG_CG_ACTIVITY_CHAT_BUBBLE;
}
public object New_MSG_CG_ACTIVITY_CHAT_BUBBLE()
{
return msg_MSG_CG_ACTIVITY_CHAT_BUBBLE;
}
public void OnResponse_MSG_CG_ACTIVITY_CHAT_BUBBLE(MemoryStream stream,out string msgName)
{
MSG_CG_ACTIVITY_CHAT_BUBBLE MSG_CG_ACTIVITY_CHAT_BUBBLE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVITY_CHAT_BUBBLE>(stream);
msgName = "MSG_CG_ACTIVITY_CHAT_BUBBLE";
Parser.Parse(MSG_CG_ACTIVITY_CHAT_BUBBLE);
}
public object Deserialize_MSG_CG_ACTIVITY_CHAT_BUBBLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVITY_CHAT_BUBBLE>(stream);
}

MSG_CG_USE_CHAT_TRUMPET msg_MSG_CG_USE_CHAT_TRUMPET;

public object Init_MSG_CG_USE_CHAT_TRUMPET()
{
msg_MSG_CG_USE_CHAT_TRUMPET = new MSG_CG_USE_CHAT_TRUMPET();
return msg_MSG_CG_USE_CHAT_TRUMPET;
}
public object Get_MSG_CG_USE_CHAT_TRUMPET()
{
return msg_MSG_CG_USE_CHAT_TRUMPET;
}
public object New_MSG_CG_USE_CHAT_TRUMPET()
{
return msg_MSG_CG_USE_CHAT_TRUMPET;
}
public void OnResponse_MSG_CG_USE_CHAT_TRUMPET(MemoryStream stream,out string msgName)
{
MSG_CG_USE_CHAT_TRUMPET MSG_CG_USE_CHAT_TRUMPET = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USE_CHAT_TRUMPET>(stream);
msgName = "MSG_CG_USE_CHAT_TRUMPET";
Parser.Parse(MSG_CG_USE_CHAT_TRUMPET);
}
public object Deserialize_MSG_CG_USE_CHAT_TRUMPET(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USE_CHAT_TRUMPET>(stream);
}

MSG_CG_CHAT msg_MSG_CG_CHAT;

public object Init_MSG_CG_CHAT()
{
msg_MSG_CG_CHAT = new MSG_CG_CHAT();
return msg_MSG_CG_CHAT;
}
public object Get_MSG_CG_CHAT()
{
return msg_MSG_CG_CHAT;
}
public object New_MSG_CG_CHAT()
{
return msg_MSG_CG_CHAT;
}
public void OnResponse_MSG_CG_CHAT(MemoryStream stream,out string msgName)
{
MSG_CG_CHAT MSG_CG_CHAT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAT>(stream);
msgName = "MSG_CG_CHAT";
Parser.Parse(MSG_CG_CHAT);
}
public object Deserialize_MSG_CG_CHAT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAT>(stream);
}

MSG_CG_CHECK_CHATLIMIT msg_MSG_CG_CHECK_CHATLIMIT;

public object Init_MSG_CG_CHECK_CHATLIMIT()
{
msg_MSG_CG_CHECK_CHATLIMIT = new MSG_CG_CHECK_CHATLIMIT();
return msg_MSG_CG_CHECK_CHATLIMIT;
}
public object Get_MSG_CG_CHECK_CHATLIMIT()
{
return msg_MSG_CG_CHECK_CHATLIMIT;
}
public object New_MSG_CG_CHECK_CHATLIMIT()
{
return msg_MSG_CG_CHECK_CHATLIMIT;
}
public void OnResponse_MSG_CG_CHECK_CHATLIMIT(MemoryStream stream,out string msgName)
{
MSG_CG_CHECK_CHATLIMIT MSG_CG_CHECK_CHATLIMIT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHECK_CHATLIMIT>(stream);
msgName = "MSG_CG_CHECK_CHATLIMIT";
Parser.Parse(MSG_CG_CHECK_CHATLIMIT);
}
public object Deserialize_MSG_CG_CHECK_CHATLIMIT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHECK_CHATLIMIT>(stream);
}

MSG_CG_BUY_TRUMPET msg_MSG_CG_BUY_TRUMPET;

public object Init_MSG_CG_BUY_TRUMPET()
{
msg_MSG_CG_BUY_TRUMPET = new MSG_CG_BUY_TRUMPET();
return msg_MSG_CG_BUY_TRUMPET;
}
public object Get_MSG_CG_BUY_TRUMPET()
{
return msg_MSG_CG_BUY_TRUMPET;
}
public object New_MSG_CG_BUY_TRUMPET()
{
return msg_MSG_CG_BUY_TRUMPET;
}
public void OnResponse_MSG_CG_BUY_TRUMPET(MemoryStream stream,out string msgName)
{
MSG_CG_BUY_TRUMPET MSG_CG_BUY_TRUMPET = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_TRUMPET>(stream);
msgName = "MSG_CG_BUY_TRUMPET";
Parser.Parse(MSG_CG_BUY_TRUMPET);
}
public object Deserialize_MSG_CG_BUY_TRUMPET(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_TRUMPET>(stream);
}

MSG_CG_CLEAR_BUBBLE_REDPOINT msg_MSG_CG_CLEAR_BUBBLE_REDPOINT;

public object Init_MSG_CG_CLEAR_BUBBLE_REDPOINT()
{
msg_MSG_CG_CLEAR_BUBBLE_REDPOINT = new MSG_CG_CLEAR_BUBBLE_REDPOINT();
return msg_MSG_CG_CLEAR_BUBBLE_REDPOINT;
}
public object Get_MSG_CG_CLEAR_BUBBLE_REDPOINT()
{
return msg_MSG_CG_CLEAR_BUBBLE_REDPOINT;
}
public object New_MSG_CG_CLEAR_BUBBLE_REDPOINT()
{
return msg_MSG_CG_CLEAR_BUBBLE_REDPOINT;
}
public void OnResponse_MSG_CG_CLEAR_BUBBLE_REDPOINT(MemoryStream stream,out string msgName)
{
MSG_CG_CLEAR_BUBBLE_REDPOINT MSG_CG_CLEAR_BUBBLE_REDPOINT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CLEAR_BUBBLE_REDPOINT>(stream);
msgName = "MSG_CG_CLEAR_BUBBLE_REDPOINT";
Parser.Parse(MSG_CG_CLEAR_BUBBLE_REDPOINT);
}
public object Deserialize_MSG_CG_CLEAR_BUBBLE_REDPOINT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CLEAR_BUBBLE_REDPOINT>(stream);
}

MSG_CG_TASK_COMPLETE msg_MSG_CG_TASK_COMPLETE;

public object Init_MSG_CG_TASK_COMPLETE()
{
msg_MSG_CG_TASK_COMPLETE = new MSG_CG_TASK_COMPLETE();
return msg_MSG_CG_TASK_COMPLETE;
}
public object Get_MSG_CG_TASK_COMPLETE()
{
return msg_MSG_CG_TASK_COMPLETE;
}
public object New_MSG_CG_TASK_COMPLETE()
{
return msg_MSG_CG_TASK_COMPLETE;
}
public void OnResponse_MSG_CG_TASK_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_CG_TASK_COMPLETE MSG_CG_TASK_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASK_COMPLETE>(stream);
msgName = "MSG_CG_TASK_COMPLETE";
Parser.Parse(MSG_CG_TASK_COMPLETE);
}
public object Deserialize_MSG_CG_TASK_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASK_COMPLETE>(stream);
}

MSG_CG_TASK_COLLECT msg_MSG_CG_TASK_COLLECT;

public object Init_MSG_CG_TASK_COLLECT()
{
msg_MSG_CG_TASK_COLLECT = new MSG_CG_TASK_COLLECT();
return msg_MSG_CG_TASK_COLLECT;
}
public object Get_MSG_CG_TASK_COLLECT()
{
return msg_MSG_CG_TASK_COLLECT;
}
public object New_MSG_CG_TASK_COLLECT()
{
return msg_MSG_CG_TASK_COLLECT;
}
public void OnResponse_MSG_CG_TASK_COLLECT(MemoryStream stream,out string msgName)
{
MSG_CG_TASK_COLLECT MSG_CG_TASK_COLLECT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASK_COLLECT>(stream);
msgName = "MSG_CG_TASK_COLLECT";
Parser.Parse(MSG_CG_TASK_COLLECT);
}
public object Deserialize_MSG_CG_TASK_COLLECT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASK_COLLECT>(stream);
}

MSG_CG_TASK_SELECT msg_MSG_CG_TASK_SELECT;

public object Init_MSG_CG_TASK_SELECT()
{
msg_MSG_CG_TASK_SELECT = new MSG_CG_TASK_SELECT();
return msg_MSG_CG_TASK_SELECT;
}
public object Get_MSG_CG_TASK_SELECT()
{
return msg_MSG_CG_TASK_SELECT;
}
public object New_MSG_CG_TASK_SELECT()
{
return msg_MSG_CG_TASK_SELECT;
}
public void OnResponse_MSG_CG_TASK_SELECT(MemoryStream stream,out string msgName)
{
MSG_CG_TASK_SELECT MSG_CG_TASK_SELECT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASK_SELECT>(stream);
msgName = "MSG_CG_TASK_SELECT";
Parser.Parse(MSG_CG_TASK_SELECT);
}
public object Deserialize_MSG_CG_TASK_SELECT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASK_SELECT>(stream);
}

MSG_CG_TASKFLY_FLY_DONE msg_MSG_CG_TASKFLY_FLY_DONE;

public object Init_MSG_CG_TASKFLY_FLY_DONE()
{
msg_MSG_CG_TASKFLY_FLY_DONE = new MSG_CG_TASKFLY_FLY_DONE();
return msg_MSG_CG_TASKFLY_FLY_DONE;
}
public object Get_MSG_CG_TASKFLY_FLY_DONE()
{
return msg_MSG_CG_TASKFLY_FLY_DONE;
}
public object New_MSG_CG_TASKFLY_FLY_DONE()
{
return msg_MSG_CG_TASKFLY_FLY_DONE;
}
public void OnResponse_MSG_CG_TASKFLY_FLY_DONE(MemoryStream stream,out string msgName)
{
MSG_CG_TASKFLY_FLY_DONE MSG_CG_TASKFLY_FLY_DONE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASKFLY_FLY_DONE>(stream);
msgName = "MSG_CG_TASKFLY_FLY_DONE";
Parser.Parse(MSG_CG_TASKFLY_FLY_DONE);
}
public object Deserialize_MSG_CG_TASKFLY_FLY_DONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASKFLY_FLY_DONE>(stream);
}

MSG_CG_TASKFLY_STARTPATHFINDING msg_MSG_CG_TASKFLY_STARTPATHFINDING;

public object Init_MSG_CG_TASKFLY_STARTPATHFINDING()
{
msg_MSG_CG_TASKFLY_STARTPATHFINDING = new MSG_CG_TASKFLY_STARTPATHFINDING();
return msg_MSG_CG_TASKFLY_STARTPATHFINDING;
}
public object Get_MSG_CG_TASKFLY_STARTPATHFINDING()
{
return msg_MSG_CG_TASKFLY_STARTPATHFINDING;
}
public object New_MSG_CG_TASKFLY_STARTPATHFINDING()
{
return msg_MSG_CG_TASKFLY_STARTPATHFINDING;
}
public void OnResponse_MSG_CG_TASKFLY_STARTPATHFINDING(MemoryStream stream,out string msgName)
{
MSG_CG_TASKFLY_STARTPATHFINDING MSG_CG_TASKFLY_STARTPATHFINDING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASKFLY_STARTPATHFINDING>(stream);
msgName = "MSG_CG_TASKFLY_STARTPATHFINDING";
Parser.Parse(MSG_CG_TASKFLY_STARTPATHFINDING);
}
public object Deserialize_MSG_CG_TASKFLY_STARTPATHFINDING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASKFLY_STARTPATHFINDING>(stream);
}

MSG_CG_TASK_MAKE msg_MSG_CG_TASK_MAKE;

public object Init_MSG_CG_TASK_MAKE()
{
msg_MSG_CG_TASK_MAKE = new MSG_CG_TASK_MAKE();
return msg_MSG_CG_TASK_MAKE;
}
public object Get_MSG_CG_TASK_MAKE()
{
return msg_MSG_CG_TASK_MAKE;
}
public object New_MSG_CG_TASK_MAKE()
{
return msg_MSG_CG_TASK_MAKE;
}
public void OnResponse_MSG_CG_TASK_MAKE(MemoryStream stream,out string msgName)
{
MSG_CG_TASK_MAKE MSG_CG_TASK_MAKE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASK_MAKE>(stream);
msgName = "MSG_CG_TASK_MAKE";
Parser.Parse(MSG_CG_TASK_MAKE);
}
public object Deserialize_MSG_CG_TASK_MAKE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TASK_MAKE>(stream);
}

MSG_CG_OPENE_EMAIL_TASK msg_MSG_CG_OPENE_EMAIL_TASK;

public object Init_MSG_CG_OPENE_EMAIL_TASK()
{
msg_MSG_CG_OPENE_EMAIL_TASK = new MSG_CG_OPENE_EMAIL_TASK();
return msg_MSG_CG_OPENE_EMAIL_TASK;
}
public object Get_MSG_CG_OPENE_EMAIL_TASK()
{
return msg_MSG_CG_OPENE_EMAIL_TASK;
}
public object New_MSG_CG_OPENE_EMAIL_TASK()
{
return msg_MSG_CG_OPENE_EMAIL_TASK;
}
public void OnResponse_MSG_CG_OPENE_EMAIL_TASK(MemoryStream stream,out string msgName)
{
MSG_CG_OPENE_EMAIL_TASK MSG_CG_OPENE_EMAIL_TASK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_OPENE_EMAIL_TASK>(stream);
msgName = "MSG_CG_OPENE_EMAIL_TASK";
Parser.Parse(MSG_CG_OPENE_EMAIL_TASK);
}
public object Deserialize_MSG_CG_OPENE_EMAIL_TASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_OPENE_EMAIL_TASK>(stream);
}

MSG_CG_ACTIVITY_COMPLETE msg_MSG_CG_ACTIVITY_COMPLETE;

public object Init_MSG_CG_ACTIVITY_COMPLETE()
{
msg_MSG_CG_ACTIVITY_COMPLETE = new MSG_CG_ACTIVITY_COMPLETE();
return msg_MSG_CG_ACTIVITY_COMPLETE;
}
public object Get_MSG_CG_ACTIVITY_COMPLETE()
{
return msg_MSG_CG_ACTIVITY_COMPLETE;
}
public object New_MSG_CG_ACTIVITY_COMPLETE()
{
return msg_MSG_CG_ACTIVITY_COMPLETE;
}
public void OnResponse_MSG_CG_ACTIVITY_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_CG_ACTIVITY_COMPLETE MSG_CG_ACTIVITY_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVITY_COMPLETE>(stream);
msgName = "MSG_CG_ACTIVITY_COMPLETE";
Parser.Parse(MSG_CG_ACTIVITY_COMPLETE);
}
public object Deserialize_MSG_CG_ACTIVITY_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVITY_COMPLETE>(stream);
}

MSG_CG_ACTIVITY_TYPE_COMPLETE msg_MSG_CG_ACTIVITY_TYPE_COMPLETE;

public object Init_MSG_CG_ACTIVITY_TYPE_COMPLETE()
{
msg_MSG_CG_ACTIVITY_TYPE_COMPLETE = new MSG_CG_ACTIVITY_TYPE_COMPLETE();
return msg_MSG_CG_ACTIVITY_TYPE_COMPLETE;
}
public object Get_MSG_CG_ACTIVITY_TYPE_COMPLETE()
{
return msg_MSG_CG_ACTIVITY_TYPE_COMPLETE;
}
public object New_MSG_CG_ACTIVITY_TYPE_COMPLETE()
{
return msg_MSG_CG_ACTIVITY_TYPE_COMPLETE;
}
public void OnResponse_MSG_CG_ACTIVITY_TYPE_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_CG_ACTIVITY_TYPE_COMPLETE MSG_CG_ACTIVITY_TYPE_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVITY_TYPE_COMPLETE>(stream);
msgName = "MSG_CG_ACTIVITY_TYPE_COMPLETE";
Parser.Parse(MSG_CG_ACTIVITY_TYPE_COMPLETE);
}
public object Deserialize_MSG_CG_ACTIVITY_TYPE_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVITY_TYPE_COMPLETE>(stream);
}

MSG_CG_ACTIVITY_RELATED_COMPLETE msg_MSG_CG_ACTIVITY_RELATED_COMPLETE;

public object Init_MSG_CG_ACTIVITY_RELATED_COMPLETE()
{
msg_MSG_CG_ACTIVITY_RELATED_COMPLETE = new MSG_CG_ACTIVITY_RELATED_COMPLETE();
return msg_MSG_CG_ACTIVITY_RELATED_COMPLETE;
}
public object Get_MSG_CG_ACTIVITY_RELATED_COMPLETE()
{
return msg_MSG_CG_ACTIVITY_RELATED_COMPLETE;
}
public object New_MSG_CG_ACTIVITY_RELATED_COMPLETE()
{
return msg_MSG_CG_ACTIVITY_RELATED_COMPLETE;
}
public void OnResponse_MSG_CG_ACTIVITY_RELATED_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_CG_ACTIVITY_RELATED_COMPLETE MSG_CG_ACTIVITY_RELATED_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVITY_RELATED_COMPLETE>(stream);
msgName = "MSG_CG_ACTIVITY_RELATED_COMPLETE";
Parser.Parse(MSG_CG_ACTIVITY_RELATED_COMPLETE);
}
public object Deserialize_MSG_CG_ACTIVITY_RELATED_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVITY_RELATED_COMPLETE>(stream);
}

MSG_CG_SHOW_PLAYER msg_MSG_CG_SHOW_PLAYER;

public object Init_MSG_CG_SHOW_PLAYER()
{
msg_MSG_CG_SHOW_PLAYER = new MSG_CG_SHOW_PLAYER();
return msg_MSG_CG_SHOW_PLAYER;
}
public object Get_MSG_CG_SHOW_PLAYER()
{
return msg_MSG_CG_SHOW_PLAYER;
}
public object New_MSG_CG_SHOW_PLAYER()
{
return msg_MSG_CG_SHOW_PLAYER;
}
public void OnResponse_MSG_CG_SHOW_PLAYER(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_PLAYER MSG_CG_SHOW_PLAYER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_PLAYER>(stream);
msgName = "MSG_CG_SHOW_PLAYER";
Parser.Parse(MSG_CG_SHOW_PLAYER);
}
public object Deserialize_MSG_CG_SHOW_PLAYER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_PLAYER>(stream);
}

MSG_CG_CHANGE_NAME msg_MSG_CG_CHANGE_NAME;

public object Init_MSG_CG_CHANGE_NAME()
{
msg_MSG_CG_CHANGE_NAME = new MSG_CG_CHANGE_NAME();
return msg_MSG_CG_CHANGE_NAME;
}
public object Get_MSG_CG_CHANGE_NAME()
{
return msg_MSG_CG_CHANGE_NAME;
}
public object New_MSG_CG_CHANGE_NAME()
{
return msg_MSG_CG_CHANGE_NAME;
}
public void OnResponse_MSG_CG_CHANGE_NAME(MemoryStream stream,out string msgName)
{
MSG_CG_CHANGE_NAME MSG_CG_CHANGE_NAME = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHANGE_NAME>(stream);
msgName = "MSG_CG_CHANGE_NAME";
Parser.Parse(MSG_CG_CHANGE_NAME);
}
public object Deserialize_MSG_CG_CHANGE_NAME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHANGE_NAME>(stream);
}

MSG_CG_SHOW_FACEICON msg_MSG_CG_SHOW_FACEICON;

public object Init_MSG_CG_SHOW_FACEICON()
{
msg_MSG_CG_SHOW_FACEICON = new MSG_CG_SHOW_FACEICON();
return msg_MSG_CG_SHOW_FACEICON;
}
public object Get_MSG_CG_SHOW_FACEICON()
{
return msg_MSG_CG_SHOW_FACEICON;
}
public object New_MSG_CG_SHOW_FACEICON()
{
return msg_MSG_CG_SHOW_FACEICON;
}
public void OnResponse_MSG_CG_SHOW_FACEICON(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_FACEICON MSG_CG_SHOW_FACEICON = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_FACEICON>(stream);
msgName = "MSG_CG_SHOW_FACEICON";
Parser.Parse(MSG_CG_SHOW_FACEICON);
}
public object Deserialize_MSG_CG_SHOW_FACEICON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_FACEICON>(stream);
}

MSG_CG_SHOW_FACEJPG msg_MSG_CG_SHOW_FACEJPG;

public object Init_MSG_CG_SHOW_FACEJPG()
{
msg_MSG_CG_SHOW_FACEJPG = new MSG_CG_SHOW_FACEJPG();
return msg_MSG_CG_SHOW_FACEJPG;
}
public object Get_MSG_CG_SHOW_FACEJPG()
{
return msg_MSG_CG_SHOW_FACEJPG;
}
public object New_MSG_CG_SHOW_FACEJPG()
{
return msg_MSG_CG_SHOW_FACEJPG;
}
public void OnResponse_MSG_CG_SHOW_FACEJPG(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_FACEJPG MSG_CG_SHOW_FACEJPG = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_FACEJPG>(stream);
msgName = "MSG_CG_SHOW_FACEJPG";
Parser.Parse(MSG_CG_SHOW_FACEJPG);
}
public object Deserialize_MSG_CG_SHOW_FACEJPG(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_FACEJPG>(stream);
}

MSG_CG_SET_SEX msg_MSG_CG_SET_SEX;

public object Init_MSG_CG_SET_SEX()
{
msg_MSG_CG_SET_SEX = new MSG_CG_SET_SEX();
return msg_MSG_CG_SET_SEX;
}
public object Get_MSG_CG_SET_SEX()
{
return msg_MSG_CG_SET_SEX;
}
public object New_MSG_CG_SET_SEX()
{
return msg_MSG_CG_SET_SEX;
}
public void OnResponse_MSG_CG_SET_SEX(MemoryStream stream,out string msgName)
{
MSG_CG_SET_SEX MSG_CG_SET_SEX = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SET_SEX>(stream);
msgName = "MSG_CG_SET_SEX";
Parser.Parse(MSG_CG_SET_SEX);
}
public object Deserialize_MSG_CG_SET_SEX(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SET_SEX>(stream);
}

MSG_CG_SET_BIRTHDAY msg_MSG_CG_SET_BIRTHDAY;

public object Init_MSG_CG_SET_BIRTHDAY()
{
msg_MSG_CG_SET_BIRTHDAY = new MSG_CG_SET_BIRTHDAY();
return msg_MSG_CG_SET_BIRTHDAY;
}
public object Get_MSG_CG_SET_BIRTHDAY()
{
return msg_MSG_CG_SET_BIRTHDAY;
}
public object New_MSG_CG_SET_BIRTHDAY()
{
return msg_MSG_CG_SET_BIRTHDAY;
}
public void OnResponse_MSG_CG_SET_BIRTHDAY(MemoryStream stream,out string msgName)
{
MSG_CG_SET_BIRTHDAY MSG_CG_SET_BIRTHDAY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SET_BIRTHDAY>(stream);
msgName = "MSG_CG_SET_BIRTHDAY";
Parser.Parse(MSG_CG_SET_BIRTHDAY);
}
public object Deserialize_MSG_CG_SET_BIRTHDAY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SET_BIRTHDAY>(stream);
}

MSG_CG_SET_SIGNATURE msg_MSG_CG_SET_SIGNATURE;

public object Init_MSG_CG_SET_SIGNATURE()
{
msg_MSG_CG_SET_SIGNATURE = new MSG_CG_SET_SIGNATURE();
return msg_MSG_CG_SET_SIGNATURE;
}
public object Get_MSG_CG_SET_SIGNATURE()
{
return msg_MSG_CG_SET_SIGNATURE;
}
public object New_MSG_CG_SET_SIGNATURE()
{
return msg_MSG_CG_SET_SIGNATURE;
}
public void OnResponse_MSG_CG_SET_SIGNATURE(MemoryStream stream,out string msgName)
{
MSG_CG_SET_SIGNATURE MSG_CG_SET_SIGNATURE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SET_SIGNATURE>(stream);
msgName = "MSG_CG_SET_SIGNATURE";
Parser.Parse(MSG_CG_SET_SIGNATURE);
}
public object Deserialize_MSG_CG_SET_SIGNATURE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SET_SIGNATURE>(stream);
}

MSG_CG_SHOW_VOICE msg_MSG_CG_SHOW_VOICE;

public object Init_MSG_CG_SHOW_VOICE()
{
msg_MSG_CG_SHOW_VOICE = new MSG_CG_SHOW_VOICE();
return msg_MSG_CG_SHOW_VOICE;
}
public object Get_MSG_CG_SHOW_VOICE()
{
return msg_MSG_CG_SHOW_VOICE;
}
public object New_MSG_CG_SHOW_VOICE()
{
return msg_MSG_CG_SHOW_VOICE;
}
public void OnResponse_MSG_CG_SHOW_VOICE(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_VOICE MSG_CG_SHOW_VOICE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_VOICE>(stream);
msgName = "MSG_CG_SHOW_VOICE";
Parser.Parse(MSG_CG_SHOW_VOICE);
}
public object Deserialize_MSG_CG_SHOW_VOICE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_VOICE>(stream);
}

MSG_CG_PRESENT_GIFT msg_MSG_CG_PRESENT_GIFT;

public object Init_MSG_CG_PRESENT_GIFT()
{
msg_MSG_CG_PRESENT_GIFT = new MSG_CG_PRESENT_GIFT();
return msg_MSG_CG_PRESENT_GIFT;
}
public object Get_MSG_CG_PRESENT_GIFT()
{
return msg_MSG_CG_PRESENT_GIFT;
}
public object New_MSG_CG_PRESENT_GIFT()
{
return msg_MSG_CG_PRESENT_GIFT;
}
public void OnResponse_MSG_CG_PRESENT_GIFT(MemoryStream stream,out string msgName)
{
MSG_CG_PRESENT_GIFT MSG_CG_PRESENT_GIFT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_PRESENT_GIFT>(stream);
msgName = "MSG_CG_PRESENT_GIFT";
Parser.Parse(MSG_CG_PRESENT_GIFT);
}
public object Deserialize_MSG_CG_PRESENT_GIFT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_PRESENT_GIFT>(stream);
}

MSG_CG_GET_GIFTRECORD msg_MSG_CG_GET_GIFTRECORD;

public object Init_MSG_CG_GET_GIFTRECORD()
{
msg_MSG_CG_GET_GIFTRECORD = new MSG_CG_GET_GIFTRECORD();
return msg_MSG_CG_GET_GIFTRECORD;
}
public object Get_MSG_CG_GET_GIFTRECORD()
{
return msg_MSG_CG_GET_GIFTRECORD;
}
public object New_MSG_CG_GET_GIFTRECORD()
{
return msg_MSG_CG_GET_GIFTRECORD;
}
public void OnResponse_MSG_CG_GET_GIFTRECORD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_GIFTRECORD MSG_CG_GET_GIFTRECORD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_GIFTRECORD>(stream);
msgName = "MSG_CG_GET_GIFTRECORD";
Parser.Parse(MSG_CG_GET_GIFTRECORD);
}
public object Deserialize_MSG_CG_GET_GIFTRECORD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_GIFTRECORD>(stream);
}

MSG_CG_SET_SOCIAL_NUM msg_MSG_CG_SET_SOCIAL_NUM;

public object Init_MSG_CG_SET_SOCIAL_NUM()
{
msg_MSG_CG_SET_SOCIAL_NUM = new MSG_CG_SET_SOCIAL_NUM();
return msg_MSG_CG_SET_SOCIAL_NUM;
}
public object Get_MSG_CG_SET_SOCIAL_NUM()
{
return msg_MSG_CG_SET_SOCIAL_NUM;
}
public object New_MSG_CG_SET_SOCIAL_NUM()
{
return msg_MSG_CG_SET_SOCIAL_NUM;
}
public void OnResponse_MSG_CG_SET_SOCIAL_NUM(MemoryStream stream,out string msgName)
{
MSG_CG_SET_SOCIAL_NUM MSG_CG_SET_SOCIAL_NUM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SET_SOCIAL_NUM>(stream);
msgName = "MSG_CG_SET_SOCIAL_NUM";
Parser.Parse(MSG_CG_SET_SOCIAL_NUM);
}
public object Deserialize_MSG_CG_SET_SOCIAL_NUM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SET_SOCIAL_NUM>(stream);
}

MSG_CG_GET_SOCIAL_NUM msg_MSG_CG_GET_SOCIAL_NUM;

public object Init_MSG_CG_GET_SOCIAL_NUM()
{
msg_MSG_CG_GET_SOCIAL_NUM = new MSG_CG_GET_SOCIAL_NUM();
return msg_MSG_CG_GET_SOCIAL_NUM;
}
public object Get_MSG_CG_GET_SOCIAL_NUM()
{
return msg_MSG_CG_GET_SOCIAL_NUM;
}
public object New_MSG_CG_GET_SOCIAL_NUM()
{
return msg_MSG_CG_GET_SOCIAL_NUM;
}
public void OnResponse_MSG_CG_GET_SOCIAL_NUM(MemoryStream stream,out string msgName)
{
MSG_CG_GET_SOCIAL_NUM MSG_CG_GET_SOCIAL_NUM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_SOCIAL_NUM>(stream);
msgName = "MSG_CG_GET_SOCIAL_NUM";
Parser.Parse(MSG_CG_GET_SOCIAL_NUM);
}
public object Deserialize_MSG_CG_GET_SOCIAL_NUM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_SOCIAL_NUM>(stream);
}

MSG_CG_SHOW_CAREER msg_MSG_CG_SHOW_CAREER;

public object Init_MSG_CG_SHOW_CAREER()
{
msg_MSG_CG_SHOW_CAREER = new MSG_CG_SHOW_CAREER();
return msg_MSG_CG_SHOW_CAREER;
}
public object Get_MSG_CG_SHOW_CAREER()
{
return msg_MSG_CG_SHOW_CAREER;
}
public object New_MSG_CG_SHOW_CAREER()
{
return msg_MSG_CG_SHOW_CAREER;
}
public void OnResponse_MSG_CG_SHOW_CAREER(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_CAREER MSG_CG_SHOW_CAREER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CAREER>(stream);
msgName = "MSG_CG_SHOW_CAREER";
Parser.Parse(MSG_CG_SHOW_CAREER);
}
public object Deserialize_MSG_CG_SHOW_CAREER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CAREER>(stream);
}

MSG_CG_GET_RANKING_FRIEND_LIST msg_MSG_CG_GET_RANKING_FRIEND_LIST;

public object Init_MSG_CG_GET_RANKING_FRIEND_LIST()
{
msg_MSG_CG_GET_RANKING_FRIEND_LIST = new MSG_CG_GET_RANKING_FRIEND_LIST();
return msg_MSG_CG_GET_RANKING_FRIEND_LIST;
}
public object Get_MSG_CG_GET_RANKING_FRIEND_LIST()
{
return msg_MSG_CG_GET_RANKING_FRIEND_LIST;
}
public object New_MSG_CG_GET_RANKING_FRIEND_LIST()
{
return msg_MSG_CG_GET_RANKING_FRIEND_LIST;
}
public void OnResponse_MSG_CG_GET_RANKING_FRIEND_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_GET_RANKING_FRIEND_LIST MSG_CG_GET_RANKING_FRIEND_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANKING_FRIEND_LIST>(stream);
msgName = "MSG_CG_GET_RANKING_FRIEND_LIST";
Parser.Parse(MSG_CG_GET_RANKING_FRIEND_LIST);
}
public object Deserialize_MSG_CG_GET_RANKING_FRIEND_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANKING_FRIEND_LIST>(stream);
}

MSG_CG_GET_RANKING_ALL_LIST msg_MSG_CG_GET_RANKING_ALL_LIST;

public object Init_MSG_CG_GET_RANKING_ALL_LIST()
{
msg_MSG_CG_GET_RANKING_ALL_LIST = new MSG_CG_GET_RANKING_ALL_LIST();
return msg_MSG_CG_GET_RANKING_ALL_LIST;
}
public object Get_MSG_CG_GET_RANKING_ALL_LIST()
{
return msg_MSG_CG_GET_RANKING_ALL_LIST;
}
public object New_MSG_CG_GET_RANKING_ALL_LIST()
{
return msg_MSG_CG_GET_RANKING_ALL_LIST;
}
public void OnResponse_MSG_CG_GET_RANKING_ALL_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_GET_RANKING_ALL_LIST MSG_CG_GET_RANKING_ALL_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANKING_ALL_LIST>(stream);
msgName = "MSG_CG_GET_RANKING_ALL_LIST";
Parser.Parse(MSG_CG_GET_RANKING_ALL_LIST);
}
public object Deserialize_MSG_CG_GET_RANKING_ALL_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANKING_ALL_LIST>(stream);
}

MSG_CG_GET_RANKING_NEARBY_LIST msg_MSG_CG_GET_RANKING_NEARBY_LIST;

public object Init_MSG_CG_GET_RANKING_NEARBY_LIST()
{
msg_MSG_CG_GET_RANKING_NEARBY_LIST = new MSG_CG_GET_RANKING_NEARBY_LIST();
return msg_MSG_CG_GET_RANKING_NEARBY_LIST;
}
public object Get_MSG_CG_GET_RANKING_NEARBY_LIST()
{
return msg_MSG_CG_GET_RANKING_NEARBY_LIST;
}
public object New_MSG_CG_GET_RANKING_NEARBY_LIST()
{
return msg_MSG_CG_GET_RANKING_NEARBY_LIST;
}
public void OnResponse_MSG_CG_GET_RANKING_NEARBY_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_GET_RANKING_NEARBY_LIST MSG_CG_GET_RANKING_NEARBY_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANKING_NEARBY_LIST>(stream);
msgName = "MSG_CG_GET_RANKING_NEARBY_LIST";
Parser.Parse(MSG_CG_GET_RANKING_NEARBY_LIST);
}
public object Deserialize_MSG_CG_GET_RANKING_NEARBY_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANKING_NEARBY_LIST>(stream);
}

MSG_CG_CHANGE_TITLE msg_MSG_CG_CHANGE_TITLE;

public object Init_MSG_CG_CHANGE_TITLE()
{
msg_MSG_CG_CHANGE_TITLE = new MSG_CG_CHANGE_TITLE();
return msg_MSG_CG_CHANGE_TITLE;
}
public object Get_MSG_CG_CHANGE_TITLE()
{
return msg_MSG_CG_CHANGE_TITLE;
}
public object New_MSG_CG_CHANGE_TITLE()
{
return msg_MSG_CG_CHANGE_TITLE;
}
public void OnResponse_MSG_CG_CHANGE_TITLE(MemoryStream stream,out string msgName)
{
MSG_CG_CHANGE_TITLE MSG_CG_CHANGE_TITLE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHANGE_TITLE>(stream);
msgName = "MSG_CG_CHANGE_TITLE";
Parser.Parse(MSG_CG_CHANGE_TITLE);
}
public object Deserialize_MSG_CG_CHANGE_TITLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHANGE_TITLE>(stream);
}

MSG_CG_TITLE_CONDITION_COUNT msg_MSG_CG_TITLE_CONDITION_COUNT;

public object Init_MSG_CG_TITLE_CONDITION_COUNT()
{
msg_MSG_CG_TITLE_CONDITION_COUNT = new MSG_CG_TITLE_CONDITION_COUNT();
return msg_MSG_CG_TITLE_CONDITION_COUNT;
}
public object Get_MSG_CG_TITLE_CONDITION_COUNT()
{
return msg_MSG_CG_TITLE_CONDITION_COUNT;
}
public object New_MSG_CG_TITLE_CONDITION_COUNT()
{
return msg_MSG_CG_TITLE_CONDITION_COUNT;
}
public void OnResponse_MSG_CG_TITLE_CONDITION_COUNT(MemoryStream stream,out string msgName)
{
MSG_CG_TITLE_CONDITION_COUNT MSG_CG_TITLE_CONDITION_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TITLE_CONDITION_COUNT>(stream);
msgName = "MSG_CG_TITLE_CONDITION_COUNT";
Parser.Parse(MSG_CG_TITLE_CONDITION_COUNT);
}
public object Deserialize_MSG_CG_TITLE_CONDITION_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TITLE_CONDITION_COUNT>(stream);
}

MSG_CG_LOOK_TITLE msg_MSG_CG_LOOK_TITLE;

public object Init_MSG_CG_LOOK_TITLE()
{
msg_MSG_CG_LOOK_TITLE = new MSG_CG_LOOK_TITLE();
return msg_MSG_CG_LOOK_TITLE;
}
public object Get_MSG_CG_LOOK_TITLE()
{
return msg_MSG_CG_LOOK_TITLE;
}
public object New_MSG_CG_LOOK_TITLE()
{
return msg_MSG_CG_LOOK_TITLE;
}
public void OnResponse_MSG_CG_LOOK_TITLE(MemoryStream stream,out string msgName)
{
MSG_CG_LOOK_TITLE MSG_CG_LOOK_TITLE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LOOK_TITLE>(stream);
msgName = "MSG_CG_LOOK_TITLE";
Parser.Parse(MSG_CG_LOOK_TITLE);
}
public object Deserialize_MSG_CG_LOOK_TITLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LOOK_TITLE>(stream);
}

MSG_CG_UPLOAD_PHOTO msg_MSG_CG_UPLOAD_PHOTO;

public object Init_MSG_CG_UPLOAD_PHOTO()
{
msg_MSG_CG_UPLOAD_PHOTO = new MSG_CG_UPLOAD_PHOTO();
return msg_MSG_CG_UPLOAD_PHOTO;
}
public object Get_MSG_CG_UPLOAD_PHOTO()
{
return msg_MSG_CG_UPLOAD_PHOTO;
}
public object New_MSG_CG_UPLOAD_PHOTO()
{
return msg_MSG_CG_UPLOAD_PHOTO;
}
public void OnResponse_MSG_CG_UPLOAD_PHOTO(MemoryStream stream,out string msgName)
{
MSG_CG_UPLOAD_PHOTO MSG_CG_UPLOAD_PHOTO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPLOAD_PHOTO>(stream);
msgName = "MSG_CG_UPLOAD_PHOTO";
Parser.Parse(MSG_CG_UPLOAD_PHOTO);
}
public object Deserialize_MSG_CG_UPLOAD_PHOTO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPLOAD_PHOTO>(stream);
}

MSG_CG_REMOVE_PHOTO msg_MSG_CG_REMOVE_PHOTO;

public object Init_MSG_CG_REMOVE_PHOTO()
{
msg_MSG_CG_REMOVE_PHOTO = new MSG_CG_REMOVE_PHOTO();
return msg_MSG_CG_REMOVE_PHOTO;
}
public object Get_MSG_CG_REMOVE_PHOTO()
{
return msg_MSG_CG_REMOVE_PHOTO;
}
public object New_MSG_CG_REMOVE_PHOTO()
{
return msg_MSG_CG_REMOVE_PHOTO;
}
public void OnResponse_MSG_CG_REMOVE_PHOTO(MemoryStream stream,out string msgName)
{
MSG_CG_REMOVE_PHOTO MSG_CG_REMOVE_PHOTO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_REMOVE_PHOTO>(stream);
msgName = "MSG_CG_REMOVE_PHOTO";
Parser.Parse(MSG_CG_REMOVE_PHOTO);
}
public object Deserialize_MSG_CG_REMOVE_PHOTO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_REMOVE_PHOTO>(stream);
}

MSG_CG_PHOTO_LIST msg_MSG_CG_PHOTO_LIST;

public object Init_MSG_CG_PHOTO_LIST()
{
msg_MSG_CG_PHOTO_LIST = new MSG_CG_PHOTO_LIST();
return msg_MSG_CG_PHOTO_LIST;
}
public object Get_MSG_CG_PHOTO_LIST()
{
return msg_MSG_CG_PHOTO_LIST;
}
public object New_MSG_CG_PHOTO_LIST()
{
return msg_MSG_CG_PHOTO_LIST;
}
public void OnResponse_MSG_CG_PHOTO_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_PHOTO_LIST MSG_CG_PHOTO_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_PHOTO_LIST>(stream);
msgName = "MSG_CG_PHOTO_LIST";
Parser.Parse(MSG_CG_PHOTO_LIST);
}
public object Deserialize_MSG_CG_PHOTO_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_PHOTO_LIST>(stream);
}

MSG_CG_POP_RANK msg_MSG_CG_POP_RANK;

public object Init_MSG_CG_POP_RANK()
{
msg_MSG_CG_POP_RANK = new MSG_CG_POP_RANK();
return msg_MSG_CG_POP_RANK;
}
public object Get_MSG_CG_POP_RANK()
{
return msg_MSG_CG_POP_RANK;
}
public object New_MSG_CG_POP_RANK()
{
return msg_MSG_CG_POP_RANK;
}
public void OnResponse_MSG_CG_POP_RANK(MemoryStream stream,out string msgName)
{
MSG_CG_POP_RANK MSG_CG_POP_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_POP_RANK>(stream);
msgName = "MSG_CG_POP_RANK";
Parser.Parse(MSG_CG_POP_RANK);
}
public object Deserialize_MSG_CG_POP_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_POP_RANK>(stream);
}

MSG_CG_QUESTION msg_MSG_CG_QUESTION;

public object Init_MSG_CG_QUESTION()
{
msg_MSG_CG_QUESTION = new MSG_CG_QUESTION();
return msg_MSG_CG_QUESTION;
}
public object Get_MSG_CG_QUESTION()
{
return msg_MSG_CG_QUESTION;
}
public object New_MSG_CG_QUESTION()
{
return msg_MSG_CG_QUESTION;
}
public void OnResponse_MSG_CG_QUESTION(MemoryStream stream,out string msgName)
{
MSG_CG_QUESTION MSG_CG_QUESTION = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_QUESTION>(stream);
msgName = "MSG_CG_QUESTION";
Parser.Parse(MSG_CG_QUESTION);
}
public object Deserialize_MSG_CG_QUESTION(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_QUESTION>(stream);
}

MSG_CG_QUESTIONNAIRE msg_MSG_CG_QUESTIONNAIRE;

public object Init_MSG_CG_QUESTIONNAIRE()
{
msg_MSG_CG_QUESTIONNAIRE = new MSG_CG_QUESTIONNAIRE();
return msg_MSG_CG_QUESTIONNAIRE;
}
public object Get_MSG_CG_QUESTIONNAIRE()
{
return msg_MSG_CG_QUESTIONNAIRE;
}
public object New_MSG_CG_QUESTIONNAIRE()
{
return msg_MSG_CG_QUESTIONNAIRE;
}
public void OnResponse_MSG_CG_QUESTIONNAIRE(MemoryStream stream,out string msgName)
{
MSG_CG_QUESTIONNAIRE MSG_CG_QUESTIONNAIRE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_QUESTIONNAIRE>(stream);
msgName = "MSG_CG_QUESTIONNAIRE";
Parser.Parse(MSG_CG_QUESTIONNAIRE);
}
public object Deserialize_MSG_CG_QUESTIONNAIRE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_QUESTIONNAIRE>(stream);
}

MSG_CG_DAILY_QUESTION_COUNTER msg_MSG_CG_DAILY_QUESTION_COUNTER;

public object Init_MSG_CG_DAILY_QUESTION_COUNTER()
{
msg_MSG_CG_DAILY_QUESTION_COUNTER = new MSG_CG_DAILY_QUESTION_COUNTER();
return msg_MSG_CG_DAILY_QUESTION_COUNTER;
}
public object Get_MSG_CG_DAILY_QUESTION_COUNTER()
{
return msg_MSG_CG_DAILY_QUESTION_COUNTER;
}
public object New_MSG_CG_DAILY_QUESTION_COUNTER()
{
return msg_MSG_CG_DAILY_QUESTION_COUNTER;
}
public void OnResponse_MSG_CG_DAILY_QUESTION_COUNTER(MemoryStream stream,out string msgName)
{
MSG_CG_DAILY_QUESTION_COUNTER MSG_CG_DAILY_QUESTION_COUNTER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DAILY_QUESTION_COUNTER>(stream);
msgName = "MSG_CG_DAILY_QUESTION_COUNTER";
Parser.Parse(MSG_CG_DAILY_QUESTION_COUNTER);
}
public object Deserialize_MSG_CG_DAILY_QUESTION_COUNTER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DAILY_QUESTION_COUNTER>(stream);
}

MSG_CG_DAILY_QUESTION_REWARD msg_MSG_CG_DAILY_QUESTION_REWARD;

public object Init_MSG_CG_DAILY_QUESTION_REWARD()
{
msg_MSG_CG_DAILY_QUESTION_REWARD = new MSG_CG_DAILY_QUESTION_REWARD();
return msg_MSG_CG_DAILY_QUESTION_REWARD;
}
public object Get_MSG_CG_DAILY_QUESTION_REWARD()
{
return msg_MSG_CG_DAILY_QUESTION_REWARD;
}
public object New_MSG_CG_DAILY_QUESTION_REWARD()
{
return msg_MSG_CG_DAILY_QUESTION_REWARD;
}
public void OnResponse_MSG_CG_DAILY_QUESTION_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_DAILY_QUESTION_REWARD MSG_CG_DAILY_QUESTION_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DAILY_QUESTION_REWARD>(stream);
msgName = "MSG_CG_DAILY_QUESTION_REWARD";
Parser.Parse(MSG_CG_DAILY_QUESTION_REWARD);
}
public object Deserialize_MSG_CG_DAILY_QUESTION_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DAILY_QUESTION_REWARD>(stream);
}

MSG_CG_RADIO_GET_ALL_ANCHOR_RANK msg_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK;

public object Init_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK()
{
msg_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK = new MSG_CG_RADIO_GET_ALL_ANCHOR_RANK();
return msg_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK;
}
public object Get_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK()
{
return msg_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK;
}
public object New_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK()
{
return msg_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK;
}
public void OnResponse_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK(MemoryStream stream,out string msgName)
{
MSG_CG_RADIO_GET_ALL_ANCHOR_RANK MSG_CG_RADIO_GET_ALL_ANCHOR_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GET_ALL_ANCHOR_RANK>(stream);
msgName = "MSG_CG_RADIO_GET_ALL_ANCHOR_RANK";
Parser.Parse(MSG_CG_RADIO_GET_ALL_ANCHOR_RANK);
}
public object Deserialize_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GET_ALL_ANCHOR_RANK>(stream);
}

MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK msg_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK;

public object Init_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK()
{
msg_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK = new MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK();
return msg_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK;
}
public object Get_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK()
{
return msg_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK;
}
public object New_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK()
{
return msg_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK;
}
public void OnResponse_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK(MemoryStream stream,out string msgName)
{
MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK>(stream);
msgName = "MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK";
Parser.Parse(MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK);
}
public object Deserialize_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK>(stream);
}

MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK msg_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK;

public object Init_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK()
{
msg_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK = new MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK();
return msg_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK;
}
public object Get_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK()
{
return msg_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK;
}
public object New_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK()
{
return msg_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK;
}
public void OnResponse_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK(MemoryStream stream,out string msgName)
{
MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK>(stream);
msgName = "MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK";
Parser.Parse(MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK);
}
public object Deserialize_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK>(stream);
}

MSG_CG_RADIO_GET_CONTRIBUTION_REWARD msg_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD;

public object Init_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD()
{
msg_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD = new MSG_CG_RADIO_GET_CONTRIBUTION_REWARD();
return msg_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD;
}
public object Get_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD()
{
return msg_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD;
}
public object New_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD()
{
return msg_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD;
}
public void OnResponse_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_RADIO_GET_CONTRIBUTION_REWARD MSG_CG_RADIO_GET_CONTRIBUTION_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GET_CONTRIBUTION_REWARD>(stream);
msgName = "MSG_CG_RADIO_GET_CONTRIBUTION_REWARD";
Parser.Parse(MSG_CG_RADIO_GET_CONTRIBUTION_REWARD);
}
public object Deserialize_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GET_CONTRIBUTION_REWARD>(stream);
}

MSG_CG_RADIO_GIVE_GIFT msg_MSG_CG_RADIO_GIVE_GIFT;

public object Init_MSG_CG_RADIO_GIVE_GIFT()
{
msg_MSG_CG_RADIO_GIVE_GIFT = new MSG_CG_RADIO_GIVE_GIFT();
return msg_MSG_CG_RADIO_GIVE_GIFT;
}
public object Get_MSG_CG_RADIO_GIVE_GIFT()
{
return msg_MSG_CG_RADIO_GIVE_GIFT;
}
public object New_MSG_CG_RADIO_GIVE_GIFT()
{
return msg_MSG_CG_RADIO_GIVE_GIFT;
}
public void OnResponse_MSG_CG_RADIO_GIVE_GIFT(MemoryStream stream,out string msgName)
{
MSG_CG_RADIO_GIVE_GIFT MSG_CG_RADIO_GIVE_GIFT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GIVE_GIFT>(stream);
msgName = "MSG_CG_RADIO_GIVE_GIFT";
Parser.Parse(MSG_CG_RADIO_GIVE_GIFT);
}
public object Deserialize_MSG_CG_RADIO_GIVE_GIFT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_GIVE_GIFT>(stream);
}

MSG_CG_RADIO_ENTER msg_MSG_CG_RADIO_ENTER;

public object Init_MSG_CG_RADIO_ENTER()
{
msg_MSG_CG_RADIO_ENTER = new MSG_CG_RADIO_ENTER();
return msg_MSG_CG_RADIO_ENTER;
}
public object Get_MSG_CG_RADIO_ENTER()
{
return msg_MSG_CG_RADIO_ENTER;
}
public object New_MSG_CG_RADIO_ENTER()
{
return msg_MSG_CG_RADIO_ENTER;
}
public void OnResponse_MSG_CG_RADIO_ENTER(MemoryStream stream,out string msgName)
{
MSG_CG_RADIO_ENTER MSG_CG_RADIO_ENTER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_ENTER>(stream);
msgName = "MSG_CG_RADIO_ENTER";
Parser.Parse(MSG_CG_RADIO_ENTER);
}
public object Deserialize_MSG_CG_RADIO_ENTER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_ENTER>(stream);
}

MSG_CG_RADIO_LEAVE msg_MSG_CG_RADIO_LEAVE;

public object Init_MSG_CG_RADIO_LEAVE()
{
msg_MSG_CG_RADIO_LEAVE = new MSG_CG_RADIO_LEAVE();
return msg_MSG_CG_RADIO_LEAVE;
}
public object Get_MSG_CG_RADIO_LEAVE()
{
return msg_MSG_CG_RADIO_LEAVE;
}
public object New_MSG_CG_RADIO_LEAVE()
{
return msg_MSG_CG_RADIO_LEAVE;
}
public void OnResponse_MSG_CG_RADIO_LEAVE(MemoryStream stream,out string msgName)
{
MSG_CG_RADIO_LEAVE MSG_CG_RADIO_LEAVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_LEAVE>(stream);
msgName = "MSG_CG_RADIO_LEAVE";
Parser.Parse(MSG_CG_RADIO_LEAVE);
}
public object Deserialize_MSG_CG_RADIO_LEAVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RADIO_LEAVE>(stream);
}

MSG_CG_CALL_PET msg_MSG_CG_CALL_PET;

public object Init_MSG_CG_CALL_PET()
{
msg_MSG_CG_CALL_PET = new MSG_CG_CALL_PET();
return msg_MSG_CG_CALL_PET;
}
public object Get_MSG_CG_CALL_PET()
{
return msg_MSG_CG_CALL_PET;
}
public object New_MSG_CG_CALL_PET()
{
return msg_MSG_CG_CALL_PET;
}
public void OnResponse_MSG_CG_CALL_PET(MemoryStream stream,out string msgName)
{
MSG_CG_CALL_PET MSG_CG_CALL_PET = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CALL_PET>(stream);
msgName = "MSG_CG_CALL_PET";
Parser.Parse(MSG_CG_CALL_PET);
}
public object Deserialize_MSG_CG_CALL_PET(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CALL_PET>(stream);
}

MSG_CG_RECALL_PET msg_MSG_CG_RECALL_PET;

public object Init_MSG_CG_RECALL_PET()
{
msg_MSG_CG_RECALL_PET = new MSG_CG_RECALL_PET();
return msg_MSG_CG_RECALL_PET;
}
public object Get_MSG_CG_RECALL_PET()
{
return msg_MSG_CG_RECALL_PET;
}
public object New_MSG_CG_RECALL_PET()
{
return msg_MSG_CG_RECALL_PET;
}
public void OnResponse_MSG_CG_RECALL_PET(MemoryStream stream,out string msgName)
{
MSG_CG_RECALL_PET MSG_CG_RECALL_PET = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECALL_PET>(stream);
msgName = "MSG_CG_RECALL_PET";
Parser.Parse(MSG_CG_RECALL_PET);
}
public object Deserialize_MSG_CG_RECALL_PET(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECALL_PET>(stream);
}

MSG_CG_CALL_HERO msg_MSG_CG_CALL_HERO;

public object Init_MSG_CG_CALL_HERO()
{
msg_MSG_CG_CALL_HERO = new MSG_CG_CALL_HERO();
return msg_MSG_CG_CALL_HERO;
}
public object Get_MSG_CG_CALL_HERO()
{
return msg_MSG_CG_CALL_HERO;
}
public object New_MSG_CG_CALL_HERO()
{
return msg_MSG_CG_CALL_HERO;
}
public void OnResponse_MSG_CG_CALL_HERO(MemoryStream stream,out string msgName)
{
MSG_CG_CALL_HERO MSG_CG_CALL_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CALL_HERO>(stream);
msgName = "MSG_CG_CALL_HERO";
Parser.Parse(MSG_CG_CALL_HERO);
}
public object Deserialize_MSG_CG_CALL_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CALL_HERO>(stream);
}

MSG_CG_RECALL_HERO msg_MSG_CG_RECALL_HERO;

public object Init_MSG_CG_RECALL_HERO()
{
msg_MSG_CG_RECALL_HERO = new MSG_CG_RECALL_HERO();
return msg_MSG_CG_RECALL_HERO;
}
public object Get_MSG_CG_RECALL_HERO()
{
return msg_MSG_CG_RECALL_HERO;
}
public object New_MSG_CG_RECALL_HERO()
{
return msg_MSG_CG_RECALL_HERO;
}
public void OnResponse_MSG_CG_RECALL_HERO(MemoryStream stream,out string msgName)
{
MSG_CG_RECALL_HERO MSG_CG_RECALL_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECALL_HERO>(stream);
msgName = "MSG_CG_RECALL_HERO";
Parser.Parse(MSG_CG_RECALL_HERO);
}
public object Deserialize_MSG_CG_RECALL_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RECALL_HERO>(stream);
}

MSG_CG_HERO_LEVEL_UP msg_MSG_CG_HERO_LEVEL_UP;

public object Init_MSG_CG_HERO_LEVEL_UP()
{
msg_MSG_CG_HERO_LEVEL_UP = new MSG_CG_HERO_LEVEL_UP();
return msg_MSG_CG_HERO_LEVEL_UP;
}
public object Get_MSG_CG_HERO_LEVEL_UP()
{
return msg_MSG_CG_HERO_LEVEL_UP;
}
public object New_MSG_CG_HERO_LEVEL_UP()
{
return msg_MSG_CG_HERO_LEVEL_UP;
}
public void OnResponse_MSG_CG_HERO_LEVEL_UP(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_LEVEL_UP MSG_CG_HERO_LEVEL_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_LEVEL_UP>(stream);
msgName = "MSG_CG_HERO_LEVEL_UP";
Parser.Parse(MSG_CG_HERO_LEVEL_UP);
}
public object Deserialize_MSG_CG_HERO_LEVEL_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_LEVEL_UP>(stream);
}

MSG_CG_HERO_AWAKEN msg_MSG_CG_HERO_AWAKEN;

public object Init_MSG_CG_HERO_AWAKEN()
{
msg_MSG_CG_HERO_AWAKEN = new MSG_CG_HERO_AWAKEN();
return msg_MSG_CG_HERO_AWAKEN;
}
public object Get_MSG_CG_HERO_AWAKEN()
{
return msg_MSG_CG_HERO_AWAKEN;
}
public object New_MSG_CG_HERO_AWAKEN()
{
return msg_MSG_CG_HERO_AWAKEN;
}
public void OnResponse_MSG_CG_HERO_AWAKEN(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_AWAKEN MSG_CG_HERO_AWAKEN = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_AWAKEN>(stream);
msgName = "MSG_CG_HERO_AWAKEN";
Parser.Parse(MSG_CG_HERO_AWAKEN);
}
public object Deserialize_MSG_CG_HERO_AWAKEN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_AWAKEN>(stream);
}

MSG_CG_HERO_TITLE_UP msg_MSG_CG_HERO_TITLE_UP;

public object Init_MSG_CG_HERO_TITLE_UP()
{
msg_MSG_CG_HERO_TITLE_UP = new MSG_CG_HERO_TITLE_UP();
return msg_MSG_CG_HERO_TITLE_UP;
}
public object Get_MSG_CG_HERO_TITLE_UP()
{
return msg_MSG_CG_HERO_TITLE_UP;
}
public object New_MSG_CG_HERO_TITLE_UP()
{
return msg_MSG_CG_HERO_TITLE_UP;
}
public void OnResponse_MSG_CG_HERO_TITLE_UP(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_TITLE_UP MSG_CG_HERO_TITLE_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_TITLE_UP>(stream);
msgName = "MSG_CG_HERO_TITLE_UP";
Parser.Parse(MSG_CG_HERO_TITLE_UP);
}
public object Deserialize_MSG_CG_HERO_TITLE_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_TITLE_UP>(stream);
}

MSG_CG_HERO_CLICK_TALENT msg_MSG_CG_HERO_CLICK_TALENT;

public object Init_MSG_CG_HERO_CLICK_TALENT()
{
msg_MSG_CG_HERO_CLICK_TALENT = new MSG_CG_HERO_CLICK_TALENT();
return msg_MSG_CG_HERO_CLICK_TALENT;
}
public object Get_MSG_CG_HERO_CLICK_TALENT()
{
return msg_MSG_CG_HERO_CLICK_TALENT;
}
public object New_MSG_CG_HERO_CLICK_TALENT()
{
return msg_MSG_CG_HERO_CLICK_TALENT;
}
public void OnResponse_MSG_CG_HERO_CLICK_TALENT(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_CLICK_TALENT MSG_CG_HERO_CLICK_TALENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_CLICK_TALENT>(stream);
msgName = "MSG_CG_HERO_CLICK_TALENT";
Parser.Parse(MSG_CG_HERO_CLICK_TALENT);
}
public object Deserialize_MSG_CG_HERO_CLICK_TALENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_CLICK_TALENT>(stream);
}

MSG_CG_HERO_RESET_TALENT msg_MSG_CG_HERO_RESET_TALENT;

public object Init_MSG_CG_HERO_RESET_TALENT()
{
msg_MSG_CG_HERO_RESET_TALENT = new MSG_CG_HERO_RESET_TALENT();
return msg_MSG_CG_HERO_RESET_TALENT;
}
public object Get_MSG_CG_HERO_RESET_TALENT()
{
return msg_MSG_CG_HERO_RESET_TALENT;
}
public object New_MSG_CG_HERO_RESET_TALENT()
{
return msg_MSG_CG_HERO_RESET_TALENT;
}
public void OnResponse_MSG_CG_HERO_RESET_TALENT(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_RESET_TALENT MSG_CG_HERO_RESET_TALENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_RESET_TALENT>(stream);
msgName = "MSG_CG_HERO_RESET_TALENT";
Parser.Parse(MSG_CG_HERO_RESET_TALENT);
}
public object Deserialize_MSG_CG_HERO_RESET_TALENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_RESET_TALENT>(stream);
}

MSG_CG_HERO_CHANGE_FOLLOWER msg_MSG_CG_HERO_CHANGE_FOLLOWER;

public object Init_MSG_CG_HERO_CHANGE_FOLLOWER()
{
msg_MSG_CG_HERO_CHANGE_FOLLOWER = new MSG_CG_HERO_CHANGE_FOLLOWER();
return msg_MSG_CG_HERO_CHANGE_FOLLOWER;
}
public object Get_MSG_CG_HERO_CHANGE_FOLLOWER()
{
return msg_MSG_CG_HERO_CHANGE_FOLLOWER;
}
public object New_MSG_CG_HERO_CHANGE_FOLLOWER()
{
return msg_MSG_CG_HERO_CHANGE_FOLLOWER;
}
public void OnResponse_MSG_CG_HERO_CHANGE_FOLLOWER(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_CHANGE_FOLLOWER MSG_CG_HERO_CHANGE_FOLLOWER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_CHANGE_FOLLOWER>(stream);
msgName = "MSG_CG_HERO_CHANGE_FOLLOWER";
Parser.Parse(MSG_CG_HERO_CHANGE_FOLLOWER);
}
public object Deserialize_MSG_CG_HERO_CHANGE_FOLLOWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_CHANGE_FOLLOWER>(stream);
}

MSG_CG_EQUIP_HERO msg_MSG_CG_EQUIP_HERO;

public object Init_MSG_CG_EQUIP_HERO()
{
msg_MSG_CG_EQUIP_HERO = new MSG_CG_EQUIP_HERO();
return msg_MSG_CG_EQUIP_HERO;
}
public object Get_MSG_CG_EQUIP_HERO()
{
return msg_MSG_CG_EQUIP_HERO;
}
public object New_MSG_CG_EQUIP_HERO()
{
return msg_MSG_CG_EQUIP_HERO;
}
public void OnResponse_MSG_CG_EQUIP_HERO(MemoryStream stream,out string msgName)
{
MSG_CG_EQUIP_HERO MSG_CG_EQUIP_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EQUIP_HERO>(stream);
msgName = "MSG_CG_EQUIP_HERO";
Parser.Parse(MSG_CG_EQUIP_HERO);
}
public object Deserialize_MSG_CG_EQUIP_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EQUIP_HERO>(stream);
}

MSG_CG_HERO_STEPS_UP msg_MSG_CG_HERO_STEPS_UP;

public object Init_MSG_CG_HERO_STEPS_UP()
{
msg_MSG_CG_HERO_STEPS_UP = new MSG_CG_HERO_STEPS_UP();
return msg_MSG_CG_HERO_STEPS_UP;
}
public object Get_MSG_CG_HERO_STEPS_UP()
{
return msg_MSG_CG_HERO_STEPS_UP;
}
public object New_MSG_CG_HERO_STEPS_UP()
{
return msg_MSG_CG_HERO_STEPS_UP;
}
public void OnResponse_MSG_CG_HERO_STEPS_UP(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_STEPS_UP MSG_CG_HERO_STEPS_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_STEPS_UP>(stream);
msgName = "MSG_CG_HERO_STEPS_UP";
Parser.Parse(MSG_CG_HERO_STEPS_UP);
}
public object Deserialize_MSG_CG_HERO_STEPS_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_STEPS_UP>(stream);
}

MSG_CG_HERO_REVERT msg_MSG_CG_HERO_REVERT;

public object Init_MSG_CG_HERO_REVERT()
{
msg_MSG_CG_HERO_REVERT = new MSG_CG_HERO_REVERT();
return msg_MSG_CG_HERO_REVERT;
}
public object Get_MSG_CG_HERO_REVERT()
{
return msg_MSG_CG_HERO_REVERT;
}
public object New_MSG_CG_HERO_REVERT()
{
return msg_MSG_CG_HERO_REVERT;
}
public void OnResponse_MSG_CG_HERO_REVERT(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_REVERT MSG_CG_HERO_REVERT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_REVERT>(stream);
msgName = "MSG_CG_HERO_REVERT";
Parser.Parse(MSG_CG_HERO_REVERT);
}
public object Deserialize_MSG_CG_HERO_REVERT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_REVERT>(stream);
}

MSG_CG_MAIN_HERO_CHANGE msg_MSG_CG_MAIN_HERO_CHANGE;

public object Init_MSG_CG_MAIN_HERO_CHANGE()
{
msg_MSG_CG_MAIN_HERO_CHANGE = new MSG_CG_MAIN_HERO_CHANGE();
return msg_MSG_CG_MAIN_HERO_CHANGE;
}
public object Get_MSG_CG_MAIN_HERO_CHANGE()
{
return msg_MSG_CG_MAIN_HERO_CHANGE;
}
public object New_MSG_CG_MAIN_HERO_CHANGE()
{
return msg_MSG_CG_MAIN_HERO_CHANGE;
}
public void OnResponse_MSG_CG_MAIN_HERO_CHANGE(MemoryStream stream,out string msgName)
{
MSG_CG_MAIN_HERO_CHANGE MSG_CG_MAIN_HERO_CHANGE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_MAIN_HERO_CHANGE>(stream);
msgName = "MSG_CG_MAIN_HERO_CHANGE";
Parser.Parse(MSG_CG_MAIN_HERO_CHANGE);
}
public object Deserialize_MSG_CG_MAIN_HERO_CHANGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_MAIN_HERO_CHANGE>(stream);
}

MSG_CG_UPDATE_HERO_POS msg_MSG_CG_UPDATE_HERO_POS;

public object Init_MSG_CG_UPDATE_HERO_POS()
{
msg_MSG_CG_UPDATE_HERO_POS = new MSG_CG_UPDATE_HERO_POS();
return msg_MSG_CG_UPDATE_HERO_POS;
}
public object Get_MSG_CG_UPDATE_HERO_POS()
{
return msg_MSG_CG_UPDATE_HERO_POS;
}
public object New_MSG_CG_UPDATE_HERO_POS()
{
return msg_MSG_CG_UPDATE_HERO_POS;
}
public void OnResponse_MSG_CG_UPDATE_HERO_POS(MemoryStream stream,out string msgName)
{
MSG_CG_UPDATE_HERO_POS MSG_CG_UPDATE_HERO_POS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPDATE_HERO_POS>(stream);
msgName = "MSG_CG_UPDATE_HERO_POS";
Parser.Parse(MSG_CG_UPDATE_HERO_POS);
}
public object Deserialize_MSG_CG_UPDATE_HERO_POS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPDATE_HERO_POS>(stream);
}

MSG_CG_HERO_POS msg_MSG_CG_HERO_POS;

public object Init_MSG_CG_HERO_POS()
{
msg_MSG_CG_HERO_POS = new MSG_CG_HERO_POS();
return msg_MSG_CG_HERO_POS;
}
public object Get_MSG_CG_HERO_POS()
{
return msg_MSG_CG_HERO_POS;
}
public object New_MSG_CG_HERO_POS()
{
return msg_MSG_CG_HERO_POS;
}
public void OnResponse_MSG_CG_HERO_POS(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_POS MSG_CG_HERO_POS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_POS>(stream);
msgName = "MSG_CG_HERO_POS";
Parser.Parse(MSG_CG_HERO_POS);
}
public object Deserialize_MSG_CG_HERO_POS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_POS>(stream);
}

MSG_CG_HERO_GOD_UNLOCK msg_MSG_CG_HERO_GOD_UNLOCK;

public object Init_MSG_CG_HERO_GOD_UNLOCK()
{
msg_MSG_CG_HERO_GOD_UNLOCK = new MSG_CG_HERO_GOD_UNLOCK();
return msg_MSG_CG_HERO_GOD_UNLOCK;
}
public object Get_MSG_CG_HERO_GOD_UNLOCK()
{
return msg_MSG_CG_HERO_GOD_UNLOCK;
}
public object New_MSG_CG_HERO_GOD_UNLOCK()
{
return msg_MSG_CG_HERO_GOD_UNLOCK;
}
public void OnResponse_MSG_CG_HERO_GOD_UNLOCK(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_GOD_UNLOCK MSG_CG_HERO_GOD_UNLOCK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_GOD_UNLOCK>(stream);
msgName = "MSG_CG_HERO_GOD_UNLOCK";
Parser.Parse(MSG_CG_HERO_GOD_UNLOCK);
}
public object Deserialize_MSG_CG_HERO_GOD_UNLOCK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_GOD_UNLOCK>(stream);
}

MSG_CG_HERO_GOD_EQUIP msg_MSG_CG_HERO_GOD_EQUIP;

public object Init_MSG_CG_HERO_GOD_EQUIP()
{
msg_MSG_CG_HERO_GOD_EQUIP = new MSG_CG_HERO_GOD_EQUIP();
return msg_MSG_CG_HERO_GOD_EQUIP;
}
public object Get_MSG_CG_HERO_GOD_EQUIP()
{
return msg_MSG_CG_HERO_GOD_EQUIP;
}
public object New_MSG_CG_HERO_GOD_EQUIP()
{
return msg_MSG_CG_HERO_GOD_EQUIP;
}
public void OnResponse_MSG_CG_HERO_GOD_EQUIP(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_GOD_EQUIP MSG_CG_HERO_GOD_EQUIP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_GOD_EQUIP>(stream);
msgName = "MSG_CG_HERO_GOD_EQUIP";
Parser.Parse(MSG_CG_HERO_GOD_EQUIP);
}
public object Deserialize_MSG_CG_HERO_GOD_EQUIP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_GOD_EQUIP>(stream);
}

MSG_CG_ONEKEY_HERO_STEPS_UP msg_MSG_CG_ONEKEY_HERO_STEPS_UP;

public object Init_MSG_CG_ONEKEY_HERO_STEPS_UP()
{
msg_MSG_CG_ONEKEY_HERO_STEPS_UP = new MSG_CG_ONEKEY_HERO_STEPS_UP();
return msg_MSG_CG_ONEKEY_HERO_STEPS_UP;
}
public object Get_MSG_CG_ONEKEY_HERO_STEPS_UP()
{
return msg_MSG_CG_ONEKEY_HERO_STEPS_UP;
}
public object New_MSG_CG_ONEKEY_HERO_STEPS_UP()
{
return msg_MSG_CG_ONEKEY_HERO_STEPS_UP;
}
public void OnResponse_MSG_CG_ONEKEY_HERO_STEPS_UP(MemoryStream stream,out string msgName)
{
MSG_CG_ONEKEY_HERO_STEPS_UP MSG_CG_ONEKEY_HERO_STEPS_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONEKEY_HERO_STEPS_UP>(stream);
msgName = "MSG_CG_ONEKEY_HERO_STEPS_UP";
Parser.Parse(MSG_CG_ONEKEY_HERO_STEPS_UP);
}
public object Deserialize_MSG_CG_ONEKEY_HERO_STEPS_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONEKEY_HERO_STEPS_UP>(stream);
}

MSG_CG_CAST_SKILL msg_MSG_CG_CAST_SKILL;

public object Init_MSG_CG_CAST_SKILL()
{
msg_MSG_CG_CAST_SKILL = new MSG_CG_CAST_SKILL();
return msg_MSG_CG_CAST_SKILL;
}
public object Get_MSG_CG_CAST_SKILL()
{
return msg_MSG_CG_CAST_SKILL;
}
public object New_MSG_CG_CAST_SKILL()
{
return msg_MSG_CG_CAST_SKILL;
}
public void OnResponse_MSG_CG_CAST_SKILL(MemoryStream stream,out string msgName)
{
MSG_CG_CAST_SKILL MSG_CG_CAST_SKILL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAST_SKILL>(stream);
msgName = "MSG_CG_CAST_SKILL";
Parser.Parse(MSG_CG_CAST_SKILL);
}
public object Deserialize_MSG_CG_CAST_SKILL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAST_SKILL>(stream);
}

MSG_CG_CAST_HERO_SKILL msg_MSG_CG_CAST_HERO_SKILL;

public object Init_MSG_CG_CAST_HERO_SKILL()
{
msg_MSG_CG_CAST_HERO_SKILL = new MSG_CG_CAST_HERO_SKILL();
return msg_MSG_CG_CAST_HERO_SKILL;
}
public object Get_MSG_CG_CAST_HERO_SKILL()
{
return msg_MSG_CG_CAST_HERO_SKILL;
}
public object New_MSG_CG_CAST_HERO_SKILL()
{
return msg_MSG_CG_CAST_HERO_SKILL;
}
public void OnResponse_MSG_CG_CAST_HERO_SKILL(MemoryStream stream,out string msgName)
{
MSG_CG_CAST_HERO_SKILL MSG_CG_CAST_HERO_SKILL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAST_HERO_SKILL>(stream);
msgName = "MSG_CG_CAST_HERO_SKILL";
Parser.Parse(MSG_CG_CAST_HERO_SKILL);
}
public object Deserialize_MSG_CG_CAST_HERO_SKILL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAST_HERO_SKILL>(stream);
}

MSG_CG_CHOOSE_CAMP msg_MSG_CG_CHOOSE_CAMP;

public object Init_MSG_CG_CHOOSE_CAMP()
{
msg_MSG_CG_CHOOSE_CAMP = new MSG_CG_CHOOSE_CAMP();
return msg_MSG_CG_CHOOSE_CAMP;
}
public object Get_MSG_CG_CHOOSE_CAMP()
{
return msg_MSG_CG_CHOOSE_CAMP;
}
public object New_MSG_CG_CHOOSE_CAMP()
{
return msg_MSG_CG_CHOOSE_CAMP;
}
public void OnResponse_MSG_CG_CHOOSE_CAMP(MemoryStream stream,out string msgName)
{
MSG_CG_CHOOSE_CAMP MSG_CG_CHOOSE_CAMP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHOOSE_CAMP>(stream);
msgName = "MSG_CG_CHOOSE_CAMP";
Parser.Parse(MSG_CG_CHOOSE_CAMP);
}
public object Deserialize_MSG_CG_CHOOSE_CAMP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHOOSE_CAMP>(stream);
}

MSG_CG_SHOW_CAMP_PANEL_INFO msg_MSG_CG_SHOW_CAMP_PANEL_INFO;

public object Init_MSG_CG_SHOW_CAMP_PANEL_INFO()
{
msg_MSG_CG_SHOW_CAMP_PANEL_INFO = new MSG_CG_SHOW_CAMP_PANEL_INFO();
return msg_MSG_CG_SHOW_CAMP_PANEL_INFO;
}
public object Get_MSG_CG_SHOW_CAMP_PANEL_INFO()
{
return msg_MSG_CG_SHOW_CAMP_PANEL_INFO;
}
public object New_MSG_CG_SHOW_CAMP_PANEL_INFO()
{
return msg_MSG_CG_SHOW_CAMP_PANEL_INFO;
}
public void OnResponse_MSG_CG_SHOW_CAMP_PANEL_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_CAMP_PANEL_INFO MSG_CG_SHOW_CAMP_PANEL_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CAMP_PANEL_INFO>(stream);
msgName = "MSG_CG_SHOW_CAMP_PANEL_INFO";
Parser.Parse(MSG_CG_SHOW_CAMP_PANEL_INFO);
}
public object Deserialize_MSG_CG_SHOW_CAMP_PANEL_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CAMP_PANEL_INFO>(stream);
}

MSG_CG_SHOW_CAMP_INFO msg_MSG_CG_SHOW_CAMP_INFO;

public object Init_MSG_CG_SHOW_CAMP_INFO()
{
msg_MSG_CG_SHOW_CAMP_INFO = new MSG_CG_SHOW_CAMP_INFO();
return msg_MSG_CG_SHOW_CAMP_INFO;
}
public object Get_MSG_CG_SHOW_CAMP_INFO()
{
return msg_MSG_CG_SHOW_CAMP_INFO;
}
public object New_MSG_CG_SHOW_CAMP_INFO()
{
return msg_MSG_CG_SHOW_CAMP_INFO;
}
public void OnResponse_MSG_CG_SHOW_CAMP_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_CAMP_INFO MSG_CG_SHOW_CAMP_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CAMP_INFO>(stream);
msgName = "MSG_CG_SHOW_CAMP_INFO";
Parser.Parse(MSG_CG_SHOW_CAMP_INFO);
}
public object Deserialize_MSG_CG_SHOW_CAMP_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CAMP_INFO>(stream);
}

MSG_CG_SHOW_CAMP_ELECTION_INFO msg_MSG_CG_SHOW_CAMP_ELECTION_INFO;

public object Init_MSG_CG_SHOW_CAMP_ELECTION_INFO()
{
msg_MSG_CG_SHOW_CAMP_ELECTION_INFO = new MSG_CG_SHOW_CAMP_ELECTION_INFO();
return msg_MSG_CG_SHOW_CAMP_ELECTION_INFO;
}
public object Get_MSG_CG_SHOW_CAMP_ELECTION_INFO()
{
return msg_MSG_CG_SHOW_CAMP_ELECTION_INFO;
}
public object New_MSG_CG_SHOW_CAMP_ELECTION_INFO()
{
return msg_MSG_CG_SHOW_CAMP_ELECTION_INFO;
}
public void OnResponse_MSG_CG_SHOW_CAMP_ELECTION_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_CAMP_ELECTION_INFO MSG_CG_SHOW_CAMP_ELECTION_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CAMP_ELECTION_INFO>(stream);
msgName = "MSG_CG_SHOW_CAMP_ELECTION_INFO";
Parser.Parse(MSG_CG_SHOW_CAMP_ELECTION_INFO);
}
public object Deserialize_MSG_CG_SHOW_CAMP_ELECTION_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CAMP_ELECTION_INFO>(stream);
}

MSG_CG_GET_CAMP_REWARD msg_MSG_CG_GET_CAMP_REWARD;

public object Init_MSG_CG_GET_CAMP_REWARD()
{
msg_MSG_CG_GET_CAMP_REWARD = new MSG_CG_GET_CAMP_REWARD();
return msg_MSG_CG_GET_CAMP_REWARD;
}
public object Get_MSG_CG_GET_CAMP_REWARD()
{
return msg_MSG_CG_GET_CAMP_REWARD;
}
public object New_MSG_CG_GET_CAMP_REWARD()
{
return msg_MSG_CG_GET_CAMP_REWARD;
}
public void OnResponse_MSG_CG_GET_CAMP_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CAMP_REWARD MSG_CG_GET_CAMP_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMP_REWARD>(stream);
msgName = "MSG_CG_GET_CAMP_REWARD";
Parser.Parse(MSG_CG_GET_CAMP_REWARD);
}
public object Deserialize_MSG_CG_GET_CAMP_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMP_REWARD>(stream);
}

MSG_CG_WORSHIP msg_MSG_CG_WORSHIP;

public object Init_MSG_CG_WORSHIP()
{
msg_MSG_CG_WORSHIP = new MSG_CG_WORSHIP();
return msg_MSG_CG_WORSHIP;
}
public object Get_MSG_CG_WORSHIP()
{
return msg_MSG_CG_WORSHIP;
}
public object New_MSG_CG_WORSHIP()
{
return msg_MSG_CG_WORSHIP;
}
public void OnResponse_MSG_CG_WORSHIP(MemoryStream stream,out string msgName)
{
MSG_CG_WORSHIP MSG_CG_WORSHIP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_WORSHIP>(stream);
msgName = "MSG_CG_WORSHIP";
Parser.Parse(MSG_CG_WORSHIP);
}
public object Deserialize_MSG_CG_WORSHIP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_WORSHIP>(stream);
}

MSG_CG_VOTE msg_MSG_CG_VOTE;

public object Init_MSG_CG_VOTE()
{
msg_MSG_CG_VOTE = new MSG_CG_VOTE();
return msg_MSG_CG_VOTE;
}
public object Get_MSG_CG_VOTE()
{
return msg_MSG_CG_VOTE;
}
public object New_MSG_CG_VOTE()
{
return msg_MSG_CG_VOTE;
}
public void OnResponse_MSG_CG_VOTE(MemoryStream stream,out string msgName)
{
MSG_CG_VOTE MSG_CG_VOTE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_VOTE>(stream);
msgName = "MSG_CG_VOTE";
Parser.Parse(MSG_CG_VOTE);
}
public object Deserialize_MSG_CG_VOTE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_VOTE>(stream);
}

MSG_CG_RUN_IN_ELECTION msg_MSG_CG_RUN_IN_ELECTION;

public object Init_MSG_CG_RUN_IN_ELECTION()
{
msg_MSG_CG_RUN_IN_ELECTION = new MSG_CG_RUN_IN_ELECTION();
return msg_MSG_CG_RUN_IN_ELECTION;
}
public object Get_MSG_CG_RUN_IN_ELECTION()
{
return msg_MSG_CG_RUN_IN_ELECTION;
}
public object New_MSG_CG_RUN_IN_ELECTION()
{
return msg_MSG_CG_RUN_IN_ELECTION;
}
public void OnResponse_MSG_CG_RUN_IN_ELECTION(MemoryStream stream,out string msgName)
{
MSG_CG_RUN_IN_ELECTION MSG_CG_RUN_IN_ELECTION = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RUN_IN_ELECTION>(stream);
msgName = "MSG_CG_RUN_IN_ELECTION";
Parser.Parse(MSG_CG_RUN_IN_ELECTION);
}
public object Deserialize_MSG_CG_RUN_IN_ELECTION(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RUN_IN_ELECTION>(stream);
}

MSG_CG_CAMP_GATHER msg_MSG_CG_CAMP_GATHER;

public object Init_MSG_CG_CAMP_GATHER()
{
msg_MSG_CG_CAMP_GATHER = new MSG_CG_CAMP_GATHER();
return msg_MSG_CG_CAMP_GATHER;
}
public object Get_MSG_CG_CAMP_GATHER()
{
return msg_MSG_CG_CAMP_GATHER;
}
public object New_MSG_CG_CAMP_GATHER()
{
return msg_MSG_CG_CAMP_GATHER;
}
public void OnResponse_MSG_CG_CAMP_GATHER(MemoryStream stream,out string msgName)
{
MSG_CG_CAMP_GATHER MSG_CG_CAMP_GATHER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAMP_GATHER>(stream);
msgName = "MSG_CG_CAMP_GATHER";
Parser.Parse(MSG_CG_CAMP_GATHER);
}
public object Deserialize_MSG_CG_CAMP_GATHER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAMP_GATHER>(stream);
}

MSG_CG_GATHER_DIALOGUE_COMPLETE msg_MSG_CG_GATHER_DIALOGUE_COMPLETE;

public object Init_MSG_CG_GATHER_DIALOGUE_COMPLETE()
{
msg_MSG_CG_GATHER_DIALOGUE_COMPLETE = new MSG_CG_GATHER_DIALOGUE_COMPLETE();
return msg_MSG_CG_GATHER_DIALOGUE_COMPLETE;
}
public object Get_MSG_CG_GATHER_DIALOGUE_COMPLETE()
{
return msg_MSG_CG_GATHER_DIALOGUE_COMPLETE;
}
public object New_MSG_CG_GATHER_DIALOGUE_COMPLETE()
{
return msg_MSG_CG_GATHER_DIALOGUE_COMPLETE;
}
public void OnResponse_MSG_CG_GATHER_DIALOGUE_COMPLETE(MemoryStream stream,out string msgName)
{
MSG_CG_GATHER_DIALOGUE_COMPLETE MSG_CG_GATHER_DIALOGUE_COMPLETE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GATHER_DIALOGUE_COMPLETE>(stream);
msgName = "MSG_CG_GATHER_DIALOGUE_COMPLETE";
Parser.Parse(MSG_CG_GATHER_DIALOGUE_COMPLETE);
}
public object Deserialize_MSG_CG_GATHER_DIALOGUE_COMPLETE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GATHER_DIALOGUE_COMPLETE>(stream);
}

MSG_CG_GET_STARLEVEL msg_MSG_CG_GET_STARLEVEL;

public object Init_MSG_CG_GET_STARLEVEL()
{
msg_MSG_CG_GET_STARLEVEL = new MSG_CG_GET_STARLEVEL();
return msg_MSG_CG_GET_STARLEVEL;
}
public object Get_MSG_CG_GET_STARLEVEL()
{
return msg_MSG_CG_GET_STARLEVEL;
}
public object New_MSG_CG_GET_STARLEVEL()
{
return msg_MSG_CG_GET_STARLEVEL;
}
public void OnResponse_MSG_CG_GET_STARLEVEL(MemoryStream stream,out string msgName)
{
MSG_CG_GET_STARLEVEL MSG_CG_GET_STARLEVEL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_STARLEVEL>(stream);
msgName = "MSG_CG_GET_STARLEVEL";
Parser.Parse(MSG_CG_GET_STARLEVEL);
}
public object Deserialize_MSG_CG_GET_STARLEVEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_STARLEVEL>(stream);
}

MSG_CG_STAR_LEVELUP msg_MSG_CG_STAR_LEVELUP;

public object Init_MSG_CG_STAR_LEVELUP()
{
msg_MSG_CG_STAR_LEVELUP = new MSG_CG_STAR_LEVELUP();
return msg_MSG_CG_STAR_LEVELUP;
}
public object Get_MSG_CG_STAR_LEVELUP()
{
return msg_MSG_CG_STAR_LEVELUP;
}
public object New_MSG_CG_STAR_LEVELUP()
{
return msg_MSG_CG_STAR_LEVELUP;
}
public void OnResponse_MSG_CG_STAR_LEVELUP(MemoryStream stream,out string msgName)
{
MSG_CG_STAR_LEVELUP MSG_CG_STAR_LEVELUP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_STAR_LEVELUP>(stream);
msgName = "MSG_CG_STAR_LEVELUP";
Parser.Parse(MSG_CG_STAR_LEVELUP);
}
public object Deserialize_MSG_CG_STAR_LEVELUP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_STAR_LEVELUP>(stream);
}

MSG_CG_TEAM_TYPE_LIST msg_MSG_CG_TEAM_TYPE_LIST;

public object Init_MSG_CG_TEAM_TYPE_LIST()
{
msg_MSG_CG_TEAM_TYPE_LIST = new MSG_CG_TEAM_TYPE_LIST();
return msg_MSG_CG_TEAM_TYPE_LIST;
}
public object Get_MSG_CG_TEAM_TYPE_LIST()
{
return msg_MSG_CG_TEAM_TYPE_LIST;
}
public object New_MSG_CG_TEAM_TYPE_LIST()
{
return msg_MSG_CG_TEAM_TYPE_LIST;
}
public void OnResponse_MSG_CG_TEAM_TYPE_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_TEAM_TYPE_LIST MSG_CG_TEAM_TYPE_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TEAM_TYPE_LIST>(stream);
msgName = "MSG_CG_TEAM_TYPE_LIST";
Parser.Parse(MSG_CG_TEAM_TYPE_LIST);
}
public object Deserialize_MSG_CG_TEAM_TYPE_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TEAM_TYPE_LIST>(stream);
}

MSG_CG_CREATE_TEAM msg_MSG_CG_CREATE_TEAM;

public object Init_MSG_CG_CREATE_TEAM()
{
msg_MSG_CG_CREATE_TEAM = new MSG_CG_CREATE_TEAM();
return msg_MSG_CG_CREATE_TEAM;
}
public object Get_MSG_CG_CREATE_TEAM()
{
return msg_MSG_CG_CREATE_TEAM;
}
public object New_MSG_CG_CREATE_TEAM()
{
return msg_MSG_CG_CREATE_TEAM;
}
public void OnResponse_MSG_CG_CREATE_TEAM(MemoryStream stream,out string msgName)
{
MSG_CG_CREATE_TEAM MSG_CG_CREATE_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CREATE_TEAM>(stream);
msgName = "MSG_CG_CREATE_TEAM";
Parser.Parse(MSG_CG_CREATE_TEAM);
}
public object Deserialize_MSG_CG_CREATE_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CREATE_TEAM>(stream);
}

MSG_CG_JOIN_TEAM msg_MSG_CG_JOIN_TEAM;

public object Init_MSG_CG_JOIN_TEAM()
{
msg_MSG_CG_JOIN_TEAM = new MSG_CG_JOIN_TEAM();
return msg_MSG_CG_JOIN_TEAM;
}
public object Get_MSG_CG_JOIN_TEAM()
{
return msg_MSG_CG_JOIN_TEAM;
}
public object New_MSG_CG_JOIN_TEAM()
{
return msg_MSG_CG_JOIN_TEAM;
}
public void OnResponse_MSG_CG_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_CG_JOIN_TEAM MSG_CG_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_JOIN_TEAM>(stream);
msgName = "MSG_CG_JOIN_TEAM";
Parser.Parse(MSG_CG_JOIN_TEAM);
}
public object Deserialize_MSG_CG_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_JOIN_TEAM>(stream);
}

MSG_CG_QUIT_TEAM msg_MSG_CG_QUIT_TEAM;

public object Init_MSG_CG_QUIT_TEAM()
{
msg_MSG_CG_QUIT_TEAM = new MSG_CG_QUIT_TEAM();
return msg_MSG_CG_QUIT_TEAM;
}
public object Get_MSG_CG_QUIT_TEAM()
{
return msg_MSG_CG_QUIT_TEAM;
}
public object New_MSG_CG_QUIT_TEAM()
{
return msg_MSG_CG_QUIT_TEAM;
}
public void OnResponse_MSG_CG_QUIT_TEAM(MemoryStream stream,out string msgName)
{
MSG_CG_QUIT_TEAM MSG_CG_QUIT_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_QUIT_TEAM>(stream);
msgName = "MSG_CG_QUIT_TEAM";
Parser.Parse(MSG_CG_QUIT_TEAM);
}
public object Deserialize_MSG_CG_QUIT_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_QUIT_TEAM>(stream);
}

MSG_CG_KICK_TEAM_MEMBER msg_MSG_CG_KICK_TEAM_MEMBER;

public object Init_MSG_CG_KICK_TEAM_MEMBER()
{
msg_MSG_CG_KICK_TEAM_MEMBER = new MSG_CG_KICK_TEAM_MEMBER();
return msg_MSG_CG_KICK_TEAM_MEMBER;
}
public object Get_MSG_CG_KICK_TEAM_MEMBER()
{
return msg_MSG_CG_KICK_TEAM_MEMBER;
}
public object New_MSG_CG_KICK_TEAM_MEMBER()
{
return msg_MSG_CG_KICK_TEAM_MEMBER;
}
public void OnResponse_MSG_CG_KICK_TEAM_MEMBER(MemoryStream stream,out string msgName)
{
MSG_CG_KICK_TEAM_MEMBER MSG_CG_KICK_TEAM_MEMBER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_KICK_TEAM_MEMBER>(stream);
msgName = "MSG_CG_KICK_TEAM_MEMBER";
Parser.Parse(MSG_CG_KICK_TEAM_MEMBER);
}
public object Deserialize_MSG_CG_KICK_TEAM_MEMBER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_KICK_TEAM_MEMBER>(stream);
}

MSG_CG_TRANDSFER_CAPTAIN msg_MSG_CG_TRANDSFER_CAPTAIN;

public object Init_MSG_CG_TRANDSFER_CAPTAIN()
{
msg_MSG_CG_TRANDSFER_CAPTAIN = new MSG_CG_TRANDSFER_CAPTAIN();
return msg_MSG_CG_TRANDSFER_CAPTAIN;
}
public object Get_MSG_CG_TRANDSFER_CAPTAIN()
{
return msg_MSG_CG_TRANDSFER_CAPTAIN;
}
public object New_MSG_CG_TRANDSFER_CAPTAIN()
{
return msg_MSG_CG_TRANDSFER_CAPTAIN;
}
public void OnResponse_MSG_CG_TRANDSFER_CAPTAIN(MemoryStream stream,out string msgName)
{
MSG_CG_TRANDSFER_CAPTAIN MSG_CG_TRANDSFER_CAPTAIN = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TRANDSFER_CAPTAIN>(stream);
msgName = "MSG_CG_TRANDSFER_CAPTAIN";
Parser.Parse(MSG_CG_TRANDSFER_CAPTAIN);
}
public object Deserialize_MSG_CG_TRANDSFER_CAPTAIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TRANDSFER_CAPTAIN>(stream);
}

MSG_CG_ASK_JOIN_TEAM msg_MSG_CG_ASK_JOIN_TEAM;

public object Init_MSG_CG_ASK_JOIN_TEAM()
{
msg_MSG_CG_ASK_JOIN_TEAM = new MSG_CG_ASK_JOIN_TEAM();
return msg_MSG_CG_ASK_JOIN_TEAM;
}
public object Get_MSG_CG_ASK_JOIN_TEAM()
{
return msg_MSG_CG_ASK_JOIN_TEAM;
}
public object New_MSG_CG_ASK_JOIN_TEAM()
{
return msg_MSG_CG_ASK_JOIN_TEAM;
}
public void OnResponse_MSG_CG_ASK_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_CG_ASK_JOIN_TEAM MSG_CG_ASK_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ASK_JOIN_TEAM>(stream);
msgName = "MSG_CG_ASK_JOIN_TEAM";
Parser.Parse(MSG_CG_ASK_JOIN_TEAM);
}
public object Deserialize_MSG_CG_ASK_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ASK_JOIN_TEAM>(stream);
}

MSG_CG_INVITE_JOIN_TEAM msg_MSG_CG_INVITE_JOIN_TEAM;

public object Init_MSG_CG_INVITE_JOIN_TEAM()
{
msg_MSG_CG_INVITE_JOIN_TEAM = new MSG_CG_INVITE_JOIN_TEAM();
return msg_MSG_CG_INVITE_JOIN_TEAM;
}
public object Get_MSG_CG_INVITE_JOIN_TEAM()
{
return msg_MSG_CG_INVITE_JOIN_TEAM;
}
public object New_MSG_CG_INVITE_JOIN_TEAM()
{
return msg_MSG_CG_INVITE_JOIN_TEAM;
}
public void OnResponse_MSG_CG_INVITE_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_CG_INVITE_JOIN_TEAM MSG_CG_INVITE_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INVITE_JOIN_TEAM>(stream);
msgName = "MSG_CG_INVITE_JOIN_TEAM";
Parser.Parse(MSG_CG_INVITE_JOIN_TEAM);
}
public object Deserialize_MSG_CG_INVITE_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INVITE_JOIN_TEAM>(stream);
}

MSG_CG_ANSWER_INVITE_JOIN_TEAM msg_MSG_CG_ANSWER_INVITE_JOIN_TEAM;

public object Init_MSG_CG_ANSWER_INVITE_JOIN_TEAM()
{
msg_MSG_CG_ANSWER_INVITE_JOIN_TEAM = new MSG_CG_ANSWER_INVITE_JOIN_TEAM();
return msg_MSG_CG_ANSWER_INVITE_JOIN_TEAM;
}
public object Get_MSG_CG_ANSWER_INVITE_JOIN_TEAM()
{
return msg_MSG_CG_ANSWER_INVITE_JOIN_TEAM;
}
public object New_MSG_CG_ANSWER_INVITE_JOIN_TEAM()
{
return msg_MSG_CG_ANSWER_INVITE_JOIN_TEAM;
}
public void OnResponse_MSG_CG_ANSWER_INVITE_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_CG_ANSWER_INVITE_JOIN_TEAM MSG_CG_ANSWER_INVITE_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ANSWER_INVITE_JOIN_TEAM>(stream);
msgName = "MSG_CG_ANSWER_INVITE_JOIN_TEAM";
Parser.Parse(MSG_CG_ANSWER_INVITE_JOIN_TEAM);
}
public object Deserialize_MSG_CG_ANSWER_INVITE_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ANSWER_INVITE_JOIN_TEAM>(stream);
}

MSG_CG_ASK_FOLLOW_CAPTAIN msg_MSG_CG_ASK_FOLLOW_CAPTAIN;

public object Init_MSG_CG_ASK_FOLLOW_CAPTAIN()
{
msg_MSG_CG_ASK_FOLLOW_CAPTAIN = new MSG_CG_ASK_FOLLOW_CAPTAIN();
return msg_MSG_CG_ASK_FOLLOW_CAPTAIN;
}
public object Get_MSG_CG_ASK_FOLLOW_CAPTAIN()
{
return msg_MSG_CG_ASK_FOLLOW_CAPTAIN;
}
public object New_MSG_CG_ASK_FOLLOW_CAPTAIN()
{
return msg_MSG_CG_ASK_FOLLOW_CAPTAIN;
}
public void OnResponse_MSG_CG_ASK_FOLLOW_CAPTAIN(MemoryStream stream,out string msgName)
{
MSG_CG_ASK_FOLLOW_CAPTAIN MSG_CG_ASK_FOLLOW_CAPTAIN = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ASK_FOLLOW_CAPTAIN>(stream);
msgName = "MSG_CG_ASK_FOLLOW_CAPTAIN";
Parser.Parse(MSG_CG_ASK_FOLLOW_CAPTAIN);
}
public object Deserialize_MSG_CG_ASK_FOLLOW_CAPTAIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ASK_FOLLOW_CAPTAIN>(stream);
}

MSG_CG_CHANGE_TEAM_TYPE msg_MSG_CG_CHANGE_TEAM_TYPE;

public object Init_MSG_CG_CHANGE_TEAM_TYPE()
{
msg_MSG_CG_CHANGE_TEAM_TYPE = new MSG_CG_CHANGE_TEAM_TYPE();
return msg_MSG_CG_CHANGE_TEAM_TYPE;
}
public object Get_MSG_CG_CHANGE_TEAM_TYPE()
{
return msg_MSG_CG_CHANGE_TEAM_TYPE;
}
public object New_MSG_CG_CHANGE_TEAM_TYPE()
{
return msg_MSG_CG_CHANGE_TEAM_TYPE;
}
public void OnResponse_MSG_CG_CHANGE_TEAM_TYPE(MemoryStream stream,out string msgName)
{
MSG_CG_CHANGE_TEAM_TYPE MSG_CG_CHANGE_TEAM_TYPE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHANGE_TEAM_TYPE>(stream);
msgName = "MSG_CG_CHANGE_TEAM_TYPE";
Parser.Parse(MSG_CG_CHANGE_TEAM_TYPE);
}
public object Deserialize_MSG_CG_CHANGE_TEAM_TYPE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHANGE_TEAM_TYPE>(stream);
}

MSG_CG_TEAM_RELIVE_TEAMMEMBER msg_MSG_CG_TEAM_RELIVE_TEAMMEMBER;

public object Init_MSG_CG_TEAM_RELIVE_TEAMMEMBER()
{
msg_MSG_CG_TEAM_RELIVE_TEAMMEMBER = new MSG_CG_TEAM_RELIVE_TEAMMEMBER();
return msg_MSG_CG_TEAM_RELIVE_TEAMMEMBER;
}
public object Get_MSG_CG_TEAM_RELIVE_TEAMMEMBER()
{
return msg_MSG_CG_TEAM_RELIVE_TEAMMEMBER;
}
public object New_MSG_CG_TEAM_RELIVE_TEAMMEMBER()
{
return msg_MSG_CG_TEAM_RELIVE_TEAMMEMBER;
}
public void OnResponse_MSG_CG_TEAM_RELIVE_TEAMMEMBER(MemoryStream stream,out string msgName)
{
MSG_CG_TEAM_RELIVE_TEAMMEMBER MSG_CG_TEAM_RELIVE_TEAMMEMBER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TEAM_RELIVE_TEAMMEMBER>(stream);
msgName = "MSG_CG_TEAM_RELIVE_TEAMMEMBER";
Parser.Parse(MSG_CG_TEAM_RELIVE_TEAMMEMBER);
}
public object Deserialize_MSG_CG_TEAM_RELIVE_TEAMMEMBER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TEAM_RELIVE_TEAMMEMBER>(stream);
}

MSG_CG_NEED_TEAM_HELP msg_MSG_CG_NEED_TEAM_HELP;

public object Init_MSG_CG_NEED_TEAM_HELP()
{
msg_MSG_CG_NEED_TEAM_HELP = new MSG_CG_NEED_TEAM_HELP();
return msg_MSG_CG_NEED_TEAM_HELP;
}
public object Get_MSG_CG_NEED_TEAM_HELP()
{
return msg_MSG_CG_NEED_TEAM_HELP;
}
public object New_MSG_CG_NEED_TEAM_HELP()
{
return msg_MSG_CG_NEED_TEAM_HELP;
}
public void OnResponse_MSG_CG_NEED_TEAM_HELP(MemoryStream stream,out string msgName)
{
MSG_CG_NEED_TEAM_HELP MSG_CG_NEED_TEAM_HELP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_NEED_TEAM_HELP>(stream);
msgName = "MSG_CG_NEED_TEAM_HELP";
Parser.Parse(MSG_CG_NEED_TEAM_HELP);
}
public object Deserialize_MSG_CG_NEED_TEAM_HELP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_NEED_TEAM_HELP>(stream);
}

MSG_CG_RESPONSE_TEAM_HELP msg_MSG_CG_RESPONSE_TEAM_HELP;

public object Init_MSG_CG_RESPONSE_TEAM_HELP()
{
msg_MSG_CG_RESPONSE_TEAM_HELP = new MSG_CG_RESPONSE_TEAM_HELP();
return msg_MSG_CG_RESPONSE_TEAM_HELP;
}
public object Get_MSG_CG_RESPONSE_TEAM_HELP()
{
return msg_MSG_CG_RESPONSE_TEAM_HELP;
}
public object New_MSG_CG_RESPONSE_TEAM_HELP()
{
return msg_MSG_CG_RESPONSE_TEAM_HELP;
}
public void OnResponse_MSG_CG_RESPONSE_TEAM_HELP(MemoryStream stream,out string msgName)
{
MSG_CG_RESPONSE_TEAM_HELP MSG_CG_RESPONSE_TEAM_HELP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RESPONSE_TEAM_HELP>(stream);
msgName = "MSG_CG_RESPONSE_TEAM_HELP";
Parser.Parse(MSG_CG_RESPONSE_TEAM_HELP);
}
public object Deserialize_MSG_CG_RESPONSE_TEAM_HELP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RESPONSE_TEAM_HELP>(stream);
}

MSG_CG_RELIVE_HERO msg_MSG_CG_RELIVE_HERO;

public object Init_MSG_CG_RELIVE_HERO()
{
msg_MSG_CG_RELIVE_HERO = new MSG_CG_RELIVE_HERO();
return msg_MSG_CG_RELIVE_HERO;
}
public object Get_MSG_CG_RELIVE_HERO()
{
return msg_MSG_CG_RELIVE_HERO;
}
public object New_MSG_CG_RELIVE_HERO()
{
return msg_MSG_CG_RELIVE_HERO;
}
public void OnResponse_MSG_CG_RELIVE_HERO(MemoryStream stream,out string msgName)
{
MSG_CG_RELIVE_HERO MSG_CG_RELIVE_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RELIVE_HERO>(stream);
msgName = "MSG_CG_RELIVE_HERO";
Parser.Parse(MSG_CG_RELIVE_HERO);
}
public object Deserialize_MSG_CG_RELIVE_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RELIVE_HERO>(stream);
}

MSG_CG_TRY_ASK_FOLLOW_CAPTAIN msg_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN;

public object Init_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN()
{
msg_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN = new MSG_CG_TRY_ASK_FOLLOW_CAPTAIN();
return msg_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN;
}
public object Get_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN()
{
return msg_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN;
}
public object New_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN()
{
return msg_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN;
}
public void OnResponse_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN(MemoryStream stream,out string msgName)
{
MSG_CG_TRY_ASK_FOLLOW_CAPTAIN MSG_CG_TRY_ASK_FOLLOW_CAPTAIN = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TRY_ASK_FOLLOW_CAPTAIN>(stream);
msgName = "MSG_CG_TRY_ASK_FOLLOW_CAPTAIN";
Parser.Parse(MSG_CG_TRY_ASK_FOLLOW_CAPTAIN);
}
public object Deserialize_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TRY_ASK_FOLLOW_CAPTAIN>(stream);
}

MSG_CG_INVITE_FRIEND_JOIN_TEAM msg_MSG_CG_INVITE_FRIEND_JOIN_TEAM;

public object Init_MSG_CG_INVITE_FRIEND_JOIN_TEAM()
{
msg_MSG_CG_INVITE_FRIEND_JOIN_TEAM = new MSG_CG_INVITE_FRIEND_JOIN_TEAM();
return msg_MSG_CG_INVITE_FRIEND_JOIN_TEAM;
}
public object Get_MSG_CG_INVITE_FRIEND_JOIN_TEAM()
{
return msg_MSG_CG_INVITE_FRIEND_JOIN_TEAM;
}
public object New_MSG_CG_INVITE_FRIEND_JOIN_TEAM()
{
return msg_MSG_CG_INVITE_FRIEND_JOIN_TEAM;
}
public void OnResponse_MSG_CG_INVITE_FRIEND_JOIN_TEAM(MemoryStream stream,out string msgName)
{
MSG_CG_INVITE_FRIEND_JOIN_TEAM MSG_CG_INVITE_FRIEND_JOIN_TEAM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INVITE_FRIEND_JOIN_TEAM>(stream);
msgName = "MSG_CG_INVITE_FRIEND_JOIN_TEAM";
Parser.Parse(MSG_CG_INVITE_FRIEND_JOIN_TEAM);
}
public object Deserialize_MSG_CG_INVITE_FRIEND_JOIN_TEAM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INVITE_FRIEND_JOIN_TEAM>(stream);
}

MSG_CG_QUIT_TEAM_INDUNGEON msg_MSG_CG_QUIT_TEAM_INDUNGEON;

public object Init_MSG_CG_QUIT_TEAM_INDUNGEON()
{
msg_MSG_CG_QUIT_TEAM_INDUNGEON = new MSG_CG_QUIT_TEAM_INDUNGEON();
return msg_MSG_CG_QUIT_TEAM_INDUNGEON;
}
public object Get_MSG_CG_QUIT_TEAM_INDUNGEON()
{
return msg_MSG_CG_QUIT_TEAM_INDUNGEON;
}
public object New_MSG_CG_QUIT_TEAM_INDUNGEON()
{
return msg_MSG_CG_QUIT_TEAM_INDUNGEON;
}
public void OnResponse_MSG_CG_QUIT_TEAM_INDUNGEON(MemoryStream stream,out string msgName)
{
MSG_CG_QUIT_TEAM_INDUNGEON MSG_CG_QUIT_TEAM_INDUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_QUIT_TEAM_INDUNGEON>(stream);
msgName = "MSG_CG_QUIT_TEAM_INDUNGEON";
Parser.Parse(MSG_CG_QUIT_TEAM_INDUNGEON);
}
public object Deserialize_MSG_CG_QUIT_TEAM_INDUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_QUIT_TEAM_INDUNGEON>(stream);
}

MSG_CG_CREATE_DUNGEON msg_MSG_CG_CREATE_DUNGEON;

public object Init_MSG_CG_CREATE_DUNGEON()
{
msg_MSG_CG_CREATE_DUNGEON = new MSG_CG_CREATE_DUNGEON();
return msg_MSG_CG_CREATE_DUNGEON;
}
public object Get_MSG_CG_CREATE_DUNGEON()
{
return msg_MSG_CG_CREATE_DUNGEON;
}
public object New_MSG_CG_CREATE_DUNGEON()
{
return msg_MSG_CG_CREATE_DUNGEON;
}
public void OnResponse_MSG_CG_CREATE_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_CG_CREATE_DUNGEON MSG_CG_CREATE_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CREATE_DUNGEON>(stream);
msgName = "MSG_CG_CREATE_DUNGEON";
Parser.Parse(MSG_CG_CREATE_DUNGEON);
}
public object Deserialize_MSG_CG_CREATE_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CREATE_DUNGEON>(stream);
}

MSG_CG_LEAVE_DUNGEON msg_MSG_CG_LEAVE_DUNGEON;

public object Init_MSG_CG_LEAVE_DUNGEON()
{
msg_MSG_CG_LEAVE_DUNGEON = new MSG_CG_LEAVE_DUNGEON();
return msg_MSG_CG_LEAVE_DUNGEON;
}
public object Get_MSG_CG_LEAVE_DUNGEON()
{
return msg_MSG_CG_LEAVE_DUNGEON;
}
public object New_MSG_CG_LEAVE_DUNGEON()
{
return msg_MSG_CG_LEAVE_DUNGEON;
}
public void OnResponse_MSG_CG_LEAVE_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_CG_LEAVE_DUNGEON MSG_CG_LEAVE_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LEAVE_DUNGEON>(stream);
msgName = "MSG_CG_LEAVE_DUNGEON";
Parser.Parse(MSG_CG_LEAVE_DUNGEON);
}
public object Deserialize_MSG_CG_LEAVE_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LEAVE_DUNGEON>(stream);
}

MSG_CG_DUNGEON_STOP_BATTLE msg_MSG_CG_DUNGEON_STOP_BATTLE;

public object Init_MSG_CG_DUNGEON_STOP_BATTLE()
{
msg_MSG_CG_DUNGEON_STOP_BATTLE = new MSG_CG_DUNGEON_STOP_BATTLE();
return msg_MSG_CG_DUNGEON_STOP_BATTLE;
}
public object Get_MSG_CG_DUNGEON_STOP_BATTLE()
{
return msg_MSG_CG_DUNGEON_STOP_BATTLE;
}
public object New_MSG_CG_DUNGEON_STOP_BATTLE()
{
return msg_MSG_CG_DUNGEON_STOP_BATTLE;
}
public void OnResponse_MSG_CG_DUNGEON_STOP_BATTLE(MemoryStream stream,out string msgName)
{
MSG_CG_DUNGEON_STOP_BATTLE MSG_CG_DUNGEON_STOP_BATTLE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_STOP_BATTLE>(stream);
msgName = "MSG_CG_DUNGEON_STOP_BATTLE";
Parser.Parse(MSG_CG_DUNGEON_STOP_BATTLE);
}
public object Deserialize_MSG_CG_DUNGEON_STOP_BATTLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_STOP_BATTLE>(stream);
}

MSG_CG_DUNGEON_RESULT msg_MSG_CG_DUNGEON_RESULT;

public object Init_MSG_CG_DUNGEON_RESULT()
{
msg_MSG_CG_DUNGEON_RESULT = new MSG_CG_DUNGEON_RESULT();
return msg_MSG_CG_DUNGEON_RESULT;
}
public object Get_MSG_CG_DUNGEON_RESULT()
{
return msg_MSG_CG_DUNGEON_RESULT;
}
public object New_MSG_CG_DUNGEON_RESULT()
{
return msg_MSG_CG_DUNGEON_RESULT;
}
public void OnResponse_MSG_CG_DUNGEON_RESULT(MemoryStream stream,out string msgName)
{
MSG_CG_DUNGEON_RESULT MSG_CG_DUNGEON_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_RESULT>(stream);
msgName = "MSG_CG_DUNGEON_RESULT";
Parser.Parse(MSG_CG_DUNGEON_RESULT);
}
public object Deserialize_MSG_CG_DUNGEON_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_RESULT>(stream);
}

MSG_CG_DUNGEON_BATTLE_DATA msg_MSG_CG_DUNGEON_BATTLE_DATA;

public object Init_MSG_CG_DUNGEON_BATTLE_DATA()
{
msg_MSG_CG_DUNGEON_BATTLE_DATA = new MSG_CG_DUNGEON_BATTLE_DATA();
return msg_MSG_CG_DUNGEON_BATTLE_DATA;
}
public object Get_MSG_CG_DUNGEON_BATTLE_DATA()
{
return msg_MSG_CG_DUNGEON_BATTLE_DATA;
}
public object New_MSG_CG_DUNGEON_BATTLE_DATA()
{
return msg_MSG_CG_DUNGEON_BATTLE_DATA;
}
public void OnResponse_MSG_CG_DUNGEON_BATTLE_DATA(MemoryStream stream,out string msgName)
{
MSG_CG_DUNGEON_BATTLE_DATA MSG_CG_DUNGEON_BATTLE_DATA = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_BATTLE_DATA>(stream);
msgName = "MSG_CG_DUNGEON_BATTLE_DATA";
Parser.Parse(MSG_CG_DUNGEON_BATTLE_DATA);
}
public object Deserialize_MSG_CG_DUNGEON_BATTLE_DATA(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_BATTLE_DATA>(stream);
}

MSG_CG_VERIFY_QUIT_DUNGEON msg_MSG_CG_VERIFY_QUIT_DUNGEON;

public object Init_MSG_CG_VERIFY_QUIT_DUNGEON()
{
msg_MSG_CG_VERIFY_QUIT_DUNGEON = new MSG_CG_VERIFY_QUIT_DUNGEON();
return msg_MSG_CG_VERIFY_QUIT_DUNGEON;
}
public object Get_MSG_CG_VERIFY_QUIT_DUNGEON()
{
return msg_MSG_CG_VERIFY_QUIT_DUNGEON;
}
public object New_MSG_CG_VERIFY_QUIT_DUNGEON()
{
return msg_MSG_CG_VERIFY_QUIT_DUNGEON;
}
public void OnResponse_MSG_CG_VERIFY_QUIT_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_CG_VERIFY_QUIT_DUNGEON MSG_CG_VERIFY_QUIT_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_VERIFY_QUIT_DUNGEON>(stream);
msgName = "MSG_CG_VERIFY_QUIT_DUNGEON";
Parser.Parse(MSG_CG_VERIFY_QUIT_DUNGEON);
}
public object Deserialize_MSG_CG_VERIFY_QUIT_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_VERIFY_QUIT_DUNGEON>(stream);
}

MSG_CG_DUNGEON_SKIP_BATTLE msg_MSG_CG_DUNGEON_SKIP_BATTLE;

public object Init_MSG_CG_DUNGEON_SKIP_BATTLE()
{
msg_MSG_CG_DUNGEON_SKIP_BATTLE = new MSG_CG_DUNGEON_SKIP_BATTLE();
return msg_MSG_CG_DUNGEON_SKIP_BATTLE;
}
public object Get_MSG_CG_DUNGEON_SKIP_BATTLE()
{
return msg_MSG_CG_DUNGEON_SKIP_BATTLE;
}
public object New_MSG_CG_DUNGEON_SKIP_BATTLE()
{
return msg_MSG_CG_DUNGEON_SKIP_BATTLE;
}
public void OnResponse_MSG_CG_DUNGEON_SKIP_BATTLE(MemoryStream stream,out string msgName)
{
MSG_CG_DUNGEON_SKIP_BATTLE MSG_CG_DUNGEON_SKIP_BATTLE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_SKIP_BATTLE>(stream);
msgName = "MSG_CG_DUNGEON_SKIP_BATTLE";
Parser.Parse(MSG_CG_DUNGEON_SKIP_BATTLE);
}
public object Deserialize_MSG_CG_DUNGEON_SKIP_BATTLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_SKIP_BATTLE>(stream);
}

MSG_CG_DUNGEON_SPEED_UP msg_MSG_CG_DUNGEON_SPEED_UP;

public object Init_MSG_CG_DUNGEON_SPEED_UP()
{
msg_MSG_CG_DUNGEON_SPEED_UP = new MSG_CG_DUNGEON_SPEED_UP();
return msg_MSG_CG_DUNGEON_SPEED_UP;
}
public object Get_MSG_CG_DUNGEON_SPEED_UP()
{
return msg_MSG_CG_DUNGEON_SPEED_UP;
}
public object New_MSG_CG_DUNGEON_SPEED_UP()
{
return msg_MSG_CG_DUNGEON_SPEED_UP;
}
public void OnResponse_MSG_CG_DUNGEON_SPEED_UP(MemoryStream stream,out string msgName)
{
MSG_CG_DUNGEON_SPEED_UP MSG_CG_DUNGEON_SPEED_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_SPEED_UP>(stream);
msgName = "MSG_CG_DUNGEON_SPEED_UP";
Parser.Parse(MSG_CG_DUNGEON_SPEED_UP);
}
public object Deserialize_MSG_CG_DUNGEON_SPEED_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DUNGEON_SPEED_UP>(stream);
}

MSG_CG_ABSORB_SOULRING msg_MSG_CG_ABSORB_SOULRING;

public object Init_MSG_CG_ABSORB_SOULRING()
{
msg_MSG_CG_ABSORB_SOULRING = new MSG_CG_ABSORB_SOULRING();
return msg_MSG_CG_ABSORB_SOULRING;
}
public object Get_MSG_CG_ABSORB_SOULRING()
{
return msg_MSG_CG_ABSORB_SOULRING;
}
public object New_MSG_CG_ABSORB_SOULRING()
{
return msg_MSG_CG_ABSORB_SOULRING;
}
public void OnResponse_MSG_CG_ABSORB_SOULRING(MemoryStream stream,out string msgName)
{
MSG_CG_ABSORB_SOULRING MSG_CG_ABSORB_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ABSORB_SOULRING>(stream);
msgName = "MSG_CG_ABSORB_SOULRING";
Parser.Parse(MSG_CG_ABSORB_SOULRING);
}
public object Deserialize_MSG_CG_ABSORB_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ABSORB_SOULRING>(stream);
}

MSG_CG_HELP_ABSORB_SOULRING msg_MSG_CG_HELP_ABSORB_SOULRING;

public object Init_MSG_CG_HELP_ABSORB_SOULRING()
{
msg_MSG_CG_HELP_ABSORB_SOULRING = new MSG_CG_HELP_ABSORB_SOULRING();
return msg_MSG_CG_HELP_ABSORB_SOULRING;
}
public object Get_MSG_CG_HELP_ABSORB_SOULRING()
{
return msg_MSG_CG_HELP_ABSORB_SOULRING;
}
public object New_MSG_CG_HELP_ABSORB_SOULRING()
{
return msg_MSG_CG_HELP_ABSORB_SOULRING;
}
public void OnResponse_MSG_CG_HELP_ABSORB_SOULRING(MemoryStream stream,out string msgName)
{
MSG_CG_HELP_ABSORB_SOULRING MSG_CG_HELP_ABSORB_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HELP_ABSORB_SOULRING>(stream);
msgName = "MSG_CG_HELP_ABSORB_SOULRING";
Parser.Parse(MSG_CG_HELP_ABSORB_SOULRING);
}
public object Deserialize_MSG_CG_HELP_ABSORB_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HELP_ABSORB_SOULRING>(stream);
}

MSG_CG_GET_ABSORBINFO msg_MSG_CG_GET_ABSORBINFO;

public object Init_MSG_CG_GET_ABSORBINFO()
{
msg_MSG_CG_GET_ABSORBINFO = new MSG_CG_GET_ABSORBINFO();
return msg_MSG_CG_GET_ABSORBINFO;
}
public object Get_MSG_CG_GET_ABSORBINFO()
{
return msg_MSG_CG_GET_ABSORBINFO;
}
public object New_MSG_CG_GET_ABSORBINFO()
{
return msg_MSG_CG_GET_ABSORBINFO;
}
public void OnResponse_MSG_CG_GET_ABSORBINFO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_ABSORBINFO MSG_CG_GET_ABSORBINFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_ABSORBINFO>(stream);
msgName = "MSG_CG_GET_ABSORBINFO";
Parser.Parse(MSG_CG_GET_ABSORBINFO);
}
public object Deserialize_MSG_CG_GET_ABSORBINFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_ABSORBINFO>(stream);
}

MSG_CG_CANCEL_ABSORB msg_MSG_CG_CANCEL_ABSORB;

public object Init_MSG_CG_CANCEL_ABSORB()
{
msg_MSG_CG_CANCEL_ABSORB = new MSG_CG_CANCEL_ABSORB();
return msg_MSG_CG_CANCEL_ABSORB;
}
public object Get_MSG_CG_CANCEL_ABSORB()
{
return msg_MSG_CG_CANCEL_ABSORB;
}
public object New_MSG_CG_CANCEL_ABSORB()
{
return msg_MSG_CG_CANCEL_ABSORB;
}
public void OnResponse_MSG_CG_CANCEL_ABSORB(MemoryStream stream,out string msgName)
{
MSG_CG_CANCEL_ABSORB MSG_CG_CANCEL_ABSORB = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CANCEL_ABSORB>(stream);
msgName = "MSG_CG_CANCEL_ABSORB";
Parser.Parse(MSG_CG_CANCEL_ABSORB);
}
public object Deserialize_MSG_CG_CANCEL_ABSORB(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CANCEL_ABSORB>(stream);
}

MSG_CG_ABSORB_FINISH msg_MSG_CG_ABSORB_FINISH;

public object Init_MSG_CG_ABSORB_FINISH()
{
msg_MSG_CG_ABSORB_FINISH = new MSG_CG_ABSORB_FINISH();
return msg_MSG_CG_ABSORB_FINISH;
}
public object Get_MSG_CG_ABSORB_FINISH()
{
return msg_MSG_CG_ABSORB_FINISH;
}
public object New_MSG_CG_ABSORB_FINISH()
{
return msg_MSG_CG_ABSORB_FINISH;
}
public void OnResponse_MSG_CG_ABSORB_FINISH(MemoryStream stream,out string msgName)
{
MSG_CG_ABSORB_FINISH MSG_CG_ABSORB_FINISH = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ABSORB_FINISH>(stream);
msgName = "MSG_CG_ABSORB_FINISH";
Parser.Parse(MSG_CG_ABSORB_FINISH);
}
public object Deserialize_MSG_CG_ABSORB_FINISH(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ABSORB_FINISH>(stream);
}

MSG_CG_GET_HELP_THANKS_LIST msg_MSG_CG_GET_HELP_THANKS_LIST;

public object Init_MSG_CG_GET_HELP_THANKS_LIST()
{
msg_MSG_CG_GET_HELP_THANKS_LIST = new MSG_CG_GET_HELP_THANKS_LIST();
return msg_MSG_CG_GET_HELP_THANKS_LIST;
}
public object Get_MSG_CG_GET_HELP_THANKS_LIST()
{
return msg_MSG_CG_GET_HELP_THANKS_LIST;
}
public object New_MSG_CG_GET_HELP_THANKS_LIST()
{
return msg_MSG_CG_GET_HELP_THANKS_LIST;
}
public void OnResponse_MSG_CG_GET_HELP_THANKS_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_GET_HELP_THANKS_LIST MSG_CG_GET_HELP_THANKS_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_HELP_THANKS_LIST>(stream);
msgName = "MSG_CG_GET_HELP_THANKS_LIST";
Parser.Parse(MSG_CG_GET_HELP_THANKS_LIST);
}
public object Deserialize_MSG_CG_GET_HELP_THANKS_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_HELP_THANKS_LIST>(stream);
}

MSG_CG_THANK_FRIEND msg_MSG_CG_THANK_FRIEND;

public object Init_MSG_CG_THANK_FRIEND()
{
msg_MSG_CG_THANK_FRIEND = new MSG_CG_THANK_FRIEND();
return msg_MSG_CG_THANK_FRIEND;
}
public object Get_MSG_CG_THANK_FRIEND()
{
return msg_MSG_CG_THANK_FRIEND;
}
public object New_MSG_CG_THANK_FRIEND()
{
return msg_MSG_CG_THANK_FRIEND;
}
public void OnResponse_MSG_CG_THANK_FRIEND(MemoryStream stream,out string msgName)
{
MSG_CG_THANK_FRIEND MSG_CG_THANK_FRIEND = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_THANK_FRIEND>(stream);
msgName = "MSG_CG_THANK_FRIEND";
Parser.Parse(MSG_CG_THANK_FRIEND);
}
public object Deserialize_MSG_CG_THANK_FRIEND(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_THANK_FRIEND>(stream);
}

MSG_CG_ENHANCE_SOULRING msg_MSG_CG_ENHANCE_SOULRING;

public object Init_MSG_CG_ENHANCE_SOULRING()
{
msg_MSG_CG_ENHANCE_SOULRING = new MSG_CG_ENHANCE_SOULRING();
return msg_MSG_CG_ENHANCE_SOULRING;
}
public object Get_MSG_CG_ENHANCE_SOULRING()
{
return msg_MSG_CG_ENHANCE_SOULRING;
}
public object New_MSG_CG_ENHANCE_SOULRING()
{
return msg_MSG_CG_ENHANCE_SOULRING;
}
public void OnResponse_MSG_CG_ENHANCE_SOULRING(MemoryStream stream,out string msgName)
{
MSG_CG_ENHANCE_SOULRING MSG_CG_ENHANCE_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ENHANCE_SOULRING>(stream);
msgName = "MSG_CG_ENHANCE_SOULRING";
Parser.Parse(MSG_CG_ENHANCE_SOULRING);
}
public object Deserialize_MSG_CG_ENHANCE_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ENHANCE_SOULRING>(stream);
}

MSG_CG_GET_All_ABSORBINFO msg_MSG_CG_GET_All_ABSORBINFO;

public object Init_MSG_CG_GET_All_ABSORBINFO()
{
msg_MSG_CG_GET_All_ABSORBINFO = new MSG_CG_GET_All_ABSORBINFO();
return msg_MSG_CG_GET_All_ABSORBINFO;
}
public object Get_MSG_CG_GET_All_ABSORBINFO()
{
return msg_MSG_CG_GET_All_ABSORBINFO;
}
public object New_MSG_CG_GET_All_ABSORBINFO()
{
return msg_MSG_CG_GET_All_ABSORBINFO;
}
public void OnResponse_MSG_CG_GET_All_ABSORBINFO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_All_ABSORBINFO MSG_CG_GET_All_ABSORBINFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_All_ABSORBINFO>(stream);
msgName = "MSG_CG_GET_All_ABSORBINFO";
Parser.Parse(MSG_CG_GET_All_ABSORBINFO);
}
public object Deserialize_MSG_CG_GET_All_ABSORBINFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_All_ABSORBINFO>(stream);
}

MSG_CG_GET_FRIEND_INFO msg_MSG_CG_GET_FRIEND_INFO;

public object Init_MSG_CG_GET_FRIEND_INFO()
{
msg_MSG_CG_GET_FRIEND_INFO = new MSG_CG_GET_FRIEND_INFO();
return msg_MSG_CG_GET_FRIEND_INFO;
}
public object Get_MSG_CG_GET_FRIEND_INFO()
{
return msg_MSG_CG_GET_FRIEND_INFO;
}
public object New_MSG_CG_GET_FRIEND_INFO()
{
return msg_MSG_CG_GET_FRIEND_INFO;
}
public void OnResponse_MSG_CG_GET_FRIEND_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_FRIEND_INFO MSG_CG_GET_FRIEND_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_FRIEND_INFO>(stream);
msgName = "MSG_CG_GET_FRIEND_INFO";
Parser.Parse(MSG_CG_GET_FRIEND_INFO);
}
public object Deserialize_MSG_CG_GET_FRIEND_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_FRIEND_INFO>(stream);
}

MSG_CG_ONEKEY_ENHANCE_SOULRING msg_MSG_CG_ONEKEY_ENHANCE_SOULRING;

public object Init_MSG_CG_ONEKEY_ENHANCE_SOULRING()
{
msg_MSG_CG_ONEKEY_ENHANCE_SOULRING = new MSG_CG_ONEKEY_ENHANCE_SOULRING();
return msg_MSG_CG_ONEKEY_ENHANCE_SOULRING;
}
public object Get_MSG_CG_ONEKEY_ENHANCE_SOULRING()
{
return msg_MSG_CG_ONEKEY_ENHANCE_SOULRING;
}
public object New_MSG_CG_ONEKEY_ENHANCE_SOULRING()
{
return msg_MSG_CG_ONEKEY_ENHANCE_SOULRING;
}
public void OnResponse_MSG_CG_ONEKEY_ENHANCE_SOULRING(MemoryStream stream,out string msgName)
{
MSG_CG_ONEKEY_ENHANCE_SOULRING MSG_CG_ONEKEY_ENHANCE_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONEKEY_ENHANCE_SOULRING>(stream);
msgName = "MSG_CG_ONEKEY_ENHANCE_SOULRING";
Parser.Parse(MSG_CG_ONEKEY_ENHANCE_SOULRING);
}
public object Deserialize_MSG_CG_ONEKEY_ENHANCE_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONEKEY_ENHANCE_SOULRING>(stream);
}

MSG_CG_SHOW_HERO_SOULRING msg_MSG_CG_SHOW_HERO_SOULRING;

public object Init_MSG_CG_SHOW_HERO_SOULRING()
{
msg_MSG_CG_SHOW_HERO_SOULRING = new MSG_CG_SHOW_HERO_SOULRING();
return msg_MSG_CG_SHOW_HERO_SOULRING;
}
public object Get_MSG_CG_SHOW_HERO_SOULRING()
{
return msg_MSG_CG_SHOW_HERO_SOULRING;
}
public object New_MSG_CG_SHOW_HERO_SOULRING()
{
return msg_MSG_CG_SHOW_HERO_SOULRING;
}
public void OnResponse_MSG_CG_SHOW_HERO_SOULRING(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_HERO_SOULRING MSG_CG_SHOW_HERO_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_HERO_SOULRING>(stream);
msgName = "MSG_CG_SHOW_HERO_SOULRING";
Parser.Parse(MSG_CG_SHOW_HERO_SOULRING);
}
public object Deserialize_MSG_CG_SHOW_HERO_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_HERO_SOULRING>(stream);
}

MSG_CG_REPLACE_BETTER_SOULRING msg_MSG_CG_REPLACE_BETTER_SOULRING;

public object Init_MSG_CG_REPLACE_BETTER_SOULRING()
{
msg_MSG_CG_REPLACE_BETTER_SOULRING = new MSG_CG_REPLACE_BETTER_SOULRING();
return msg_MSG_CG_REPLACE_BETTER_SOULRING;
}
public object Get_MSG_CG_REPLACE_BETTER_SOULRING()
{
return msg_MSG_CG_REPLACE_BETTER_SOULRING;
}
public object New_MSG_CG_REPLACE_BETTER_SOULRING()
{
return msg_MSG_CG_REPLACE_BETTER_SOULRING;
}
public void OnResponse_MSG_CG_REPLACE_BETTER_SOULRING(MemoryStream stream,out string msgName)
{
MSG_CG_REPLACE_BETTER_SOULRING MSG_CG_REPLACE_BETTER_SOULRING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_REPLACE_BETTER_SOULRING>(stream);
msgName = "MSG_CG_REPLACE_BETTER_SOULRING";
Parser.Parse(MSG_CG_REPLACE_BETTER_SOULRING);
}
public object Deserialize_MSG_CG_REPLACE_BETTER_SOULRING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_REPLACE_BETTER_SOULRING>(stream);
}

MSG_CG_EQUIP_EQUIPMENT msg_MSG_CG_EQUIP_EQUIPMENT;

public object Init_MSG_CG_EQUIP_EQUIPMENT()
{
msg_MSG_CG_EQUIP_EQUIPMENT = new MSG_CG_EQUIP_EQUIPMENT();
return msg_MSG_CG_EQUIP_EQUIPMENT;
}
public object Get_MSG_CG_EQUIP_EQUIPMENT()
{
return msg_MSG_CG_EQUIP_EQUIPMENT;
}
public object New_MSG_CG_EQUIP_EQUIPMENT()
{
return msg_MSG_CG_EQUIP_EQUIPMENT;
}
public void OnResponse_MSG_CG_EQUIP_EQUIPMENT(MemoryStream stream,out string msgName)
{
MSG_CG_EQUIP_EQUIPMENT MSG_CG_EQUIP_EQUIPMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EQUIP_EQUIPMENT>(stream);
msgName = "MSG_CG_EQUIP_EQUIPMENT";
Parser.Parse(MSG_CG_EQUIP_EQUIPMENT);
}
public object Deserialize_MSG_CG_EQUIP_EQUIPMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EQUIP_EQUIPMENT>(stream);
}

MSG_CG_UPGRADE_EQUIPMENT msg_MSG_CG_UPGRADE_EQUIPMENT;

public object Init_MSG_CG_UPGRADE_EQUIPMENT()
{
msg_MSG_CG_UPGRADE_EQUIPMENT = new MSG_CG_UPGRADE_EQUIPMENT();
return msg_MSG_CG_UPGRADE_EQUIPMENT;
}
public object Get_MSG_CG_UPGRADE_EQUIPMENT()
{
return msg_MSG_CG_UPGRADE_EQUIPMENT;
}
public object New_MSG_CG_UPGRADE_EQUIPMENT()
{
return msg_MSG_CG_UPGRADE_EQUIPMENT;
}
public void OnResponse_MSG_CG_UPGRADE_EQUIPMENT(MemoryStream stream,out string msgName)
{
MSG_CG_UPGRADE_EQUIPMENT MSG_CG_UPGRADE_EQUIPMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPGRADE_EQUIPMENT>(stream);
msgName = "MSG_CG_UPGRADE_EQUIPMENT";
Parser.Parse(MSG_CG_UPGRADE_EQUIPMENT);
}
public object Deserialize_MSG_CG_UPGRADE_EQUIPMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPGRADE_EQUIPMENT>(stream);
}

MSG_CG_INJECTION_EQUIPMENT msg_MSG_CG_INJECTION_EQUIPMENT;

public object Init_MSG_CG_INJECTION_EQUIPMENT()
{
msg_MSG_CG_INJECTION_EQUIPMENT = new MSG_CG_INJECTION_EQUIPMENT();
return msg_MSG_CG_INJECTION_EQUIPMENT;
}
public object Get_MSG_CG_INJECTION_EQUIPMENT()
{
return msg_MSG_CG_INJECTION_EQUIPMENT;
}
public object New_MSG_CG_INJECTION_EQUIPMENT()
{
return msg_MSG_CG_INJECTION_EQUIPMENT;
}
public void OnResponse_MSG_CG_INJECTION_EQUIPMENT(MemoryStream stream,out string msgName)
{
MSG_CG_INJECTION_EQUIPMENT MSG_CG_INJECTION_EQUIPMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INJECTION_EQUIPMENT>(stream);
msgName = "MSG_CG_INJECTION_EQUIPMENT";
Parser.Parse(MSG_CG_INJECTION_EQUIPMENT);
}
public object Deserialize_MSG_CG_INJECTION_EQUIPMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INJECTION_EQUIPMENT>(stream);
}

MSG_CG_EQUIP_BETTER_EQUIPMENT msg_MSG_CG_EQUIP_BETTER_EQUIPMENT;

public object Init_MSG_CG_EQUIP_BETTER_EQUIPMENT()
{
msg_MSG_CG_EQUIP_BETTER_EQUIPMENT = new MSG_CG_EQUIP_BETTER_EQUIPMENT();
return msg_MSG_CG_EQUIP_BETTER_EQUIPMENT;
}
public object Get_MSG_CG_EQUIP_BETTER_EQUIPMENT()
{
return msg_MSG_CG_EQUIP_BETTER_EQUIPMENT;
}
public object New_MSG_CG_EQUIP_BETTER_EQUIPMENT()
{
return msg_MSG_CG_EQUIP_BETTER_EQUIPMENT;
}
public void OnResponse_MSG_CG_EQUIP_BETTER_EQUIPMENT(MemoryStream stream,out string msgName)
{
MSG_CG_EQUIP_BETTER_EQUIPMENT MSG_CG_EQUIP_BETTER_EQUIPMENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EQUIP_BETTER_EQUIPMENT>(stream);
msgName = "MSG_CG_EQUIP_BETTER_EQUIPMENT";
Parser.Parse(MSG_CG_EQUIP_BETTER_EQUIPMENT);
}
public object Deserialize_MSG_CG_EQUIP_BETTER_EQUIPMENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_EQUIP_BETTER_EQUIPMENT>(stream);
}

MSG_CG_HERO_NATURE msg_MSG_CG_HERO_NATURE;

public object Init_MSG_CG_HERO_NATURE()
{
msg_MSG_CG_HERO_NATURE = new MSG_CG_HERO_NATURE();
return msg_MSG_CG_HERO_NATURE;
}
public object Get_MSG_CG_HERO_NATURE()
{
return msg_MSG_CG_HERO_NATURE;
}
public object New_MSG_CG_HERO_NATURE()
{
return msg_MSG_CG_HERO_NATURE;
}
public void OnResponse_MSG_CG_HERO_NATURE(MemoryStream stream,out string msgName)
{
MSG_CG_HERO_NATURE MSG_CG_HERO_NATURE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_NATURE>(stream);
msgName = "MSG_CG_HERO_NATURE";
Parser.Parse(MSG_CG_HERO_NATURE);
}
public object Deserialize_MSG_CG_HERO_NATURE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HERO_NATURE>(stream);
}

MSG_CG_GET_HERO_POWER msg_MSG_CG_GET_HERO_POWER;

public object Init_MSG_CG_GET_HERO_POWER()
{
msg_MSG_CG_GET_HERO_POWER = new MSG_CG_GET_HERO_POWER();
return msg_MSG_CG_GET_HERO_POWER;
}
public object Get_MSG_CG_GET_HERO_POWER()
{
return msg_MSG_CG_GET_HERO_POWER;
}
public object New_MSG_CG_GET_HERO_POWER()
{
return msg_MSG_CG_GET_HERO_POWER;
}
public void OnResponse_MSG_CG_GET_HERO_POWER(MemoryStream stream,out string msgName)
{
MSG_CG_GET_HERO_POWER MSG_CG_GET_HERO_POWER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_HERO_POWER>(stream);
msgName = "MSG_CG_GET_HERO_POWER";
Parser.Parse(MSG_CG_GET_HERO_POWER);
}
public object Deserialize_MSG_CG_GET_HERO_POWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_HERO_POWER>(stream);
}

MSG_CG_COUNTER_BUY_COUNT msg_MSG_CG_COUNTER_BUY_COUNT;

public object Init_MSG_CG_COUNTER_BUY_COUNT()
{
msg_MSG_CG_COUNTER_BUY_COUNT = new MSG_CG_COUNTER_BUY_COUNT();
return msg_MSG_CG_COUNTER_BUY_COUNT;
}
public object Get_MSG_CG_COUNTER_BUY_COUNT()
{
return msg_MSG_CG_COUNTER_BUY_COUNT;
}
public object New_MSG_CG_COUNTER_BUY_COUNT()
{
return msg_MSG_CG_COUNTER_BUY_COUNT;
}
public void OnResponse_MSG_CG_COUNTER_BUY_COUNT(MemoryStream stream,out string msgName)
{
MSG_CG_COUNTER_BUY_COUNT MSG_CG_COUNTER_BUY_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_COUNTER_BUY_COUNT>(stream);
msgName = "MSG_CG_COUNTER_BUY_COUNT";
Parser.Parse(MSG_CG_COUNTER_BUY_COUNT);
}
public object Deserialize_MSG_CG_COUNTER_BUY_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_COUNTER_BUY_COUNT>(stream);
}

MSG_CG_GET_SPECIAL_COUNT msg_MSG_CG_GET_SPECIAL_COUNT;

public object Init_MSG_CG_GET_SPECIAL_COUNT()
{
msg_MSG_CG_GET_SPECIAL_COUNT = new MSG_CG_GET_SPECIAL_COUNT();
return msg_MSG_CG_GET_SPECIAL_COUNT;
}
public object Get_MSG_CG_GET_SPECIAL_COUNT()
{
return msg_MSG_CG_GET_SPECIAL_COUNT;
}
public object New_MSG_CG_GET_SPECIAL_COUNT()
{
return msg_MSG_CG_GET_SPECIAL_COUNT;
}
public void OnResponse_MSG_CG_GET_SPECIAL_COUNT(MemoryStream stream,out string msgName)
{
MSG_CG_GET_SPECIAL_COUNT MSG_CG_GET_SPECIAL_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_SPECIAL_COUNT>(stream);
msgName = "MSG_CG_GET_SPECIAL_COUNT";
Parser.Parse(MSG_CG_GET_SPECIAL_COUNT);
}
public object Deserialize_MSG_CG_GET_SPECIAL_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_SPECIAL_COUNT>(stream);
}

MSG_CG_DELEGATION_LIST msg_MSG_CG_DELEGATION_LIST;

public object Init_MSG_CG_DELEGATION_LIST()
{
msg_MSG_CG_DELEGATION_LIST = new MSG_CG_DELEGATION_LIST();
return msg_MSG_CG_DELEGATION_LIST;
}
public object Get_MSG_CG_DELEGATION_LIST()
{
return msg_MSG_CG_DELEGATION_LIST;
}
public object New_MSG_CG_DELEGATION_LIST()
{
return msg_MSG_CG_DELEGATION_LIST;
}
public void OnResponse_MSG_CG_DELEGATION_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_DELEGATION_LIST MSG_CG_DELEGATION_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DELEGATION_LIST>(stream);
msgName = "MSG_CG_DELEGATION_LIST";
Parser.Parse(MSG_CG_DELEGATION_LIST);
}
public object Deserialize_MSG_CG_DELEGATION_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DELEGATION_LIST>(stream);
}

MSG_CG_DELEGATE_HEROS msg_MSG_CG_DELEGATE_HEROS;

public object Init_MSG_CG_DELEGATE_HEROS()
{
msg_MSG_CG_DELEGATE_HEROS = new MSG_CG_DELEGATE_HEROS();
return msg_MSG_CG_DELEGATE_HEROS;
}
public object Get_MSG_CG_DELEGATE_HEROS()
{
return msg_MSG_CG_DELEGATE_HEROS;
}
public object New_MSG_CG_DELEGATE_HEROS()
{
return msg_MSG_CG_DELEGATE_HEROS;
}
public void OnResponse_MSG_CG_DELEGATE_HEROS(MemoryStream stream,out string msgName)
{
MSG_CG_DELEGATE_HEROS MSG_CG_DELEGATE_HEROS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DELEGATE_HEROS>(stream);
msgName = "MSG_CG_DELEGATE_HEROS";
Parser.Parse(MSG_CG_DELEGATE_HEROS);
}
public object Deserialize_MSG_CG_DELEGATE_HEROS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DELEGATE_HEROS>(stream);
}

MSG_CG_COMPLETE_DELEGATION msg_MSG_CG_COMPLETE_DELEGATION;

public object Init_MSG_CG_COMPLETE_DELEGATION()
{
msg_MSG_CG_COMPLETE_DELEGATION = new MSG_CG_COMPLETE_DELEGATION();
return msg_MSG_CG_COMPLETE_DELEGATION;
}
public object Get_MSG_CG_COMPLETE_DELEGATION()
{
return msg_MSG_CG_COMPLETE_DELEGATION;
}
public object New_MSG_CG_COMPLETE_DELEGATION()
{
return msg_MSG_CG_COMPLETE_DELEGATION;
}
public void OnResponse_MSG_CG_COMPLETE_DELEGATION(MemoryStream stream,out string msgName)
{
MSG_CG_COMPLETE_DELEGATION MSG_CG_COMPLETE_DELEGATION = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_COMPLETE_DELEGATION>(stream);
msgName = "MSG_CG_COMPLETE_DELEGATION";
Parser.Parse(MSG_CG_COMPLETE_DELEGATION);
}
public object Deserialize_MSG_CG_COMPLETE_DELEGATION(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_COMPLETE_DELEGATION>(stream);
}

MSG_CG_DELEGATION_REWARDS msg_MSG_CG_DELEGATION_REWARDS;

public object Init_MSG_CG_DELEGATION_REWARDS()
{
msg_MSG_CG_DELEGATION_REWARDS = new MSG_CG_DELEGATION_REWARDS();
return msg_MSG_CG_DELEGATION_REWARDS;
}
public object Get_MSG_CG_DELEGATION_REWARDS()
{
return msg_MSG_CG_DELEGATION_REWARDS;
}
public object New_MSG_CG_DELEGATION_REWARDS()
{
return msg_MSG_CG_DELEGATION_REWARDS;
}
public void OnResponse_MSG_CG_DELEGATION_REWARDS(MemoryStream stream,out string msgName)
{
MSG_CG_DELEGATION_REWARDS MSG_CG_DELEGATION_REWARDS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DELEGATION_REWARDS>(stream);
msgName = "MSG_CG_DELEGATION_REWARDS";
Parser.Parse(MSG_CG_DELEGATION_REWARDS);
}
public object Deserialize_MSG_CG_DELEGATION_REWARDS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DELEGATION_REWARDS>(stream);
}

MSG_CG_REFRESH_DELEGATION msg_MSG_CG_REFRESH_DELEGATION;

public object Init_MSG_CG_REFRESH_DELEGATION()
{
msg_MSG_CG_REFRESH_DELEGATION = new MSG_CG_REFRESH_DELEGATION();
return msg_MSG_CG_REFRESH_DELEGATION;
}
public object Get_MSG_CG_REFRESH_DELEGATION()
{
return msg_MSG_CG_REFRESH_DELEGATION;
}
public object New_MSG_CG_REFRESH_DELEGATION()
{
return msg_MSG_CG_REFRESH_DELEGATION;
}
public void OnResponse_MSG_CG_REFRESH_DELEGATION(MemoryStream stream,out string msgName)
{
MSG_CG_REFRESH_DELEGATION MSG_CG_REFRESH_DELEGATION = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_REFRESH_DELEGATION>(stream);
msgName = "MSG_CG_REFRESH_DELEGATION";
Parser.Parse(MSG_CG_REFRESH_DELEGATION);
}
public object Deserialize_MSG_CG_REFRESH_DELEGATION(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_REFRESH_DELEGATION>(stream);
}

MSG_CG_BUY_DELEGATION_COUNT msg_MSG_CG_BUY_DELEGATION_COUNT;

public object Init_MSG_CG_BUY_DELEGATION_COUNT()
{
msg_MSG_CG_BUY_DELEGATION_COUNT = new MSG_CG_BUY_DELEGATION_COUNT();
return msg_MSG_CG_BUY_DELEGATION_COUNT;
}
public object Get_MSG_CG_BUY_DELEGATION_COUNT()
{
return msg_MSG_CG_BUY_DELEGATION_COUNT;
}
public object New_MSG_CG_BUY_DELEGATION_COUNT()
{
return msg_MSG_CG_BUY_DELEGATION_COUNT;
}
public void OnResponse_MSG_CG_BUY_DELEGATION_COUNT(MemoryStream stream,out string msgName)
{
MSG_CG_BUY_DELEGATION_COUNT MSG_CG_BUY_DELEGATION_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_DELEGATION_COUNT>(stream);
msgName = "MSG_CG_BUY_DELEGATION_COUNT";
Parser.Parse(MSG_CG_BUY_DELEGATION_COUNT);
}
public object Deserialize_MSG_CG_BUY_DELEGATION_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_DELEGATION_COUNT>(stream);
}

MSG_CG_HUNTING_INFO msg_MSG_CG_HUNTING_INFO;

public object Init_MSG_CG_HUNTING_INFO()
{
msg_MSG_CG_HUNTING_INFO = new MSG_CG_HUNTING_INFO();
return msg_MSG_CG_HUNTING_INFO;
}
public object Get_MSG_CG_HUNTING_INFO()
{
return msg_MSG_CG_HUNTING_INFO;
}
public object New_MSG_CG_HUNTING_INFO()
{
return msg_MSG_CG_HUNTING_INFO;
}
public void OnResponse_MSG_CG_HUNTING_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_HUNTING_INFO MSG_CG_HUNTING_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HUNTING_INFO>(stream);
msgName = "MSG_CG_HUNTING_INFO";
Parser.Parse(MSG_CG_HUNTING_INFO);
}
public object Deserialize_MSG_CG_HUNTING_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HUNTING_INFO>(stream);
}

MSG_CG_HUNTING_SWEEP msg_MSG_CG_HUNTING_SWEEP;

public object Init_MSG_CG_HUNTING_SWEEP()
{
msg_MSG_CG_HUNTING_SWEEP = new MSG_CG_HUNTING_SWEEP();
return msg_MSG_CG_HUNTING_SWEEP;
}
public object Get_MSG_CG_HUNTING_SWEEP()
{
return msg_MSG_CG_HUNTING_SWEEP;
}
public object New_MSG_CG_HUNTING_SWEEP()
{
return msg_MSG_CG_HUNTING_SWEEP;
}
public void OnResponse_MSG_CG_HUNTING_SWEEP(MemoryStream stream,out string msgName)
{
MSG_CG_HUNTING_SWEEP MSG_CG_HUNTING_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HUNTING_SWEEP>(stream);
msgName = "MSG_CG_HUNTING_SWEEP";
Parser.Parse(MSG_CG_HUNTING_SWEEP);
}
public object Deserialize_MSG_CG_HUNTING_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HUNTING_SWEEP>(stream);
}

MSG_CG_CONTINUE_HUNTING msg_MSG_CG_CONTINUE_HUNTING;

public object Init_MSG_CG_CONTINUE_HUNTING()
{
msg_MSG_CG_CONTINUE_HUNTING = new MSG_CG_CONTINUE_HUNTING();
return msg_MSG_CG_CONTINUE_HUNTING;
}
public object Get_MSG_CG_CONTINUE_HUNTING()
{
return msg_MSG_CG_CONTINUE_HUNTING;
}
public object New_MSG_CG_CONTINUE_HUNTING()
{
return msg_MSG_CG_CONTINUE_HUNTING;
}
public void OnResponse_MSG_CG_CONTINUE_HUNTING(MemoryStream stream,out string msgName)
{
MSG_CG_CONTINUE_HUNTING MSG_CG_CONTINUE_HUNTING = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CONTINUE_HUNTING>(stream);
msgName = "MSG_CG_CONTINUE_HUNTING";
Parser.Parse(MSG_CG_CONTINUE_HUNTING);
}
public object Deserialize_MSG_CG_CONTINUE_HUNTING(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CONTINUE_HUNTING>(stream);
}

MSG_CG_HUNTING_ACTICITY_SWEEP msg_MSG_CG_HUNTING_ACTICITY_SWEEP;

public object Init_MSG_CG_HUNTING_ACTICITY_SWEEP()
{
msg_MSG_CG_HUNTING_ACTICITY_SWEEP = new MSG_CG_HUNTING_ACTICITY_SWEEP();
return msg_MSG_CG_HUNTING_ACTICITY_SWEEP;
}
public object Get_MSG_CG_HUNTING_ACTICITY_SWEEP()
{
return msg_MSG_CG_HUNTING_ACTICITY_SWEEP;
}
public object New_MSG_CG_HUNTING_ACTICITY_SWEEP()
{
return msg_MSG_CG_HUNTING_ACTICITY_SWEEP;
}
public void OnResponse_MSG_CG_HUNTING_ACTICITY_SWEEP(MemoryStream stream,out string msgName)
{
MSG_CG_HUNTING_ACTICITY_SWEEP MSG_CG_HUNTING_ACTICITY_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HUNTING_ACTICITY_SWEEP>(stream);
msgName = "MSG_CG_HUNTING_ACTICITY_SWEEP";
Parser.Parse(MSG_CG_HUNTING_ACTICITY_SWEEP);
}
public object Deserialize_MSG_CG_HUNTING_ACTICITY_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HUNTING_ACTICITY_SWEEP>(stream);
}

MSG_CG_HUNTING_ACTICITY_UNLOCK msg_MSG_CG_HUNTING_ACTICITY_UNLOCK;

public object Init_MSG_CG_HUNTING_ACTICITY_UNLOCK()
{
msg_MSG_CG_HUNTING_ACTICITY_UNLOCK = new MSG_CG_HUNTING_ACTICITY_UNLOCK();
return msg_MSG_CG_HUNTING_ACTICITY_UNLOCK;
}
public object Get_MSG_CG_HUNTING_ACTICITY_UNLOCK()
{
return msg_MSG_CG_HUNTING_ACTICITY_UNLOCK;
}
public object New_MSG_CG_HUNTING_ACTICITY_UNLOCK()
{
return msg_MSG_CG_HUNTING_ACTICITY_UNLOCK;
}
public void OnResponse_MSG_CG_HUNTING_ACTICITY_UNLOCK(MemoryStream stream,out string msgName)
{
MSG_CG_HUNTING_ACTICITY_UNLOCK MSG_CG_HUNTING_ACTICITY_UNLOCK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HUNTING_ACTICITY_UNLOCK>(stream);
msgName = "MSG_CG_HUNTING_ACTICITY_UNLOCK";
Parser.Parse(MSG_CG_HUNTING_ACTICITY_UNLOCK);
}
public object Deserialize_MSG_CG_HUNTING_ACTICITY_UNLOCK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HUNTING_ACTICITY_UNLOCK>(stream);
}

MSG_CG_INTERGRAL_BOSS_INFO msg_MSG_CG_INTERGRAL_BOSS_INFO;

public object Init_MSG_CG_INTERGRAL_BOSS_INFO()
{
msg_MSG_CG_INTERGRAL_BOSS_INFO = new MSG_CG_INTERGRAL_BOSS_INFO();
return msg_MSG_CG_INTERGRAL_BOSS_INFO;
}
public object Get_MSG_CG_INTERGRAL_BOSS_INFO()
{
return msg_MSG_CG_INTERGRAL_BOSS_INFO;
}
public object New_MSG_CG_INTERGRAL_BOSS_INFO()
{
return msg_MSG_CG_INTERGRAL_BOSS_INFO;
}
public void OnResponse_MSG_CG_INTERGRAL_BOSS_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_INTERGRAL_BOSS_INFO MSG_CG_INTERGRAL_BOSS_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INTERGRAL_BOSS_INFO>(stream);
msgName = "MSG_CG_INTERGRAL_BOSS_INFO";
Parser.Parse(MSG_CG_INTERGRAL_BOSS_INFO);
}
public object Deserialize_MSG_CG_INTERGRAL_BOSS_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INTERGRAL_BOSS_INFO>(stream);
}

MSG_CG_INTERGRAL_BOSS_KILLINFO msg_MSG_CG_INTERGRAL_BOSS_KILLINFO;

public object Init_MSG_CG_INTERGRAL_BOSS_KILLINFO()
{
msg_MSG_CG_INTERGRAL_BOSS_KILLINFO = new MSG_CG_INTERGRAL_BOSS_KILLINFO();
return msg_MSG_CG_INTERGRAL_BOSS_KILLINFO;
}
public object Get_MSG_CG_INTERGRAL_BOSS_KILLINFO()
{
return msg_MSG_CG_INTERGRAL_BOSS_KILLINFO;
}
public object New_MSG_CG_INTERGRAL_BOSS_KILLINFO()
{
return msg_MSG_CG_INTERGRAL_BOSS_KILLINFO;
}
public void OnResponse_MSG_CG_INTERGRAL_BOSS_KILLINFO(MemoryStream stream,out string msgName)
{
MSG_CG_INTERGRAL_BOSS_KILLINFO MSG_CG_INTERGRAL_BOSS_KILLINFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INTERGRAL_BOSS_KILLINFO>(stream);
msgName = "MSG_CG_INTERGRAL_BOSS_KILLINFO";
Parser.Parse(MSG_CG_INTERGRAL_BOSS_KILLINFO);
}
public object Deserialize_MSG_CG_INTERGRAL_BOSS_KILLINFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_INTERGRAL_BOSS_KILLINFO>(stream);
}

MSG_CG_SAVE_DEFEMSIVE msg_MSG_CG_SAVE_DEFEMSIVE;

public object Init_MSG_CG_SAVE_DEFEMSIVE()
{
msg_MSG_CG_SAVE_DEFEMSIVE = new MSG_CG_SAVE_DEFEMSIVE();
return msg_MSG_CG_SAVE_DEFEMSIVE;
}
public object Get_MSG_CG_SAVE_DEFEMSIVE()
{
return msg_MSG_CG_SAVE_DEFEMSIVE;
}
public object New_MSG_CG_SAVE_DEFEMSIVE()
{
return msg_MSG_CG_SAVE_DEFEMSIVE;
}
public void OnResponse_MSG_CG_SAVE_DEFEMSIVE(MemoryStream stream,out string msgName)
{
MSG_CG_SAVE_DEFEMSIVE MSG_CG_SAVE_DEFEMSIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_DEFEMSIVE>(stream);
msgName = "MSG_CG_SAVE_DEFEMSIVE";
Parser.Parse(MSG_CG_SAVE_DEFEMSIVE);
}
public object Deserialize_MSG_CG_SAVE_DEFEMSIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_DEFEMSIVE>(stream);
}

MSG_CG_RESET_ARENA_FIGHT_TIME msg_MSG_CG_RESET_ARENA_FIGHT_TIME;

public object Init_MSG_CG_RESET_ARENA_FIGHT_TIME()
{
msg_MSG_CG_RESET_ARENA_FIGHT_TIME = new MSG_CG_RESET_ARENA_FIGHT_TIME();
return msg_MSG_CG_RESET_ARENA_FIGHT_TIME;
}
public object Get_MSG_CG_RESET_ARENA_FIGHT_TIME()
{
return msg_MSG_CG_RESET_ARENA_FIGHT_TIME;
}
public object New_MSG_CG_RESET_ARENA_FIGHT_TIME()
{
return msg_MSG_CG_RESET_ARENA_FIGHT_TIME;
}
public void OnResponse_MSG_CG_RESET_ARENA_FIGHT_TIME(MemoryStream stream,out string msgName)
{
MSG_CG_RESET_ARENA_FIGHT_TIME MSG_CG_RESET_ARENA_FIGHT_TIME = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RESET_ARENA_FIGHT_TIME>(stream);
msgName = "MSG_CG_RESET_ARENA_FIGHT_TIME";
Parser.Parse(MSG_CG_RESET_ARENA_FIGHT_TIME);
}
public object Deserialize_MSG_CG_RESET_ARENA_FIGHT_TIME(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RESET_ARENA_FIGHT_TIME>(stream);
}

MSG_CG_GET_RANK_LEVEL_REWARD msg_MSG_CG_GET_RANK_LEVEL_REWARD;

public object Init_MSG_CG_GET_RANK_LEVEL_REWARD()
{
msg_MSG_CG_GET_RANK_LEVEL_REWARD = new MSG_CG_GET_RANK_LEVEL_REWARD();
return msg_MSG_CG_GET_RANK_LEVEL_REWARD;
}
public object Get_MSG_CG_GET_RANK_LEVEL_REWARD()
{
return msg_MSG_CG_GET_RANK_LEVEL_REWARD;
}
public object New_MSG_CG_GET_RANK_LEVEL_REWARD()
{
return msg_MSG_CG_GET_RANK_LEVEL_REWARD;
}
public void OnResponse_MSG_CG_GET_RANK_LEVEL_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_RANK_LEVEL_REWARD MSG_CG_GET_RANK_LEVEL_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANK_LEVEL_REWARD>(stream);
msgName = "MSG_CG_GET_RANK_LEVEL_REWARD";
Parser.Parse(MSG_CG_GET_RANK_LEVEL_REWARD);
}
public object Deserialize_MSG_CG_GET_RANK_LEVEL_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANK_LEVEL_REWARD>(stream);
}

MSG_CG_GET_ARENA_CHALLENGERS msg_MSG_CG_GET_ARENA_CHALLENGERS;

public object Init_MSG_CG_GET_ARENA_CHALLENGERS()
{
msg_MSG_CG_GET_ARENA_CHALLENGERS = new MSG_CG_GET_ARENA_CHALLENGERS();
return msg_MSG_CG_GET_ARENA_CHALLENGERS;
}
public object Get_MSG_CG_GET_ARENA_CHALLENGERS()
{
return msg_MSG_CG_GET_ARENA_CHALLENGERS;
}
public object New_MSG_CG_GET_ARENA_CHALLENGERS()
{
return msg_MSG_CG_GET_ARENA_CHALLENGERS;
}
public void OnResponse_MSG_CG_GET_ARENA_CHALLENGERS(MemoryStream stream,out string msgName)
{
MSG_CG_GET_ARENA_CHALLENGERS MSG_CG_GET_ARENA_CHALLENGERS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_ARENA_CHALLENGERS>(stream);
msgName = "MSG_CG_GET_ARENA_CHALLENGERS";
Parser.Parse(MSG_CG_GET_ARENA_CHALLENGERS);
}
public object Deserialize_MSG_CG_GET_ARENA_CHALLENGERS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_ARENA_CHALLENGERS>(stream);
}

MSG_CG_SHOW_ARENA_RANK_INFO msg_MSG_CG_SHOW_ARENA_RANK_INFO;

public object Init_MSG_CG_SHOW_ARENA_RANK_INFO()
{
msg_MSG_CG_SHOW_ARENA_RANK_INFO = new MSG_CG_SHOW_ARENA_RANK_INFO();
return msg_MSG_CG_SHOW_ARENA_RANK_INFO;
}
public object Get_MSG_CG_SHOW_ARENA_RANK_INFO()
{
return msg_MSG_CG_SHOW_ARENA_RANK_INFO;
}
public object New_MSG_CG_SHOW_ARENA_RANK_INFO()
{
return msg_MSG_CG_SHOW_ARENA_RANK_INFO;
}
public void OnResponse_MSG_CG_SHOW_ARENA_RANK_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_ARENA_RANK_INFO MSG_CG_SHOW_ARENA_RANK_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_ARENA_RANK_INFO>(stream);
msgName = "MSG_CG_SHOW_ARENA_RANK_INFO";
Parser.Parse(MSG_CG_SHOW_ARENA_RANK_INFO);
}
public object Deserialize_MSG_CG_SHOW_ARENA_RANK_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_ARENA_RANK_INFO>(stream);
}

MSG_CG_SHOW_ARENA_CHALLENGER msg_MSG_CG_SHOW_ARENA_CHALLENGER;

public object Init_MSG_CG_SHOW_ARENA_CHALLENGER()
{
msg_MSG_CG_SHOW_ARENA_CHALLENGER = new MSG_CG_SHOW_ARENA_CHALLENGER();
return msg_MSG_CG_SHOW_ARENA_CHALLENGER;
}
public object Get_MSG_CG_SHOW_ARENA_CHALLENGER()
{
return msg_MSG_CG_SHOW_ARENA_CHALLENGER;
}
public object New_MSG_CG_SHOW_ARENA_CHALLENGER()
{
return msg_MSG_CG_SHOW_ARENA_CHALLENGER;
}
public void OnResponse_MSG_CG_SHOW_ARENA_CHALLENGER(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_ARENA_CHALLENGER MSG_CG_SHOW_ARENA_CHALLENGER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_ARENA_CHALLENGER>(stream);
msgName = "MSG_CG_SHOW_ARENA_CHALLENGER";
Parser.Parse(MSG_CG_SHOW_ARENA_CHALLENGER);
}
public object Deserialize_MSG_CG_SHOW_ARENA_CHALLENGER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_ARENA_CHALLENGER>(stream);
}

MSG_CG_ENTER_ARENA_MAP msg_MSG_CG_ENTER_ARENA_MAP;

public object Init_MSG_CG_ENTER_ARENA_MAP()
{
msg_MSG_CG_ENTER_ARENA_MAP = new MSG_CG_ENTER_ARENA_MAP();
return msg_MSG_CG_ENTER_ARENA_MAP;
}
public object Get_MSG_CG_ENTER_ARENA_MAP()
{
return msg_MSG_CG_ENTER_ARENA_MAP;
}
public object New_MSG_CG_ENTER_ARENA_MAP()
{
return msg_MSG_CG_ENTER_ARENA_MAP;
}
public void OnResponse_MSG_CG_ENTER_ARENA_MAP(MemoryStream stream,out string msgName)
{
MSG_CG_ENTER_ARENA_MAP MSG_CG_ENTER_ARENA_MAP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ENTER_ARENA_MAP>(stream);
msgName = "MSG_CG_ENTER_ARENA_MAP";
Parser.Parse(MSG_CG_ENTER_ARENA_MAP);
}
public object Deserialize_MSG_CG_ENTER_ARENA_MAP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ENTER_ARENA_MAP>(stream);
}

MSG_CG_VERSUS_PLAYER msg_MSG_CG_VERSUS_PLAYER;

public object Init_MSG_CG_VERSUS_PLAYER()
{
msg_MSG_CG_VERSUS_PLAYER = new MSG_CG_VERSUS_PLAYER();
return msg_MSG_CG_VERSUS_PLAYER;
}
public object Get_MSG_CG_VERSUS_PLAYER()
{
return msg_MSG_CG_VERSUS_PLAYER;
}
public object New_MSG_CG_VERSUS_PLAYER()
{
return msg_MSG_CG_VERSUS_PLAYER;
}
public void OnResponse_MSG_CG_VERSUS_PLAYER(MemoryStream stream,out string msgName)
{
MSG_CG_VERSUS_PLAYER MSG_CG_VERSUS_PLAYER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_VERSUS_PLAYER>(stream);
msgName = "MSG_CG_VERSUS_PLAYER";
Parser.Parse(MSG_CG_VERSUS_PLAYER);
}
public object Deserialize_MSG_CG_VERSUS_PLAYER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_VERSUS_PLAYER>(stream);
}

MSG_CG_SECRET_AREA_INFO msg_MSG_CG_SECRET_AREA_INFO;

public object Init_MSG_CG_SECRET_AREA_INFO()
{
msg_MSG_CG_SECRET_AREA_INFO = new MSG_CG_SECRET_AREA_INFO();
return msg_MSG_CG_SECRET_AREA_INFO;
}
public object Get_MSG_CG_SECRET_AREA_INFO()
{
return msg_MSG_CG_SECRET_AREA_INFO;
}
public object New_MSG_CG_SECRET_AREA_INFO()
{
return msg_MSG_CG_SECRET_AREA_INFO;
}
public void OnResponse_MSG_CG_SECRET_AREA_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_SECRET_AREA_INFO MSG_CG_SECRET_AREA_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SECRET_AREA_INFO>(stream);
msgName = "MSG_CG_SECRET_AREA_INFO";
Parser.Parse(MSG_CG_SECRET_AREA_INFO);
}
public object Deserialize_MSG_CG_SECRET_AREA_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SECRET_AREA_INFO>(stream);
}

MSG_CG_SECRET_AREA_SWEEP msg_MSG_CG_SECRET_AREA_SWEEP;

public object Init_MSG_CG_SECRET_AREA_SWEEP()
{
msg_MSG_CG_SECRET_AREA_SWEEP = new MSG_CG_SECRET_AREA_SWEEP();
return msg_MSG_CG_SECRET_AREA_SWEEP;
}
public object Get_MSG_CG_SECRET_AREA_SWEEP()
{
return msg_MSG_CG_SECRET_AREA_SWEEP;
}
public object New_MSG_CG_SECRET_AREA_SWEEP()
{
return msg_MSG_CG_SECRET_AREA_SWEEP;
}
public void OnResponse_MSG_CG_SECRET_AREA_SWEEP(MemoryStream stream,out string msgName)
{
MSG_CG_SECRET_AREA_SWEEP MSG_CG_SECRET_AREA_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SECRET_AREA_SWEEP>(stream);
msgName = "MSG_CG_SECRET_AREA_SWEEP";
Parser.Parse(MSG_CG_SECRET_AREA_SWEEP);
}
public object Deserialize_MSG_CG_SECRET_AREA_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SECRET_AREA_SWEEP>(stream);
}

MSG_CG_SECRET_AREA_RANK_INFO msg_MSG_CG_SECRET_AREA_RANK_INFO;

public object Init_MSG_CG_SECRET_AREA_RANK_INFO()
{
msg_MSG_CG_SECRET_AREA_RANK_INFO = new MSG_CG_SECRET_AREA_RANK_INFO();
return msg_MSG_CG_SECRET_AREA_RANK_INFO;
}
public object Get_MSG_CG_SECRET_AREA_RANK_INFO()
{
return msg_MSG_CG_SECRET_AREA_RANK_INFO;
}
public object New_MSG_CG_SECRET_AREA_RANK_INFO()
{
return msg_MSG_CG_SECRET_AREA_RANK_INFO;
}
public void OnResponse_MSG_CG_SECRET_AREA_RANK_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_SECRET_AREA_RANK_INFO MSG_CG_SECRET_AREA_RANK_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SECRET_AREA_RANK_INFO>(stream);
msgName = "MSG_CG_SECRET_AREA_RANK_INFO";
Parser.Parse(MSG_CG_SECRET_AREA_RANK_INFO);
}
public object Deserialize_MSG_CG_SECRET_AREA_RANK_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SECRET_AREA_RANK_INFO>(stream);
}

MSG_CG_SECRET_AREA_CONT_FIGHT msg_MSG_CG_SECRET_AREA_CONT_FIGHT;

public object Init_MSG_CG_SECRET_AREA_CONT_FIGHT()
{
msg_MSG_CG_SECRET_AREA_CONT_FIGHT = new MSG_CG_SECRET_AREA_CONT_FIGHT();
return msg_MSG_CG_SECRET_AREA_CONT_FIGHT;
}
public object Get_MSG_CG_SECRET_AREA_CONT_FIGHT()
{
return msg_MSG_CG_SECRET_AREA_CONT_FIGHT;
}
public object New_MSG_CG_SECRET_AREA_CONT_FIGHT()
{
return msg_MSG_CG_SECRET_AREA_CONT_FIGHT;
}
public void OnResponse_MSG_CG_SECRET_AREA_CONT_FIGHT(MemoryStream stream,out string msgName)
{
MSG_CG_SECRET_AREA_CONT_FIGHT MSG_CG_SECRET_AREA_CONT_FIGHT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SECRET_AREA_CONT_FIGHT>(stream);
msgName = "MSG_CG_SECRET_AREA_CONT_FIGHT";
Parser.Parse(MSG_CG_SECRET_AREA_CONT_FIGHT);
}
public object Deserialize_MSG_CG_SECRET_AREA_CONT_FIGHT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SECRET_AREA_CONT_FIGHT>(stream);
}

MSG_CG_GET_PASSCARD_LEVEL_REWARD msg_MSG_CG_GET_PASSCARD_LEVEL_REWARD;

public object Init_MSG_CG_GET_PASSCARD_LEVEL_REWARD()
{
msg_MSG_CG_GET_PASSCARD_LEVEL_REWARD = new MSG_CG_GET_PASSCARD_LEVEL_REWARD();
return msg_MSG_CG_GET_PASSCARD_LEVEL_REWARD;
}
public object Get_MSG_CG_GET_PASSCARD_LEVEL_REWARD()
{
return msg_MSG_CG_GET_PASSCARD_LEVEL_REWARD;
}
public object New_MSG_CG_GET_PASSCARD_LEVEL_REWARD()
{
return msg_MSG_CG_GET_PASSCARD_LEVEL_REWARD;
}
public void OnResponse_MSG_CG_GET_PASSCARD_LEVEL_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_PASSCARD_LEVEL_REWARD MSG_CG_GET_PASSCARD_LEVEL_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_LEVEL_REWARD>(stream);
msgName = "MSG_CG_GET_PASSCARD_LEVEL_REWARD";
Parser.Parse(MSG_CG_GET_PASSCARD_LEVEL_REWARD);
}
public object Deserialize_MSG_CG_GET_PASSCARD_LEVEL_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_LEVEL_REWARD>(stream);
}

MSG_CG_GET_PASSCARD_DAILY_REWARD msg_MSG_CG_GET_PASSCARD_DAILY_REWARD;

public object Init_MSG_CG_GET_PASSCARD_DAILY_REWARD()
{
msg_MSG_CG_GET_PASSCARD_DAILY_REWARD = new MSG_CG_GET_PASSCARD_DAILY_REWARD();
return msg_MSG_CG_GET_PASSCARD_DAILY_REWARD;
}
public object Get_MSG_CG_GET_PASSCARD_DAILY_REWARD()
{
return msg_MSG_CG_GET_PASSCARD_DAILY_REWARD;
}
public object New_MSG_CG_GET_PASSCARD_DAILY_REWARD()
{
return msg_MSG_CG_GET_PASSCARD_DAILY_REWARD;
}
public void OnResponse_MSG_CG_GET_PASSCARD_DAILY_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_PASSCARD_DAILY_REWARD MSG_CG_GET_PASSCARD_DAILY_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_DAILY_REWARD>(stream);
msgName = "MSG_CG_GET_PASSCARD_DAILY_REWARD";
Parser.Parse(MSG_CG_GET_PASSCARD_DAILY_REWARD);
}
public object Deserialize_MSG_CG_GET_PASSCARD_DAILY_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_DAILY_REWARD>(stream);
}

MSG_CG_GET_PASSCARD_PANEL_INFO msg_MSG_CG_GET_PASSCARD_PANEL_INFO;

public object Init_MSG_CG_GET_PASSCARD_PANEL_INFO()
{
msg_MSG_CG_GET_PASSCARD_PANEL_INFO = new MSG_CG_GET_PASSCARD_PANEL_INFO();
return msg_MSG_CG_GET_PASSCARD_PANEL_INFO;
}
public object Get_MSG_CG_GET_PASSCARD_PANEL_INFO()
{
return msg_MSG_CG_GET_PASSCARD_PANEL_INFO;
}
public object New_MSG_CG_GET_PASSCARD_PANEL_INFO()
{
return msg_MSG_CG_GET_PASSCARD_PANEL_INFO;
}
public void OnResponse_MSG_CG_GET_PASSCARD_PANEL_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_PASSCARD_PANEL_INFO MSG_CG_GET_PASSCARD_PANEL_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_PANEL_INFO>(stream);
msgName = "MSG_CG_GET_PASSCARD_PANEL_INFO";
Parser.Parse(MSG_CG_GET_PASSCARD_PANEL_INFO);
}
public object Deserialize_MSG_CG_GET_PASSCARD_PANEL_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_PANEL_INFO>(stream);
}

MSG_CG_GET_PASSCARD_RECHARGED_LEVEL msg_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL;

public object Init_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL()
{
msg_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL = new MSG_CG_GET_PASSCARD_RECHARGED_LEVEL();
return msg_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL;
}
public object Get_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL()
{
return msg_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL;
}
public object New_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL()
{
return msg_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL;
}
public void OnResponse_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL(MemoryStream stream,out string msgName)
{
MSG_CG_GET_PASSCARD_RECHARGED_LEVEL MSG_CG_GET_PASSCARD_RECHARGED_LEVEL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_RECHARGED_LEVEL>(stream);
msgName = "MSG_CG_GET_PASSCARD_RECHARGED_LEVEL";
Parser.Parse(MSG_CG_GET_PASSCARD_RECHARGED_LEVEL);
}
public object Deserialize_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_RECHARGED_LEVEL>(stream);
}

MSG_CG_GET_PASSCARD_RECHARGED msg_MSG_CG_GET_PASSCARD_RECHARGED;

public object Init_MSG_CG_GET_PASSCARD_RECHARGED()
{
msg_MSG_CG_GET_PASSCARD_RECHARGED = new MSG_CG_GET_PASSCARD_RECHARGED();
return msg_MSG_CG_GET_PASSCARD_RECHARGED;
}
public object Get_MSG_CG_GET_PASSCARD_RECHARGED()
{
return msg_MSG_CG_GET_PASSCARD_RECHARGED;
}
public object New_MSG_CG_GET_PASSCARD_RECHARGED()
{
return msg_MSG_CG_GET_PASSCARD_RECHARGED;
}
public void OnResponse_MSG_CG_GET_PASSCARD_RECHARGED(MemoryStream stream,out string msgName)
{
MSG_CG_GET_PASSCARD_RECHARGED MSG_CG_GET_PASSCARD_RECHARGED = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_RECHARGED>(stream);
msgName = "MSG_CG_GET_PASSCARD_RECHARGED";
Parser.Parse(MSG_CG_GET_PASSCARD_RECHARGED);
}
public object Deserialize_MSG_CG_GET_PASSCARD_RECHARGED(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_RECHARGED>(stream);
}

MSG_CG_GET_PASSCARD_TASK_EXP msg_MSG_CG_GET_PASSCARD_TASK_EXP;

public object Init_MSG_CG_GET_PASSCARD_TASK_EXP()
{
msg_MSG_CG_GET_PASSCARD_TASK_EXP = new MSG_CG_GET_PASSCARD_TASK_EXP();
return msg_MSG_CG_GET_PASSCARD_TASK_EXP;
}
public object Get_MSG_CG_GET_PASSCARD_TASK_EXP()
{
return msg_MSG_CG_GET_PASSCARD_TASK_EXP;
}
public object New_MSG_CG_GET_PASSCARD_TASK_EXP()
{
return msg_MSG_CG_GET_PASSCARD_TASK_EXP;
}
public void OnResponse_MSG_CG_GET_PASSCARD_TASK_EXP(MemoryStream stream,out string msgName)
{
MSG_CG_GET_PASSCARD_TASK_EXP MSG_CG_GET_PASSCARD_TASK_EXP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_TASK_EXP>(stream);
msgName = "MSG_CG_GET_PASSCARD_TASK_EXP";
Parser.Parse(MSG_CG_GET_PASSCARD_TASK_EXP);
}
public object Deserialize_MSG_CG_GET_PASSCARD_TASK_EXP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_PASSCARD_TASK_EXP>(stream);
}

MSG_CG_DRAW_HERO msg_MSG_CG_DRAW_HERO;

public object Init_MSG_CG_DRAW_HERO()
{
msg_MSG_CG_DRAW_HERO = new MSG_CG_DRAW_HERO();
return msg_MSG_CG_DRAW_HERO;
}
public object Get_MSG_CG_DRAW_HERO()
{
return msg_MSG_CG_DRAW_HERO;
}
public object New_MSG_CG_DRAW_HERO()
{
return msg_MSG_CG_DRAW_HERO;
}
public void OnResponse_MSG_CG_DRAW_HERO(MemoryStream stream,out string msgName)
{
MSG_CG_DRAW_HERO MSG_CG_DRAW_HERO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DRAW_HERO>(stream);
msgName = "MSG_CG_DRAW_HERO";
Parser.Parse(MSG_CG_DRAW_HERO);
}
public object Deserialize_MSG_CG_DRAW_HERO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_DRAW_HERO>(stream);
}

MSG_CG_ACTIVATE_HERO_COMBO msg_MSG_CG_ACTIVATE_HERO_COMBO;

public object Init_MSG_CG_ACTIVATE_HERO_COMBO()
{
msg_MSG_CG_ACTIVATE_HERO_COMBO = new MSG_CG_ACTIVATE_HERO_COMBO();
return msg_MSG_CG_ACTIVATE_HERO_COMBO;
}
public object Get_MSG_CG_ACTIVATE_HERO_COMBO()
{
return msg_MSG_CG_ACTIVATE_HERO_COMBO;
}
public object New_MSG_CG_ACTIVATE_HERO_COMBO()
{
return msg_MSG_CG_ACTIVATE_HERO_COMBO;
}
public void OnResponse_MSG_CG_ACTIVATE_HERO_COMBO(MemoryStream stream,out string msgName)
{
MSG_CG_ACTIVATE_HERO_COMBO MSG_CG_ACTIVATE_HERO_COMBO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVATE_HERO_COMBO>(stream);
msgName = "MSG_CG_ACTIVATE_HERO_COMBO";
Parser.Parse(MSG_CG_ACTIVATE_HERO_COMBO);
}
public object Deserialize_MSG_CG_ACTIVATE_HERO_COMBO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ACTIVATE_HERO_COMBO>(stream);
}

MSG_CG_CHAPTER_INFO msg_MSG_CG_CHAPTER_INFO;

public object Init_MSG_CG_CHAPTER_INFO()
{
msg_MSG_CG_CHAPTER_INFO = new MSG_CG_CHAPTER_INFO();
return msg_MSG_CG_CHAPTER_INFO;
}
public object Get_MSG_CG_CHAPTER_INFO()
{
return msg_MSG_CG_CHAPTER_INFO;
}
public object New_MSG_CG_CHAPTER_INFO()
{
return msg_MSG_CG_CHAPTER_INFO;
}
public void OnResponse_MSG_CG_CHAPTER_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_CHAPTER_INFO MSG_CG_CHAPTER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_INFO>(stream);
msgName = "MSG_CG_CHAPTER_INFO";
Parser.Parse(MSG_CG_CHAPTER_INFO);
}
public object Deserialize_MSG_CG_CHAPTER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_INFO>(stream);
}

MSG_CG_CHAPTER_REWARD msg_MSG_CG_CHAPTER_REWARD;

public object Init_MSG_CG_CHAPTER_REWARD()
{
msg_MSG_CG_CHAPTER_REWARD = new MSG_CG_CHAPTER_REWARD();
return msg_MSG_CG_CHAPTER_REWARD;
}
public object Get_MSG_CG_CHAPTER_REWARD()
{
return msg_MSG_CG_CHAPTER_REWARD;
}
public object New_MSG_CG_CHAPTER_REWARD()
{
return msg_MSG_CG_CHAPTER_REWARD;
}
public void OnResponse_MSG_CG_CHAPTER_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_CHAPTER_REWARD MSG_CG_CHAPTER_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_REWARD>(stream);
msgName = "MSG_CG_CHAPTER_REWARD";
Parser.Parse(MSG_CG_CHAPTER_REWARD);
}
public object Deserialize_MSG_CG_CHAPTER_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_REWARD>(stream);
}

MSG_CG_CHAPTER_SWEEP msg_MSG_CG_CHAPTER_SWEEP;

public object Init_MSG_CG_CHAPTER_SWEEP()
{
msg_MSG_CG_CHAPTER_SWEEP = new MSG_CG_CHAPTER_SWEEP();
return msg_MSG_CG_CHAPTER_SWEEP;
}
public object Get_MSG_CG_CHAPTER_SWEEP()
{
return msg_MSG_CG_CHAPTER_SWEEP;
}
public object New_MSG_CG_CHAPTER_SWEEP()
{
return msg_MSG_CG_CHAPTER_SWEEP;
}
public void OnResponse_MSG_CG_CHAPTER_SWEEP(MemoryStream stream,out string msgName)
{
MSG_CG_CHAPTER_SWEEP MSG_CG_CHAPTER_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_SWEEP>(stream);
msgName = "MSG_CG_CHAPTER_SWEEP";
Parser.Parse(MSG_CG_CHAPTER_SWEEP);
}
public object Deserialize_MSG_CG_CHAPTER_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_SWEEP>(stream);
}

MSG_CG_CHAPTER_BUY_POWER msg_MSG_CG_CHAPTER_BUY_POWER;

public object Init_MSG_CG_CHAPTER_BUY_POWER()
{
msg_MSG_CG_CHAPTER_BUY_POWER = new MSG_CG_CHAPTER_BUY_POWER();
return msg_MSG_CG_CHAPTER_BUY_POWER;
}
public object Get_MSG_CG_CHAPTER_BUY_POWER()
{
return msg_MSG_CG_CHAPTER_BUY_POWER;
}
public object New_MSG_CG_CHAPTER_BUY_POWER()
{
return msg_MSG_CG_CHAPTER_BUY_POWER;
}
public void OnResponse_MSG_CG_CHAPTER_BUY_POWER(MemoryStream stream,out string msgName)
{
MSG_CG_CHAPTER_BUY_POWER MSG_CG_CHAPTER_BUY_POWER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_BUY_POWER>(stream);
msgName = "MSG_CG_CHAPTER_BUY_POWER";
Parser.Parse(MSG_CG_CHAPTER_BUY_POWER);
}
public object Deserialize_MSG_CG_CHAPTER_BUY_POWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_BUY_POWER>(stream);
}

MSG_CG_CHAPTER_NEXT_PAGE msg_MSG_CG_CHAPTER_NEXT_PAGE;

public object Init_MSG_CG_CHAPTER_NEXT_PAGE()
{
msg_MSG_CG_CHAPTER_NEXT_PAGE = new MSG_CG_CHAPTER_NEXT_PAGE();
return msg_MSG_CG_CHAPTER_NEXT_PAGE;
}
public object Get_MSG_CG_CHAPTER_NEXT_PAGE()
{
return msg_MSG_CG_CHAPTER_NEXT_PAGE;
}
public object New_MSG_CG_CHAPTER_NEXT_PAGE()
{
return msg_MSG_CG_CHAPTER_NEXT_PAGE;
}
public void OnResponse_MSG_CG_CHAPTER_NEXT_PAGE(MemoryStream stream,out string msgName)
{
MSG_CG_CHAPTER_NEXT_PAGE MSG_CG_CHAPTER_NEXT_PAGE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_NEXT_PAGE>(stream);
msgName = "MSG_CG_CHAPTER_NEXT_PAGE";
Parser.Parse(MSG_CG_CHAPTER_NEXT_PAGE);
}
public object Deserialize_MSG_CG_CHAPTER_NEXT_PAGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHAPTER_NEXT_PAGE>(stream);
}

MSG_CG_BENEFIT_INFO msg_MSG_CG_BENEFIT_INFO;

public object Init_MSG_CG_BENEFIT_INFO()
{
msg_MSG_CG_BENEFIT_INFO = new MSG_CG_BENEFIT_INFO();
return msg_MSG_CG_BENEFIT_INFO;
}
public object Get_MSG_CG_BENEFIT_INFO()
{
return msg_MSG_CG_BENEFIT_INFO;
}
public object New_MSG_CG_BENEFIT_INFO()
{
return msg_MSG_CG_BENEFIT_INFO;
}
public void OnResponse_MSG_CG_BENEFIT_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_BENEFIT_INFO MSG_CG_BENEFIT_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BENEFIT_INFO>(stream);
msgName = "MSG_CG_BENEFIT_INFO";
Parser.Parse(MSG_CG_BENEFIT_INFO);
}
public object Deserialize_MSG_CG_BENEFIT_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BENEFIT_INFO>(stream);
}

MSG_CG_BENEFIT_SWEEP msg_MSG_CG_BENEFIT_SWEEP;

public object Init_MSG_CG_BENEFIT_SWEEP()
{
msg_MSG_CG_BENEFIT_SWEEP = new MSG_CG_BENEFIT_SWEEP();
return msg_MSG_CG_BENEFIT_SWEEP;
}
public object Get_MSG_CG_BENEFIT_SWEEP()
{
return msg_MSG_CG_BENEFIT_SWEEP;
}
public object New_MSG_CG_BENEFIT_SWEEP()
{
return msg_MSG_CG_BENEFIT_SWEEP;
}
public void OnResponse_MSG_CG_BENEFIT_SWEEP(MemoryStream stream,out string msgName)
{
MSG_CG_BENEFIT_SWEEP MSG_CG_BENEFIT_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BENEFIT_SWEEP>(stream);
msgName = "MSG_CG_BENEFIT_SWEEP";
Parser.Parse(MSG_CG_BENEFIT_SWEEP);
}
public object Deserialize_MSG_CG_BENEFIT_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BENEFIT_SWEEP>(stream);
}

MSG_CG_GOD_HERO_INFO msg_MSG_CG_GOD_HERO_INFO;

public object Init_MSG_CG_GOD_HERO_INFO()
{
msg_MSG_CG_GOD_HERO_INFO = new MSG_CG_GOD_HERO_INFO();
return msg_MSG_CG_GOD_HERO_INFO;
}
public object Get_MSG_CG_GOD_HERO_INFO()
{
return msg_MSG_CG_GOD_HERO_INFO;
}
public object New_MSG_CG_GOD_HERO_INFO()
{
return msg_MSG_CG_GOD_HERO_INFO;
}
public void OnResponse_MSG_CG_GOD_HERO_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_HERO_INFO MSG_CG_GOD_HERO_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_HERO_INFO>(stream);
msgName = "MSG_CG_GOD_HERO_INFO";
Parser.Parse(MSG_CG_GOD_HERO_INFO);
}
public object Deserialize_MSG_CG_GOD_HERO_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_HERO_INFO>(stream);
}

MSG_CG_GOD_PATH_BUY_POWER msg_MSG_CG_GOD_PATH_BUY_POWER;

public object Init_MSG_CG_GOD_PATH_BUY_POWER()
{
msg_MSG_CG_GOD_PATH_BUY_POWER = new MSG_CG_GOD_PATH_BUY_POWER();
return msg_MSG_CG_GOD_PATH_BUY_POWER;
}
public object Get_MSG_CG_GOD_PATH_BUY_POWER()
{
return msg_MSG_CG_GOD_PATH_BUY_POWER;
}
public object New_MSG_CG_GOD_PATH_BUY_POWER()
{
return msg_MSG_CG_GOD_PATH_BUY_POWER;
}
public void OnResponse_MSG_CG_GOD_PATH_BUY_POWER(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_BUY_POWER MSG_CG_GOD_PATH_BUY_POWER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_BUY_POWER>(stream);
msgName = "MSG_CG_GOD_PATH_BUY_POWER";
Parser.Parse(MSG_CG_GOD_PATH_BUY_POWER);
}
public object Deserialize_MSG_CG_GOD_PATH_BUY_POWER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_BUY_POWER>(stream);
}

MSG_CG_GOD_PATH_SEVEN_FIGHT_START msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_START;

public object Init_MSG_CG_GOD_PATH_SEVEN_FIGHT_START()
{
msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_START = new MSG_CG_GOD_PATH_SEVEN_FIGHT_START();
return msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_START;
}
public object Get_MSG_CG_GOD_PATH_SEVEN_FIGHT_START()
{
return msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_START;
}
public object New_MSG_CG_GOD_PATH_SEVEN_FIGHT_START()
{
return msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_START;
}
public void OnResponse_MSG_CG_GOD_PATH_SEVEN_FIGHT_START(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_SEVEN_FIGHT_START MSG_CG_GOD_PATH_SEVEN_FIGHT_START = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_SEVEN_FIGHT_START>(stream);
msgName = "MSG_CG_GOD_PATH_SEVEN_FIGHT_START";
Parser.Parse(MSG_CG_GOD_PATH_SEVEN_FIGHT_START);
}
public object Deserialize_MSG_CG_GOD_PATH_SEVEN_FIGHT_START(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_SEVEN_FIGHT_START>(stream);
}

MSG_CG_GOD_PATH_USE_ITEM msg_MSG_CG_GOD_PATH_USE_ITEM;

public object Init_MSG_CG_GOD_PATH_USE_ITEM()
{
msg_MSG_CG_GOD_PATH_USE_ITEM = new MSG_CG_GOD_PATH_USE_ITEM();
return msg_MSG_CG_GOD_PATH_USE_ITEM;
}
public object Get_MSG_CG_GOD_PATH_USE_ITEM()
{
return msg_MSG_CG_GOD_PATH_USE_ITEM;
}
public object New_MSG_CG_GOD_PATH_USE_ITEM()
{
return msg_MSG_CG_GOD_PATH_USE_ITEM;
}
public void OnResponse_MSG_CG_GOD_PATH_USE_ITEM(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_USE_ITEM MSG_CG_GOD_PATH_USE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_USE_ITEM>(stream);
msgName = "MSG_CG_GOD_PATH_USE_ITEM";
Parser.Parse(MSG_CG_GOD_PATH_USE_ITEM);
}
public object Deserialize_MSG_CG_GOD_PATH_USE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_USE_ITEM>(stream);
}

MSG_CG_GOD_PATH_TRAIN_BODY_BUY msg_MSG_CG_GOD_PATH_TRAIN_BODY_BUY;

public object Init_MSG_CG_GOD_PATH_TRAIN_BODY_BUY()
{
msg_MSG_CG_GOD_PATH_TRAIN_BODY_BUY = new MSG_CG_GOD_PATH_TRAIN_BODY_BUY();
return msg_MSG_CG_GOD_PATH_TRAIN_BODY_BUY;
}
public object Get_MSG_CG_GOD_PATH_TRAIN_BODY_BUY()
{
return msg_MSG_CG_GOD_PATH_TRAIN_BODY_BUY;
}
public object New_MSG_CG_GOD_PATH_TRAIN_BODY_BUY()
{
return msg_MSG_CG_GOD_PATH_TRAIN_BODY_BUY;
}
public void OnResponse_MSG_CG_GOD_PATH_TRAIN_BODY_BUY(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_TRAIN_BODY_BUY MSG_CG_GOD_PATH_TRAIN_BODY_BUY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_TRAIN_BODY_BUY>(stream);
msgName = "MSG_CG_GOD_PATH_TRAIN_BODY_BUY";
Parser.Parse(MSG_CG_GOD_PATH_TRAIN_BODY_BUY);
}
public object Deserialize_MSG_CG_GOD_PATH_TRAIN_BODY_BUY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_TRAIN_BODY_BUY>(stream);
}

MSG_CG_GOD_PATH_TRAIN_BODY msg_MSG_CG_GOD_PATH_TRAIN_BODY;

public object Init_MSG_CG_GOD_PATH_TRAIN_BODY()
{
msg_MSG_CG_GOD_PATH_TRAIN_BODY = new MSG_CG_GOD_PATH_TRAIN_BODY();
return msg_MSG_CG_GOD_PATH_TRAIN_BODY;
}
public object Get_MSG_CG_GOD_PATH_TRAIN_BODY()
{
return msg_MSG_CG_GOD_PATH_TRAIN_BODY;
}
public object New_MSG_CG_GOD_PATH_TRAIN_BODY()
{
return msg_MSG_CG_GOD_PATH_TRAIN_BODY;
}
public void OnResponse_MSG_CG_GOD_PATH_TRAIN_BODY(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_TRAIN_BODY MSG_CG_GOD_PATH_TRAIN_BODY = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_TRAIN_BODY>(stream);
msgName = "MSG_CG_GOD_PATH_TRAIN_BODY";
Parser.Parse(MSG_CG_GOD_PATH_TRAIN_BODY);
}
public object Deserialize_MSG_CG_GOD_PATH_TRAIN_BODY(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_TRAIN_BODY>(stream);
}

MSG_CG_GOD_FINISH_STAGE_TASK msg_MSG_CG_GOD_FINISH_STAGE_TASK;

public object Init_MSG_CG_GOD_FINISH_STAGE_TASK()
{
msg_MSG_CG_GOD_FINISH_STAGE_TASK = new MSG_CG_GOD_FINISH_STAGE_TASK();
return msg_MSG_CG_GOD_FINISH_STAGE_TASK;
}
public object Get_MSG_CG_GOD_FINISH_STAGE_TASK()
{
return msg_MSG_CG_GOD_FINISH_STAGE_TASK;
}
public object New_MSG_CG_GOD_FINISH_STAGE_TASK()
{
return msg_MSG_CG_GOD_FINISH_STAGE_TASK;
}
public void OnResponse_MSG_CG_GOD_FINISH_STAGE_TASK(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_FINISH_STAGE_TASK MSG_CG_GOD_FINISH_STAGE_TASK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_FINISH_STAGE_TASK>(stream);
msgName = "MSG_CG_GOD_FINISH_STAGE_TASK";
Parser.Parse(MSG_CG_GOD_FINISH_STAGE_TASK);
}
public object Deserialize_MSG_CG_GOD_FINISH_STAGE_TASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_FINISH_STAGE_TASK>(stream);
}

MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE;

public object Init_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE()
{
msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE = new MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE();
return msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE;
}
public object Get_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE()
{
return msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE;
}
public object New_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE()
{
return msg_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE;
}
public void OnResponse_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE>(stream);
msgName = "MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE";
Parser.Parse(MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE);
}
public object Deserialize_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE>(stream);
}

MSG_CG_GOD_PATH_BUY_OCEAN_HEART msg_MSG_CG_GOD_PATH_BUY_OCEAN_HEART;

public object Init_MSG_CG_GOD_PATH_BUY_OCEAN_HEART()
{
msg_MSG_CG_GOD_PATH_BUY_OCEAN_HEART = new MSG_CG_GOD_PATH_BUY_OCEAN_HEART();
return msg_MSG_CG_GOD_PATH_BUY_OCEAN_HEART;
}
public object Get_MSG_CG_GOD_PATH_BUY_OCEAN_HEART()
{
return msg_MSG_CG_GOD_PATH_BUY_OCEAN_HEART;
}
public object New_MSG_CG_GOD_PATH_BUY_OCEAN_HEART()
{
return msg_MSG_CG_GOD_PATH_BUY_OCEAN_HEART;
}
public void OnResponse_MSG_CG_GOD_PATH_BUY_OCEAN_HEART(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_BUY_OCEAN_HEART MSG_CG_GOD_PATH_BUY_OCEAN_HEART = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_BUY_OCEAN_HEART>(stream);
msgName = "MSG_CG_GOD_PATH_BUY_OCEAN_HEART";
Parser.Parse(MSG_CG_GOD_PATH_BUY_OCEAN_HEART);
}
public object Deserialize_MSG_CG_GOD_PATH_BUY_OCEAN_HEART(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_BUY_OCEAN_HEART>(stream);
}

MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART msg_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART;

public object Init_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART()
{
msg_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART = new MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART();
return msg_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART;
}
public object Get_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART()
{
return msg_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART;
}
public object New_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART()
{
return msg_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART;
}
public void OnResponse_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART>(stream);
msgName = "MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART";
Parser.Parse(MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART);
}
public object Deserialize_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART>(stream);
}

MSG_CG_GOD_PATH_OCEAN_HEART_DRAW msg_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW;

public object Init_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW()
{
msg_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW = new MSG_CG_GOD_PATH_OCEAN_HEART_DRAW();
return msg_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW;
}
public object Get_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW()
{
return msg_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW;
}
public object New_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW()
{
return msg_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW;
}
public void OnResponse_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_OCEAN_HEART_DRAW MSG_CG_GOD_PATH_OCEAN_HEART_DRAW = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_OCEAN_HEART_DRAW>(stream);
msgName = "MSG_CG_GOD_PATH_OCEAN_HEART_DRAW";
Parser.Parse(MSG_CG_GOD_PATH_OCEAN_HEART_DRAW);
}
public object Deserialize_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_OCEAN_HEART_DRAW>(stream);
}

MSG_CG_GOD_PATH_BUY_TRIDENT msg_MSG_CG_GOD_PATH_BUY_TRIDENT;

public object Init_MSG_CG_GOD_PATH_BUY_TRIDENT()
{
msg_MSG_CG_GOD_PATH_BUY_TRIDENT = new MSG_CG_GOD_PATH_BUY_TRIDENT();
return msg_MSG_CG_GOD_PATH_BUY_TRIDENT;
}
public object Get_MSG_CG_GOD_PATH_BUY_TRIDENT()
{
return msg_MSG_CG_GOD_PATH_BUY_TRIDENT;
}
public object New_MSG_CG_GOD_PATH_BUY_TRIDENT()
{
return msg_MSG_CG_GOD_PATH_BUY_TRIDENT;
}
public void OnResponse_MSG_CG_GOD_PATH_BUY_TRIDENT(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_BUY_TRIDENT MSG_CG_GOD_PATH_BUY_TRIDENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_BUY_TRIDENT>(stream);
msgName = "MSG_CG_GOD_PATH_BUY_TRIDENT";
Parser.Parse(MSG_CG_GOD_PATH_BUY_TRIDENT);
}
public object Deserialize_MSG_CG_GOD_PATH_BUY_TRIDENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_BUY_TRIDENT>(stream);
}

MSG_CG_GOD_PATH_USE_TRIDENT msg_MSG_CG_GOD_PATH_USE_TRIDENT;

public object Init_MSG_CG_GOD_PATH_USE_TRIDENT()
{
msg_MSG_CG_GOD_PATH_USE_TRIDENT = new MSG_CG_GOD_PATH_USE_TRIDENT();
return msg_MSG_CG_GOD_PATH_USE_TRIDENT;
}
public object Get_MSG_CG_GOD_PATH_USE_TRIDENT()
{
return msg_MSG_CG_GOD_PATH_USE_TRIDENT;
}
public object New_MSG_CG_GOD_PATH_USE_TRIDENT()
{
return msg_MSG_CG_GOD_PATH_USE_TRIDENT;
}
public void OnResponse_MSG_CG_GOD_PATH_USE_TRIDENT(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_USE_TRIDENT MSG_CG_GOD_PATH_USE_TRIDENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_USE_TRIDENT>(stream);
msgName = "MSG_CG_GOD_PATH_USE_TRIDENT";
Parser.Parse(MSG_CG_GOD_PATH_USE_TRIDENT);
}
public object Deserialize_MSG_CG_GOD_PATH_USE_TRIDENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_USE_TRIDENT>(stream);
}

MSG_CG_GOD_PATH_TRIDENT_RESULT msg_MSG_CG_GOD_PATH_TRIDENT_RESULT;

public object Init_MSG_CG_GOD_PATH_TRIDENT_RESULT()
{
msg_MSG_CG_GOD_PATH_TRIDENT_RESULT = new MSG_CG_GOD_PATH_TRIDENT_RESULT();
return msg_MSG_CG_GOD_PATH_TRIDENT_RESULT;
}
public object Get_MSG_CG_GOD_PATH_TRIDENT_RESULT()
{
return msg_MSG_CG_GOD_PATH_TRIDENT_RESULT;
}
public object New_MSG_CG_GOD_PATH_TRIDENT_RESULT()
{
return msg_MSG_CG_GOD_PATH_TRIDENT_RESULT;
}
public void OnResponse_MSG_CG_GOD_PATH_TRIDENT_RESULT(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_TRIDENT_RESULT MSG_CG_GOD_PATH_TRIDENT_RESULT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_TRIDENT_RESULT>(stream);
msgName = "MSG_CG_GOD_PATH_TRIDENT_RESULT";
Parser.Parse(MSG_CG_GOD_PATH_TRIDENT_RESULT);
}
public object Deserialize_MSG_CG_GOD_PATH_TRIDENT_RESULT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_TRIDENT_RESULT>(stream);
}

MSG_CG_GOD_PATH_PUSH_TRIDENT msg_MSG_CG_GOD_PATH_PUSH_TRIDENT;

public object Init_MSG_CG_GOD_PATH_PUSH_TRIDENT()
{
msg_MSG_CG_GOD_PATH_PUSH_TRIDENT = new MSG_CG_GOD_PATH_PUSH_TRIDENT();
return msg_MSG_CG_GOD_PATH_PUSH_TRIDENT;
}
public object Get_MSG_CG_GOD_PATH_PUSH_TRIDENT()
{
return msg_MSG_CG_GOD_PATH_PUSH_TRIDENT;
}
public object New_MSG_CG_GOD_PATH_PUSH_TRIDENT()
{
return msg_MSG_CG_GOD_PATH_PUSH_TRIDENT;
}
public void OnResponse_MSG_CG_GOD_PATH_PUSH_TRIDENT(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_PUSH_TRIDENT MSG_CG_GOD_PATH_PUSH_TRIDENT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_PUSH_TRIDENT>(stream);
msgName = "MSG_CG_GOD_PATH_PUSH_TRIDENT";
Parser.Parse(MSG_CG_GOD_PATH_PUSH_TRIDENT);
}
public object Deserialize_MSG_CG_GOD_PATH_PUSH_TRIDENT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_PUSH_TRIDENT>(stream);
}

MSG_CG_GOD_PATH_LIGHT_PUZZLE msg_MSG_CG_GOD_PATH_LIGHT_PUZZLE;

public object Init_MSG_CG_GOD_PATH_LIGHT_PUZZLE()
{
msg_MSG_CG_GOD_PATH_LIGHT_PUZZLE = new MSG_CG_GOD_PATH_LIGHT_PUZZLE();
return msg_MSG_CG_GOD_PATH_LIGHT_PUZZLE;
}
public object Get_MSG_CG_GOD_PATH_LIGHT_PUZZLE()
{
return msg_MSG_CG_GOD_PATH_LIGHT_PUZZLE;
}
public object New_MSG_CG_GOD_PATH_LIGHT_PUZZLE()
{
return msg_MSG_CG_GOD_PATH_LIGHT_PUZZLE;
}
public void OnResponse_MSG_CG_GOD_PATH_LIGHT_PUZZLE(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_LIGHT_PUZZLE MSG_CG_GOD_PATH_LIGHT_PUZZLE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_LIGHT_PUZZLE>(stream);
msgName = "MSG_CG_GOD_PATH_LIGHT_PUZZLE";
Parser.Parse(MSG_CG_GOD_PATH_LIGHT_PUZZLE);
}
public object Deserialize_MSG_CG_GOD_PATH_LIGHT_PUZZLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_LIGHT_PUZZLE>(stream);
}

MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP msg_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP;

public object Init_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP()
{
msg_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP = new MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP();
return msg_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP;
}
public object Get_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP()
{
return msg_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP;
}
public object New_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP()
{
return msg_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP;
}
public void OnResponse_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP>(stream);
msgName = "MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP";
Parser.Parse(MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP);
}
public object Deserialize_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP>(stream);
}

MSG_CG_GOD_PATH_HEIGHT_ROCK msg_MSG_CG_GOD_PATH_HEIGHT_ROCK;

public object Init_MSG_CG_GOD_PATH_HEIGHT_ROCK()
{
msg_MSG_CG_GOD_PATH_HEIGHT_ROCK = new MSG_CG_GOD_PATH_HEIGHT_ROCK();
return msg_MSG_CG_GOD_PATH_HEIGHT_ROCK;
}
public object Get_MSG_CG_GOD_PATH_HEIGHT_ROCK()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_ROCK;
}
public object New_MSG_CG_GOD_PATH_HEIGHT_ROCK()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_ROCK;
}
public void OnResponse_MSG_CG_GOD_PATH_HEIGHT_ROCK(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_HEIGHT_ROCK MSG_CG_GOD_PATH_HEIGHT_ROCK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_ROCK>(stream);
msgName = "MSG_CG_GOD_PATH_HEIGHT_ROCK";
Parser.Parse(MSG_CG_GOD_PATH_HEIGHT_ROCK);
}
public object Deserialize_MSG_CG_GOD_PATH_HEIGHT_ROCK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_ROCK>(stream);
}

MSG_CG_GOD_PATH_HEIGHT_USE_ITEM msg_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM;

public object Init_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM()
{
msg_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM = new MSG_CG_GOD_PATH_HEIGHT_USE_ITEM();
return msg_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM;
}
public object Get_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM;
}
public object New_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM;
}
public void OnResponse_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_HEIGHT_USE_ITEM MSG_CG_GOD_PATH_HEIGHT_USE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_USE_ITEM>(stream);
msgName = "MSG_CG_GOD_PATH_HEIGHT_USE_ITEM";
Parser.Parse(MSG_CG_GOD_PATH_HEIGHT_USE_ITEM);
}
public object Deserialize_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_USE_ITEM>(stream);
}

MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM msg_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM;

public object Init_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM()
{
msg_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM = new MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM();
return msg_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM;
}
public object Get_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM;
}
public object New_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM;
}
public void OnResponse_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM>(stream);
msgName = "MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM";
Parser.Parse(MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM);
}
public object Deserialize_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM>(stream);
}

MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD msg_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD;

public object Init_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD()
{
msg_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD = new MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD();
return msg_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD;
}
public object Get_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD;
}
public object New_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD;
}
public void OnResponse_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD>(stream);
msgName = "MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD";
Parser.Parse(MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD);
}
public object Deserialize_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD>(stream);
}

MSG_CG_GOD_PATH_HEIGHT_GET_REWARD msg_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD;

public object Init_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD()
{
msg_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD = new MSG_CG_GOD_PATH_HEIGHT_GET_REWARD();
return msg_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD;
}
public object Get_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD;
}
public object New_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD;
}
public void OnResponse_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_HEIGHT_GET_REWARD MSG_CG_GOD_PATH_HEIGHT_GET_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_GET_REWARD>(stream);
msgName = "MSG_CG_GOD_PATH_HEIGHT_GET_REWARD";
Parser.Parse(MSG_CG_GOD_PATH_HEIGHT_GET_REWARD);
}
public object Deserialize_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_GET_REWARD>(stream);
}

MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO msg_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO;

public object Init_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO()
{
msg_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO = new MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO();
return msg_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO;
}
public object Get_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO;
}
public object New_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO()
{
return msg_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO;
}
public void OnResponse_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO>(stream);
msgName = "MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO";
Parser.Parse(MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO);
}
public object Deserialize_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO>(stream);
}

MSG_CG_WELFARE_TRIGGER_STATE msg_MSG_CG_WELFARE_TRIGGER_STATE;

public object Init_MSG_CG_WELFARE_TRIGGER_STATE()
{
msg_MSG_CG_WELFARE_TRIGGER_STATE = new MSG_CG_WELFARE_TRIGGER_STATE();
return msg_MSG_CG_WELFARE_TRIGGER_STATE;
}
public object Get_MSG_CG_WELFARE_TRIGGER_STATE()
{
return msg_MSG_CG_WELFARE_TRIGGER_STATE;
}
public object New_MSG_CG_WELFARE_TRIGGER_STATE()
{
return msg_MSG_CG_WELFARE_TRIGGER_STATE;
}
public void OnResponse_MSG_CG_WELFARE_TRIGGER_STATE(MemoryStream stream,out string msgName)
{
MSG_CG_WELFARE_TRIGGER_STATE MSG_CG_WELFARE_TRIGGER_STATE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_WELFARE_TRIGGER_STATE>(stream);
msgName = "MSG_CG_WELFARE_TRIGGER_STATE";
Parser.Parse(MSG_CG_WELFARE_TRIGGER_STATE);
}
public object Deserialize_MSG_CG_WELFARE_TRIGGER_STATE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_WELFARE_TRIGGER_STATE>(stream);
}

MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE msg_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE;

public object Init_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE()
{
msg_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE = new MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE();
return msg_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE;
}
public object Get_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE()
{
return msg_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE;
}
public object New_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE()
{
return msg_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE;
}
public void OnResponse_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE(MemoryStream stream,out string msgName)
{
MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE>(stream);
msgName = "MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE";
Parser.Parse(MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE);
}
public object Deserialize_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE>(stream);
}

MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD msg_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD;

public object Init_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD()
{
msg_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD = new MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD();
return msg_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD;
}
public object Get_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD()
{
return msg_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD;
}
public object New_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD()
{
return msg_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD;
}
public void OnResponse_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD>(stream);
msgName = "MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD";
Parser.Parse(MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD);
}
public object Deserialize_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD>(stream);
}

MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD msg_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD;

public object Init_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD()
{
msg_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD = new MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD();
return msg_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD;
}
public object Get_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD()
{
return msg_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD;
}
public object New_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD()
{
return msg_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD;
}
public void OnResponse_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD>(stream);
msgName = "MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD";
Parser.Parse(MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD);
}
public object Deserialize_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD>(stream);
}

MSG_CG_ENTER_CROSS_BATTLE_MAP msg_MSG_CG_ENTER_CROSS_BATTLE_MAP;

public object Init_MSG_CG_ENTER_CROSS_BATTLE_MAP()
{
msg_MSG_CG_ENTER_CROSS_BATTLE_MAP = new MSG_CG_ENTER_CROSS_BATTLE_MAP();
return msg_MSG_CG_ENTER_CROSS_BATTLE_MAP;
}
public object Get_MSG_CG_ENTER_CROSS_BATTLE_MAP()
{
return msg_MSG_CG_ENTER_CROSS_BATTLE_MAP;
}
public object New_MSG_CG_ENTER_CROSS_BATTLE_MAP()
{
return msg_MSG_CG_ENTER_CROSS_BATTLE_MAP;
}
public void OnResponse_MSG_CG_ENTER_CROSS_BATTLE_MAP(MemoryStream stream,out string msgName)
{
MSG_CG_ENTER_CROSS_BATTLE_MAP MSG_CG_ENTER_CROSS_BATTLE_MAP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ENTER_CROSS_BATTLE_MAP>(stream);
msgName = "MSG_CG_ENTER_CROSS_BATTLE_MAP";
Parser.Parse(MSG_CG_ENTER_CROSS_BATTLE_MAP);
}
public object Deserialize_MSG_CG_ENTER_CROSS_BATTLE_MAP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ENTER_CROSS_BATTLE_MAP>(stream);
}

MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER msg_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER;

public object Init_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER()
{
msg_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER = new MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER();
return msg_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER;
}
public object Get_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER()
{
return msg_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER;
}
public object New_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER()
{
return msg_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER;
}
public void OnResponse_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER>(stream);
msgName = "MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER";
Parser.Parse(MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER);
}
public object Deserialize_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER>(stream);
}

MSG_CG_SHOW_CROSS_BATTLE_FINALS msg_MSG_CG_SHOW_CROSS_BATTLE_FINALS;

public object Init_MSG_CG_SHOW_CROSS_BATTLE_FINALS()
{
msg_MSG_CG_SHOW_CROSS_BATTLE_FINALS = new MSG_CG_SHOW_CROSS_BATTLE_FINALS();
return msg_MSG_CG_SHOW_CROSS_BATTLE_FINALS;
}
public object Get_MSG_CG_SHOW_CROSS_BATTLE_FINALS()
{
return msg_MSG_CG_SHOW_CROSS_BATTLE_FINALS;
}
public object New_MSG_CG_SHOW_CROSS_BATTLE_FINALS()
{
return msg_MSG_CG_SHOW_CROSS_BATTLE_FINALS;
}
public void OnResponse_MSG_CG_SHOW_CROSS_BATTLE_FINALS(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_CROSS_BATTLE_FINALS MSG_CG_SHOW_CROSS_BATTLE_FINALS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CROSS_BATTLE_FINALS>(stream);
msgName = "MSG_CG_SHOW_CROSS_BATTLE_FINALS";
Parser.Parse(MSG_CG_SHOW_CROSS_BATTLE_FINALS);
}
public object Deserialize_MSG_CG_SHOW_CROSS_BATTLE_FINALS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CROSS_BATTLE_FINALS>(stream);
}

MSG_CG_SHOW_CROSS_LEADER_INFO msg_MSG_CG_SHOW_CROSS_LEADER_INFO;

public object Init_MSG_CG_SHOW_CROSS_LEADER_INFO()
{
msg_MSG_CG_SHOW_CROSS_LEADER_INFO = new MSG_CG_SHOW_CROSS_LEADER_INFO();
return msg_MSG_CG_SHOW_CROSS_LEADER_INFO;
}
public object Get_MSG_CG_SHOW_CROSS_LEADER_INFO()
{
return msg_MSG_CG_SHOW_CROSS_LEADER_INFO;
}
public object New_MSG_CG_SHOW_CROSS_LEADER_INFO()
{
return msg_MSG_CG_SHOW_CROSS_LEADER_INFO;
}
public void OnResponse_MSG_CG_SHOW_CROSS_LEADER_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_SHOW_CROSS_LEADER_INFO MSG_CG_SHOW_CROSS_LEADER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CROSS_LEADER_INFO>(stream);
msgName = "MSG_CG_SHOW_CROSS_LEADER_INFO";
Parser.Parse(MSG_CG_SHOW_CROSS_LEADER_INFO);
}
public object Deserialize_MSG_CG_SHOW_CROSS_LEADER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOW_CROSS_LEADER_INFO>(stream);
}

MSG_CG_UPDATE_CROSS_QUEUE msg_MSG_CG_UPDATE_CROSS_QUEUE;

public object Init_MSG_CG_UPDATE_CROSS_QUEUE()
{
msg_MSG_CG_UPDATE_CROSS_QUEUE = new MSG_CG_UPDATE_CROSS_QUEUE();
return msg_MSG_CG_UPDATE_CROSS_QUEUE;
}
public object Get_MSG_CG_UPDATE_CROSS_QUEUE()
{
return msg_MSG_CG_UPDATE_CROSS_QUEUE;
}
public object New_MSG_CG_UPDATE_CROSS_QUEUE()
{
return msg_MSG_CG_UPDATE_CROSS_QUEUE;
}
public void OnResponse_MSG_CG_UPDATE_CROSS_QUEUE(MemoryStream stream,out string msgName)
{
MSG_CG_UPDATE_CROSS_QUEUE MSG_CG_UPDATE_CROSS_QUEUE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPDATE_CROSS_QUEUE>(stream);
msgName = "MSG_CG_UPDATE_CROSS_QUEUE";
Parser.Parse(MSG_CG_UPDATE_CROSS_QUEUE);
}
public object Deserialize_MSG_CG_UPDATE_CROSS_QUEUE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPDATE_CROSS_QUEUE>(stream);
}

MSG_CG_GET_CROSS_VIDEO msg_MSG_CG_GET_CROSS_VIDEO;

public object Init_MSG_CG_GET_CROSS_VIDEO()
{
msg_MSG_CG_GET_CROSS_VIDEO = new MSG_CG_GET_CROSS_VIDEO();
return msg_MSG_CG_GET_CROSS_VIDEO;
}
public object Get_MSG_CG_GET_CROSS_VIDEO()
{
return msg_MSG_CG_GET_CROSS_VIDEO;
}
public object New_MSG_CG_GET_CROSS_VIDEO()
{
return msg_MSG_CG_GET_CROSS_VIDEO;
}
public void OnResponse_MSG_CG_GET_CROSS_VIDEO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CROSS_VIDEO MSG_CG_GET_CROSS_VIDEO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CROSS_VIDEO>(stream);
msgName = "MSG_CG_GET_CROSS_VIDEO";
Parser.Parse(MSG_CG_GET_CROSS_VIDEO);
}
public object Deserialize_MSG_CG_GET_CROSS_VIDEO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CROSS_VIDEO>(stream);
}

MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD msg_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD;

public object Init_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD()
{
msg_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD = new MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD();
return msg_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD;
}
public object Get_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD()
{
return msg_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD;
}
public object New_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD()
{
return msg_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD;
}
public void OnResponse_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD>(stream);
msgName = "MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD";
Parser.Parse(MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD);
}
public object Deserialize_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD>(stream);
}

MSG_CG_GET_GUESSING_INFO msg_MSG_CG_GET_GUESSING_INFO;

public object Init_MSG_CG_GET_GUESSING_INFO()
{
msg_MSG_CG_GET_GUESSING_INFO = new MSG_CG_GET_GUESSING_INFO();
return msg_MSG_CG_GET_GUESSING_INFO;
}
public object Get_MSG_CG_GET_GUESSING_INFO()
{
return msg_MSG_CG_GET_GUESSING_INFO;
}
public object New_MSG_CG_GET_GUESSING_INFO()
{
return msg_MSG_CG_GET_GUESSING_INFO;
}
public void OnResponse_MSG_CG_GET_GUESSING_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_GUESSING_INFO MSG_CG_GET_GUESSING_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_GUESSING_INFO>(stream);
msgName = "MSG_CG_GET_GUESSING_INFO";
Parser.Parse(MSG_CG_GET_GUESSING_INFO);
}
public object Deserialize_MSG_CG_GET_GUESSING_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_GUESSING_INFO>(stream);
}

MSG_CG_CROSS_GUESSING_CHOOSE msg_MSG_CG_CROSS_GUESSING_CHOOSE;

public object Init_MSG_CG_CROSS_GUESSING_CHOOSE()
{
msg_MSG_CG_CROSS_GUESSING_CHOOSE = new MSG_CG_CROSS_GUESSING_CHOOSE();
return msg_MSG_CG_CROSS_GUESSING_CHOOSE;
}
public object Get_MSG_CG_CROSS_GUESSING_CHOOSE()
{
return msg_MSG_CG_CROSS_GUESSING_CHOOSE;
}
public object New_MSG_CG_CROSS_GUESSING_CHOOSE()
{
return msg_MSG_CG_CROSS_GUESSING_CHOOSE;
}
public void OnResponse_MSG_CG_CROSS_GUESSING_CHOOSE(MemoryStream stream,out string msgName)
{
MSG_CG_CROSS_GUESSING_CHOOSE MSG_CG_CROSS_GUESSING_CHOOSE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CROSS_GUESSING_CHOOSE>(stream);
msgName = "MSG_CG_CROSS_GUESSING_CHOOSE";
Parser.Parse(MSG_CG_CROSS_GUESSING_CHOOSE);
}
public object Deserialize_MSG_CG_CROSS_GUESSING_CHOOSE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CROSS_GUESSING_CHOOSE>(stream);
}

MSG_CG_GET_WISHPOOL_UPDATE msg_MSG_CG_GET_WISHPOOL_UPDATE;

public object Init_MSG_CG_GET_WISHPOOL_UPDATE()
{
msg_MSG_CG_GET_WISHPOOL_UPDATE = new MSG_CG_GET_WISHPOOL_UPDATE();
return msg_MSG_CG_GET_WISHPOOL_UPDATE;
}
public object Get_MSG_CG_GET_WISHPOOL_UPDATE()
{
return msg_MSG_CG_GET_WISHPOOL_UPDATE;
}
public object New_MSG_CG_GET_WISHPOOL_UPDATE()
{
return msg_MSG_CG_GET_WISHPOOL_UPDATE;
}
public void OnResponse_MSG_CG_GET_WISHPOOL_UPDATE(MemoryStream stream,out string msgName)
{
MSG_CG_GET_WISHPOOL_UPDATE MSG_CG_GET_WISHPOOL_UPDATE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_WISHPOOL_UPDATE>(stream);
msgName = "MSG_CG_GET_WISHPOOL_UPDATE";
Parser.Parse(MSG_CG_GET_WISHPOOL_UPDATE);
}
public object Deserialize_MSG_CG_GET_WISHPOOL_UPDATE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_WISHPOOL_UPDATE>(stream);
}

MSG_CG_USINIG_WISHPOOL msg_MSG_CG_USINIG_WISHPOOL;

public object Init_MSG_CG_USINIG_WISHPOOL()
{
msg_MSG_CG_USINIG_WISHPOOL = new MSG_CG_USINIG_WISHPOOL();
return msg_MSG_CG_USINIG_WISHPOOL;
}
public object Get_MSG_CG_USINIG_WISHPOOL()
{
return msg_MSG_CG_USINIG_WISHPOOL;
}
public object New_MSG_CG_USINIG_WISHPOOL()
{
return msg_MSG_CG_USINIG_WISHPOOL;
}
public void OnResponse_MSG_CG_USINIG_WISHPOOL(MemoryStream stream,out string msgName)
{
MSG_CG_USINIG_WISHPOOL MSG_CG_USINIG_WISHPOOL = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USINIG_WISHPOOL>(stream);
msgName = "MSG_CG_USINIG_WISHPOOL";
Parser.Parse(MSG_CG_USINIG_WISHPOOL);
}
public object Deserialize_MSG_CG_USINIG_WISHPOOL(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USINIG_WISHPOOL>(stream);
}

MSG_CG_CAMPBUILD_GO msg_MSG_CG_CAMPBUILD_GO;

public object Init_MSG_CG_CAMPBUILD_GO()
{
msg_MSG_CG_CAMPBUILD_GO = new MSG_CG_CAMPBUILD_GO();
return msg_MSG_CG_CAMPBUILD_GO;
}
public object Get_MSG_CG_CAMPBUILD_GO()
{
return msg_MSG_CG_CAMPBUILD_GO;
}
public object New_MSG_CG_CAMPBUILD_GO()
{
return msg_MSG_CG_CAMPBUILD_GO;
}
public void OnResponse_MSG_CG_CAMPBUILD_GO(MemoryStream stream,out string msgName)
{
MSG_CG_CAMPBUILD_GO MSG_CG_CAMPBUILD_GO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAMPBUILD_GO>(stream);
msgName = "MSG_CG_CAMPBUILD_GO";
Parser.Parse(MSG_CG_CAMPBUILD_GO);
}
public object Deserialize_MSG_CG_CAMPBUILD_GO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAMPBUILD_GO>(stream);
}

MSG_CG_BUY_CAMPBUILD_GO_COUNT msg_MSG_CG_BUY_CAMPBUILD_GO_COUNT;

public object Init_MSG_CG_BUY_CAMPBUILD_GO_COUNT()
{
msg_MSG_CG_BUY_CAMPBUILD_GO_COUNT = new MSG_CG_BUY_CAMPBUILD_GO_COUNT();
return msg_MSG_CG_BUY_CAMPBUILD_GO_COUNT;
}
public object Get_MSG_CG_BUY_CAMPBUILD_GO_COUNT()
{
return msg_MSG_CG_BUY_CAMPBUILD_GO_COUNT;
}
public object New_MSG_CG_BUY_CAMPBUILD_GO_COUNT()
{
return msg_MSG_CG_BUY_CAMPBUILD_GO_COUNT;
}
public void OnResponse_MSG_CG_BUY_CAMPBUILD_GO_COUNT(MemoryStream stream,out string msgName)
{
MSG_CG_BUY_CAMPBUILD_GO_COUNT MSG_CG_BUY_CAMPBUILD_GO_COUNT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_CAMPBUILD_GO_COUNT>(stream);
msgName = "MSG_CG_BUY_CAMPBUILD_GO_COUNT";
Parser.Parse(MSG_CG_BUY_CAMPBUILD_GO_COUNT);
}
public object Deserialize_MSG_CG_BUY_CAMPBUILD_GO_COUNT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BUY_CAMPBUILD_GO_COUNT>(stream);
}

MSG_CG_CAMPBUILD_RANK_LIST msg_MSG_CG_CAMPBUILD_RANK_LIST;

public object Init_MSG_CG_CAMPBUILD_RANK_LIST()
{
msg_MSG_CG_CAMPBUILD_RANK_LIST = new MSG_CG_CAMPBUILD_RANK_LIST();
return msg_MSG_CG_CAMPBUILD_RANK_LIST;
}
public object Get_MSG_CG_CAMPBUILD_RANK_LIST()
{
return msg_MSG_CG_CAMPBUILD_RANK_LIST;
}
public object New_MSG_CG_CAMPBUILD_RANK_LIST()
{
return msg_MSG_CG_CAMPBUILD_RANK_LIST;
}
public void OnResponse_MSG_CG_CAMPBUILD_RANK_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_CAMPBUILD_RANK_LIST MSG_CG_CAMPBUILD_RANK_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAMPBUILD_RANK_LIST>(stream);
msgName = "MSG_CG_CAMPBUILD_RANK_LIST";
Parser.Parse(MSG_CG_CAMPBUILD_RANK_LIST);
}
public object Deserialize_MSG_CG_CAMPBUILD_RANK_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAMPBUILD_RANK_LIST>(stream);
}

MSG_CG_OPEN_CAMPBUILD_BOX msg_MSG_CG_OPEN_CAMPBUILD_BOX;

public object Init_MSG_CG_OPEN_CAMPBUILD_BOX()
{
msg_MSG_CG_OPEN_CAMPBUILD_BOX = new MSG_CG_OPEN_CAMPBUILD_BOX();
return msg_MSG_CG_OPEN_CAMPBUILD_BOX;
}
public object Get_MSG_CG_OPEN_CAMPBUILD_BOX()
{
return msg_MSG_CG_OPEN_CAMPBUILD_BOX;
}
public object New_MSG_CG_OPEN_CAMPBUILD_BOX()
{
return msg_MSG_CG_OPEN_CAMPBUILD_BOX;
}
public void OnResponse_MSG_CG_OPEN_CAMPBUILD_BOX(MemoryStream stream,out string msgName)
{
MSG_CG_OPEN_CAMPBUILD_BOX MSG_CG_OPEN_CAMPBUILD_BOX = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_OPEN_CAMPBUILD_BOX>(stream);
msgName = "MSG_CG_OPEN_CAMPBUILD_BOX";
Parser.Parse(MSG_CG_OPEN_CAMPBUILD_BOX);
}
public object Deserialize_MSG_CG_OPEN_CAMPBUILD_BOX(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_OPEN_CAMPBUILD_BOX>(stream);
}

MSG_CG_GET_CAMPBUILD_INFO msg_MSG_CG_GET_CAMPBUILD_INFO;

public object Init_MSG_CG_GET_CAMPBUILD_INFO()
{
msg_MSG_CG_GET_CAMPBUILD_INFO = new MSG_CG_GET_CAMPBUILD_INFO();
return msg_MSG_CG_GET_CAMPBUILD_INFO;
}
public object Get_MSG_CG_GET_CAMPBUILD_INFO()
{
return msg_MSG_CG_GET_CAMPBUILD_INFO;
}
public object New_MSG_CG_GET_CAMPBUILD_INFO()
{
return msg_MSG_CG_GET_CAMPBUILD_INFO;
}
public void OnResponse_MSG_CG_GET_CAMPBUILD_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CAMPBUILD_INFO MSG_CG_GET_CAMPBUILD_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMPBUILD_INFO>(stream);
msgName = "MSG_CG_GET_CAMPBUILD_INFO";
Parser.Parse(MSG_CG_GET_CAMPBUILD_INFO);
}
public object Deserialize_MSG_CG_GET_CAMPBUILD_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMPBUILD_INFO>(stream);
}

MSG_CG_GET_CAMPBATTLE_INFO msg_MSG_CG_GET_CAMPBATTLE_INFO;

public object Init_MSG_CG_GET_CAMPBATTLE_INFO()
{
msg_MSG_CG_GET_CAMPBATTLE_INFO = new MSG_CG_GET_CAMPBATTLE_INFO();
return msg_MSG_CG_GET_CAMPBATTLE_INFO;
}
public object Get_MSG_CG_GET_CAMPBATTLE_INFO()
{
return msg_MSG_CG_GET_CAMPBATTLE_INFO;
}
public object New_MSG_CG_GET_CAMPBATTLE_INFO()
{
return msg_MSG_CG_GET_CAMPBATTLE_INFO;
}
public void OnResponse_MSG_CG_GET_CAMPBATTLE_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CAMPBATTLE_INFO MSG_CG_GET_CAMPBATTLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMPBATTLE_INFO>(stream);
msgName = "MSG_CG_GET_CAMPBATTLE_INFO";
Parser.Parse(MSG_CG_GET_CAMPBATTLE_INFO);
}
public object Deserialize_MSG_CG_GET_CAMPBATTLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMPBATTLE_INFO>(stream);
}

MSG_CG_GET_FORT_INFO msg_MSG_CG_GET_FORT_INFO;

public object Init_MSG_CG_GET_FORT_INFO()
{
msg_MSG_CG_GET_FORT_INFO = new MSG_CG_GET_FORT_INFO();
return msg_MSG_CG_GET_FORT_INFO;
}
public object Get_MSG_CG_GET_FORT_INFO()
{
return msg_MSG_CG_GET_FORT_INFO;
}
public object New_MSG_CG_GET_FORT_INFO()
{
return msg_MSG_CG_GET_FORT_INFO;
}
public void OnResponse_MSG_CG_GET_FORT_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_GET_FORT_INFO MSG_CG_GET_FORT_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_FORT_INFO>(stream);
msgName = "MSG_CG_GET_FORT_INFO";
Parser.Parse(MSG_CG_GET_FORT_INFO);
}
public object Deserialize_MSG_CG_GET_FORT_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_FORT_INFO>(stream);
}

MSG_CG_GET_CAMPBATTLE_RANK_LIST msg_MSG_CG_GET_CAMPBATTLE_RANK_LIST;

public object Init_MSG_CG_GET_CAMPBATTLE_RANK_LIST()
{
msg_MSG_CG_GET_CAMPBATTLE_RANK_LIST = new MSG_CG_GET_CAMPBATTLE_RANK_LIST();
return msg_MSG_CG_GET_CAMPBATTLE_RANK_LIST;
}
public object Get_MSG_CG_GET_CAMPBATTLE_RANK_LIST()
{
return msg_MSG_CG_GET_CAMPBATTLE_RANK_LIST;
}
public object New_MSG_CG_GET_CAMPBATTLE_RANK_LIST()
{
return msg_MSG_CG_GET_CAMPBATTLE_RANK_LIST;
}
public void OnResponse_MSG_CG_GET_CAMPBATTLE_RANK_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CAMPBATTLE_RANK_LIST MSG_CG_GET_CAMPBATTLE_RANK_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMPBATTLE_RANK_LIST>(stream);
msgName = "MSG_CG_GET_CAMPBATTLE_RANK_LIST";
Parser.Parse(MSG_CG_GET_CAMPBATTLE_RANK_LIST);
}
public object Deserialize_MSG_CG_GET_CAMPBATTLE_RANK_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMPBATTLE_RANK_LIST>(stream);
}

MSG_CG_CAMP_CREATE_DUNGEON msg_MSG_CG_CAMP_CREATE_DUNGEON;

public object Init_MSG_CG_CAMP_CREATE_DUNGEON()
{
msg_MSG_CG_CAMP_CREATE_DUNGEON = new MSG_CG_CAMP_CREATE_DUNGEON();
return msg_MSG_CG_CAMP_CREATE_DUNGEON;
}
public object Get_MSG_CG_CAMP_CREATE_DUNGEON()
{
return msg_MSG_CG_CAMP_CREATE_DUNGEON;
}
public object New_MSG_CG_CAMP_CREATE_DUNGEON()
{
return msg_MSG_CG_CAMP_CREATE_DUNGEON;
}
public void OnResponse_MSG_CG_CAMP_CREATE_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_CG_CAMP_CREATE_DUNGEON MSG_CG_CAMP_CREATE_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAMP_CREATE_DUNGEON>(stream);
msgName = "MSG_CG_CAMP_CREATE_DUNGEON";
Parser.Parse(MSG_CG_CAMP_CREATE_DUNGEON);
}
public object Deserialize_MSG_CG_CAMP_CREATE_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CAMP_CREATE_DUNGEON>(stream);
}

MSG_CG_OPEN_CAMP_BOX msg_MSG_CG_OPEN_CAMP_BOX;

public object Init_MSG_CG_OPEN_CAMP_BOX()
{
msg_MSG_CG_OPEN_CAMP_BOX = new MSG_CG_OPEN_CAMP_BOX();
return msg_MSG_CG_OPEN_CAMP_BOX;
}
public object Get_MSG_CG_OPEN_CAMP_BOX()
{
return msg_MSG_CG_OPEN_CAMP_BOX;
}
public object New_MSG_CG_OPEN_CAMP_BOX()
{
return msg_MSG_CG_OPEN_CAMP_BOX;
}
public void OnResponse_MSG_CG_OPEN_CAMP_BOX(MemoryStream stream,out string msgName)
{
MSG_CG_OPEN_CAMP_BOX MSG_CG_OPEN_CAMP_BOX = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_OPEN_CAMP_BOX>(stream);
msgName = "MSG_CG_OPEN_CAMP_BOX";
Parser.Parse(MSG_CG_OPEN_CAMP_BOX);
}
public object Deserialize_MSG_CG_OPEN_CAMP_BOX(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_OPEN_CAMP_BOX>(stream);
}

MSG_CG_CHECK_IN_BATTLE_RANK msg_MSG_CG_CHECK_IN_BATTLE_RANK;

public object Init_MSG_CG_CHECK_IN_BATTLE_RANK()
{
msg_MSG_CG_CHECK_IN_BATTLE_RANK = new MSG_CG_CHECK_IN_BATTLE_RANK();
return msg_MSG_CG_CHECK_IN_BATTLE_RANK;
}
public object Get_MSG_CG_CHECK_IN_BATTLE_RANK()
{
return msg_MSG_CG_CHECK_IN_BATTLE_RANK;
}
public object New_MSG_CG_CHECK_IN_BATTLE_RANK()
{
return msg_MSG_CG_CHECK_IN_BATTLE_RANK;
}
public void OnResponse_MSG_CG_CHECK_IN_BATTLE_RANK(MemoryStream stream,out string msgName)
{
MSG_CG_CHECK_IN_BATTLE_RANK MSG_CG_CHECK_IN_BATTLE_RANK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHECK_IN_BATTLE_RANK>(stream);
msgName = "MSG_CG_CHECK_IN_BATTLE_RANK";
Parser.Parse(MSG_CG_CHECK_IN_BATTLE_RANK);
}
public object Deserialize_MSG_CG_CHECK_IN_BATTLE_RANK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHECK_IN_BATTLE_RANK>(stream);
}

MSG_CG_USE_NATURE_ITEM msg_MSG_CG_USE_NATURE_ITEM;

public object Init_MSG_CG_USE_NATURE_ITEM()
{
msg_MSG_CG_USE_NATURE_ITEM = new MSG_CG_USE_NATURE_ITEM();
return msg_MSG_CG_USE_NATURE_ITEM;
}
public object Get_MSG_CG_USE_NATURE_ITEM()
{
return msg_MSG_CG_USE_NATURE_ITEM;
}
public object New_MSG_CG_USE_NATURE_ITEM()
{
return msg_MSG_CG_USE_NATURE_ITEM;
}
public void OnResponse_MSG_CG_USE_NATURE_ITEM(MemoryStream stream,out string msgName)
{
MSG_CG_USE_NATURE_ITEM MSG_CG_USE_NATURE_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USE_NATURE_ITEM>(stream);
msgName = "MSG_CG_USE_NATURE_ITEM";
Parser.Parse(MSG_CG_USE_NATURE_ITEM);
}
public object Deserialize_MSG_CG_USE_NATURE_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_USE_NATURE_ITEM>(stream);
}

MSG_CG_UPDATE_DEFENSIVE_QUEUE msg_MSG_CG_UPDATE_DEFENSIVE_QUEUE;

public object Init_MSG_CG_UPDATE_DEFENSIVE_QUEUE()
{
msg_MSG_CG_UPDATE_DEFENSIVE_QUEUE = new MSG_CG_UPDATE_DEFENSIVE_QUEUE();
return msg_MSG_CG_UPDATE_DEFENSIVE_QUEUE;
}
public object Get_MSG_CG_UPDATE_DEFENSIVE_QUEUE()
{
return msg_MSG_CG_UPDATE_DEFENSIVE_QUEUE;
}
public object New_MSG_CG_UPDATE_DEFENSIVE_QUEUE()
{
return msg_MSG_CG_UPDATE_DEFENSIVE_QUEUE;
}
public void OnResponse_MSG_CG_UPDATE_DEFENSIVE_QUEUE(MemoryStream stream,out string msgName)
{
MSG_CG_UPDATE_DEFENSIVE_QUEUE MSG_CG_UPDATE_DEFENSIVE_QUEUE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPDATE_DEFENSIVE_QUEUE>(stream);
msgName = "MSG_CG_UPDATE_DEFENSIVE_QUEUE";
Parser.Parse(MSG_CG_UPDATE_DEFENSIVE_QUEUE);
}
public object Deserialize_MSG_CG_UPDATE_DEFENSIVE_QUEUE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPDATE_DEFENSIVE_QUEUE>(stream);
}

MSG_CG_GIVEUP_FORT msg_MSG_CG_GIVEUP_FORT;

public object Init_MSG_CG_GIVEUP_FORT()
{
msg_MSG_CG_GIVEUP_FORT = new MSG_CG_GIVEUP_FORT();
return msg_MSG_CG_GIVEUP_FORT;
}
public object Get_MSG_CG_GIVEUP_FORT()
{
return msg_MSG_CG_GIVEUP_FORT;
}
public object New_MSG_CG_GIVEUP_FORT()
{
return msg_MSG_CG_GIVEUP_FORT;
}
public void OnResponse_MSG_CG_GIVEUP_FORT(MemoryStream stream,out string msgName)
{
MSG_CG_GIVEUP_FORT MSG_CG_GIVEUP_FORT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GIVEUP_FORT>(stream);
msgName = "MSG_CG_GIVEUP_FORT";
Parser.Parse(MSG_CG_GIVEUP_FORT);
}
public object Deserialize_MSG_CG_GIVEUP_FORT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GIVEUP_FORT>(stream);
}

MSG_CG_HOLD_FORT msg_MSG_CG_HOLD_FORT;

public object Init_MSG_CG_HOLD_FORT()
{
msg_MSG_CG_HOLD_FORT = new MSG_CG_HOLD_FORT();
return msg_MSG_CG_HOLD_FORT;
}
public object Get_MSG_CG_HOLD_FORT()
{
return msg_MSG_CG_HOLD_FORT;
}
public object New_MSG_CG_HOLD_FORT()
{
return msg_MSG_CG_HOLD_FORT;
}
public void OnResponse_MSG_CG_HOLD_FORT(MemoryStream stream,out string msgName)
{
MSG_CG_HOLD_FORT MSG_CG_HOLD_FORT = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HOLD_FORT>(stream);
msgName = "MSG_CG_HOLD_FORT";
Parser.Parse(MSG_CG_HOLD_FORT);
}
public object Deserialize_MSG_CG_HOLD_FORT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_HOLD_FORT>(stream);
}

MSG_CG_GET_CAMPBATTLE_ANNOUNCE msg_MSG_CG_GET_CAMPBATTLE_ANNOUNCE;

public object Init_MSG_CG_GET_CAMPBATTLE_ANNOUNCE()
{
msg_MSG_CG_GET_CAMPBATTLE_ANNOUNCE = new MSG_CG_GET_CAMPBATTLE_ANNOUNCE();
return msg_MSG_CG_GET_CAMPBATTLE_ANNOUNCE;
}
public object Get_MSG_CG_GET_CAMPBATTLE_ANNOUNCE()
{
return msg_MSG_CG_GET_CAMPBATTLE_ANNOUNCE;
}
public object New_MSG_CG_GET_CAMPBATTLE_ANNOUNCE()
{
return msg_MSG_CG_GET_CAMPBATTLE_ANNOUNCE;
}
public void OnResponse_MSG_CG_GET_CAMPBATTLE_ANNOUNCE(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CAMPBATTLE_ANNOUNCE MSG_CG_GET_CAMPBATTLE_ANNOUNCE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMPBATTLE_ANNOUNCE>(stream);
msgName = "MSG_CG_GET_CAMPBATTLE_ANNOUNCE";
Parser.Parse(MSG_CG_GET_CAMPBATTLE_ANNOUNCE);
}
public object Deserialize_MSG_CG_GET_CAMPBATTLE_ANNOUNCE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CAMPBATTLE_ANNOUNCE>(stream);
}

MSG_CG_TOWER_INFO msg_MSG_CG_TOWER_INFO;

public object Init_MSG_CG_TOWER_INFO()
{
msg_MSG_CG_TOWER_INFO = new MSG_CG_TOWER_INFO();
return msg_MSG_CG_TOWER_INFO;
}
public object Get_MSG_CG_TOWER_INFO()
{
return msg_MSG_CG_TOWER_INFO;
}
public object New_MSG_CG_TOWER_INFO()
{
return msg_MSG_CG_TOWER_INFO;
}
public void OnResponse_MSG_CG_TOWER_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_TOWER_INFO MSG_CG_TOWER_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_INFO>(stream);
msgName = "MSG_CG_TOWER_INFO";
Parser.Parse(MSG_CG_TOWER_INFO);
}
public object Deserialize_MSG_CG_TOWER_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_INFO>(stream);
}

MSG_CG_TOWER_REWARD msg_MSG_CG_TOWER_REWARD;

public object Init_MSG_CG_TOWER_REWARD()
{
msg_MSG_CG_TOWER_REWARD = new MSG_CG_TOWER_REWARD();
return msg_MSG_CG_TOWER_REWARD;
}
public object Get_MSG_CG_TOWER_REWARD()
{
return msg_MSG_CG_TOWER_REWARD;
}
public object New_MSG_CG_TOWER_REWARD()
{
return msg_MSG_CG_TOWER_REWARD;
}
public void OnResponse_MSG_CG_TOWER_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_TOWER_REWARD MSG_CG_TOWER_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_REWARD>(stream);
msgName = "MSG_CG_TOWER_REWARD";
Parser.Parse(MSG_CG_TOWER_REWARD);
}
public object Deserialize_MSG_CG_TOWER_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_REWARD>(stream);
}

MSG_CG_TOWER_EXECUTE_TASK msg_MSG_CG_TOWER_EXECUTE_TASK;

public object Init_MSG_CG_TOWER_EXECUTE_TASK()
{
msg_MSG_CG_TOWER_EXECUTE_TASK = new MSG_CG_TOWER_EXECUTE_TASK();
return msg_MSG_CG_TOWER_EXECUTE_TASK;
}
public object Get_MSG_CG_TOWER_EXECUTE_TASK()
{
return msg_MSG_CG_TOWER_EXECUTE_TASK;
}
public object New_MSG_CG_TOWER_EXECUTE_TASK()
{
return msg_MSG_CG_TOWER_EXECUTE_TASK;
}
public void OnResponse_MSG_CG_TOWER_EXECUTE_TASK(MemoryStream stream,out string msgName)
{
MSG_CG_TOWER_EXECUTE_TASK MSG_CG_TOWER_EXECUTE_TASK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_EXECUTE_TASK>(stream);
msgName = "MSG_CG_TOWER_EXECUTE_TASK";
Parser.Parse(MSG_CG_TOWER_EXECUTE_TASK);
}
public object Deserialize_MSG_CG_TOWER_EXECUTE_TASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_EXECUTE_TASK>(stream);
}

MSG_CG_TOWER_SELECT_BUFF msg_MSG_CG_TOWER_SELECT_BUFF;

public object Init_MSG_CG_TOWER_SELECT_BUFF()
{
msg_MSG_CG_TOWER_SELECT_BUFF = new MSG_CG_TOWER_SELECT_BUFF();
return msg_MSG_CG_TOWER_SELECT_BUFF;
}
public object Get_MSG_CG_TOWER_SELECT_BUFF()
{
return msg_MSG_CG_TOWER_SELECT_BUFF;
}
public object New_MSG_CG_TOWER_SELECT_BUFF()
{
return msg_MSG_CG_TOWER_SELECT_BUFF;
}
public void OnResponse_MSG_CG_TOWER_SELECT_BUFF(MemoryStream stream,out string msgName)
{
MSG_CG_TOWER_SELECT_BUFF MSG_CG_TOWER_SELECT_BUFF = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_SELECT_BUFF>(stream);
msgName = "MSG_CG_TOWER_SELECT_BUFF";
Parser.Parse(MSG_CG_TOWER_SELECT_BUFF);
}
public object Deserialize_MSG_CG_TOWER_SELECT_BUFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_SELECT_BUFF>(stream);
}

MSG_CG_TOWER_BUFF msg_MSG_CG_TOWER_BUFF;

public object Init_MSG_CG_TOWER_BUFF()
{
msg_MSG_CG_TOWER_BUFF = new MSG_CG_TOWER_BUFF();
return msg_MSG_CG_TOWER_BUFF;
}
public object Get_MSG_CG_TOWER_BUFF()
{
return msg_MSG_CG_TOWER_BUFF;
}
public object New_MSG_CG_TOWER_BUFF()
{
return msg_MSG_CG_TOWER_BUFF;
}
public void OnResponse_MSG_CG_TOWER_BUFF(MemoryStream stream,out string msgName)
{
MSG_CG_TOWER_BUFF MSG_CG_TOWER_BUFF = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_BUFF>(stream);
msgName = "MSG_CG_TOWER_BUFF";
Parser.Parse(MSG_CG_TOWER_BUFF);
}
public object Deserialize_MSG_CG_TOWER_BUFF(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_BUFF>(stream);
}

MSG_CG_UPDATE_TOWER_HERO_POS msg_MSG_CG_UPDATE_TOWER_HERO_POS;

public object Init_MSG_CG_UPDATE_TOWER_HERO_POS()
{
msg_MSG_CG_UPDATE_TOWER_HERO_POS = new MSG_CG_UPDATE_TOWER_HERO_POS();
return msg_MSG_CG_UPDATE_TOWER_HERO_POS;
}
public object Get_MSG_CG_UPDATE_TOWER_HERO_POS()
{
return msg_MSG_CG_UPDATE_TOWER_HERO_POS;
}
public object New_MSG_CG_UPDATE_TOWER_HERO_POS()
{
return msg_MSG_CG_UPDATE_TOWER_HERO_POS;
}
public void OnResponse_MSG_CG_UPDATE_TOWER_HERO_POS(MemoryStream stream,out string msgName)
{
MSG_CG_UPDATE_TOWER_HERO_POS MSG_CG_UPDATE_TOWER_HERO_POS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPDATE_TOWER_HERO_POS>(stream);
msgName = "MSG_CG_UPDATE_TOWER_HERO_POS";
Parser.Parse(MSG_CG_UPDATE_TOWER_HERO_POS);
}
public object Deserialize_MSG_CG_UPDATE_TOWER_HERO_POS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_UPDATE_TOWER_HERO_POS>(stream);
}

MSG_CG_TOWER_HERO_REVIVE msg_MSG_CG_TOWER_HERO_REVIVE;

public object Init_MSG_CG_TOWER_HERO_REVIVE()
{
msg_MSG_CG_TOWER_HERO_REVIVE = new MSG_CG_TOWER_HERO_REVIVE();
return msg_MSG_CG_TOWER_HERO_REVIVE;
}
public object Get_MSG_CG_TOWER_HERO_REVIVE()
{
return msg_MSG_CG_TOWER_HERO_REVIVE;
}
public object New_MSG_CG_TOWER_HERO_REVIVE()
{
return msg_MSG_CG_TOWER_HERO_REVIVE;
}
public void OnResponse_MSG_CG_TOWER_HERO_REVIVE(MemoryStream stream,out string msgName)
{
MSG_CG_TOWER_HERO_REVIVE MSG_CG_TOWER_HERO_REVIVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_HERO_REVIVE>(stream);
msgName = "MSG_CG_TOWER_HERO_REVIVE";
Parser.Parse(MSG_CG_TOWER_HERO_REVIVE);
}
public object Deserialize_MSG_CG_TOWER_HERO_REVIVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_HERO_REVIVE>(stream);
}

MSG_CG_TOWER_SHOP_ITEM msg_MSG_CG_TOWER_SHOP_ITEM;

public object Init_MSG_CG_TOWER_SHOP_ITEM()
{
msg_MSG_CG_TOWER_SHOP_ITEM = new MSG_CG_TOWER_SHOP_ITEM();
return msg_MSG_CG_TOWER_SHOP_ITEM;
}
public object Get_MSG_CG_TOWER_SHOP_ITEM()
{
return msg_MSG_CG_TOWER_SHOP_ITEM;
}
public object New_MSG_CG_TOWER_SHOP_ITEM()
{
return msg_MSG_CG_TOWER_SHOP_ITEM;
}
public void OnResponse_MSG_CG_TOWER_SHOP_ITEM(MemoryStream stream,out string msgName)
{
MSG_CG_TOWER_SHOP_ITEM MSG_CG_TOWER_SHOP_ITEM = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_SHOP_ITEM>(stream);
msgName = "MSG_CG_TOWER_SHOP_ITEM";
Parser.Parse(MSG_CG_TOWER_SHOP_ITEM);
}
public object Deserialize_MSG_CG_TOWER_SHOP_ITEM(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TOWER_SHOP_ITEM>(stream);
}

MSG_CG_GET_RANK_LIST_BY_TYPE msg_MSG_CG_GET_RANK_LIST_BY_TYPE;

public object Init_MSG_CG_GET_RANK_LIST_BY_TYPE()
{
msg_MSG_CG_GET_RANK_LIST_BY_TYPE = new MSG_CG_GET_RANK_LIST_BY_TYPE();
return msg_MSG_CG_GET_RANK_LIST_BY_TYPE;
}
public object Get_MSG_CG_GET_RANK_LIST_BY_TYPE()
{
return msg_MSG_CG_GET_RANK_LIST_BY_TYPE;
}
public object New_MSG_CG_GET_RANK_LIST_BY_TYPE()
{
return msg_MSG_CG_GET_RANK_LIST_BY_TYPE;
}
public void OnResponse_MSG_CG_GET_RANK_LIST_BY_TYPE(MemoryStream stream,out string msgName)
{
MSG_CG_GET_RANK_LIST_BY_TYPE MSG_CG_GET_RANK_LIST_BY_TYPE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANK_LIST_BY_TYPE>(stream);
msgName = "MSG_CG_GET_RANK_LIST_BY_TYPE";
Parser.Parse(MSG_CG_GET_RANK_LIST_BY_TYPE);
}
public object Deserialize_MSG_CG_GET_RANK_LIST_BY_TYPE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANK_LIST_BY_TYPE>(stream);
}

MSG_CG_RANK_REWARD_LIST msg_MSG_CG_RANK_REWARD_LIST;

public object Init_MSG_CG_RANK_REWARD_LIST()
{
msg_MSG_CG_RANK_REWARD_LIST = new MSG_CG_RANK_REWARD_LIST();
return msg_MSG_CG_RANK_REWARD_LIST;
}
public object Get_MSG_CG_RANK_REWARD_LIST()
{
return msg_MSG_CG_RANK_REWARD_LIST;
}
public object New_MSG_CG_RANK_REWARD_LIST()
{
return msg_MSG_CG_RANK_REWARD_LIST;
}
public void OnResponse_MSG_CG_RANK_REWARD_LIST(MemoryStream stream,out string msgName)
{
MSG_CG_RANK_REWARD_LIST MSG_CG_RANK_REWARD_LIST = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RANK_REWARD_LIST>(stream);
msgName = "MSG_CG_RANK_REWARD_LIST";
Parser.Parse(MSG_CG_RANK_REWARD_LIST);
}
public object Deserialize_MSG_CG_RANK_REWARD_LIST(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RANK_REWARD_LIST>(stream);
}

MSG_CG_GET_RANK_REWARD msg_MSG_CG_GET_RANK_REWARD;

public object Init_MSG_CG_GET_RANK_REWARD()
{
msg_MSG_CG_GET_RANK_REWARD = new MSG_CG_GET_RANK_REWARD();
return msg_MSG_CG_GET_RANK_REWARD;
}
public object Get_MSG_CG_GET_RANK_REWARD()
{
return msg_MSG_CG_GET_RANK_REWARD;
}
public object New_MSG_CG_GET_RANK_REWARD()
{
return msg_MSG_CG_GET_RANK_REWARD;
}
public void OnResponse_MSG_CG_GET_RANK_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_RANK_REWARD MSG_CG_GET_RANK_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANK_REWARD>(stream);
msgName = "MSG_CG_GET_RANK_REWARD";
Parser.Parse(MSG_CG_GET_RANK_REWARD);
}
public object Deserialize_MSG_CG_GET_RANK_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_RANK_REWARD>(stream);
}

MSG_CG_TRANSFER_ENTER_MAP msg_MSG_CG_TRANSFER_ENTER_MAP;

public object Init_MSG_CG_TRANSFER_ENTER_MAP()
{
msg_MSG_CG_TRANSFER_ENTER_MAP = new MSG_CG_TRANSFER_ENTER_MAP();
return msg_MSG_CG_TRANSFER_ENTER_MAP;
}
public object Get_MSG_CG_TRANSFER_ENTER_MAP()
{
return msg_MSG_CG_TRANSFER_ENTER_MAP;
}
public object New_MSG_CG_TRANSFER_ENTER_MAP()
{
return msg_MSG_CG_TRANSFER_ENTER_MAP;
}
public void OnResponse_MSG_CG_TRANSFER_ENTER_MAP(MemoryStream stream,out string msgName)
{
MSG_CG_TRANSFER_ENTER_MAP MSG_CG_TRANSFER_ENTER_MAP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TRANSFER_ENTER_MAP>(stream);
msgName = "MSG_CG_TRANSFER_ENTER_MAP";
Parser.Parse(MSG_CG_TRANSFER_ENTER_MAP);
}
public object Deserialize_MSG_CG_TRANSFER_ENTER_MAP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TRANSFER_ENTER_MAP>(stream);
}

MSG_CG_ONHOOK_INFO msg_MSG_CG_ONHOOK_INFO;

public object Init_MSG_CG_ONHOOK_INFO()
{
msg_MSG_CG_ONHOOK_INFO = new MSG_CG_ONHOOK_INFO();
return msg_MSG_CG_ONHOOK_INFO;
}
public object Get_MSG_CG_ONHOOK_INFO()
{
return msg_MSG_CG_ONHOOK_INFO;
}
public object New_MSG_CG_ONHOOK_INFO()
{
return msg_MSG_CG_ONHOOK_INFO;
}
public void OnResponse_MSG_CG_ONHOOK_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_ONHOOK_INFO MSG_CG_ONHOOK_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONHOOK_INFO>(stream);
msgName = "MSG_CG_ONHOOK_INFO";
Parser.Parse(MSG_CG_ONHOOK_INFO);
}
public object Deserialize_MSG_CG_ONHOOK_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONHOOK_INFO>(stream);
}

MSG_CG_ONHOOK_GET_REWARD msg_MSG_CG_ONHOOK_GET_REWARD;

public object Init_MSG_CG_ONHOOK_GET_REWARD()
{
msg_MSG_CG_ONHOOK_GET_REWARD = new MSG_CG_ONHOOK_GET_REWARD();
return msg_MSG_CG_ONHOOK_GET_REWARD;
}
public object Get_MSG_CG_ONHOOK_GET_REWARD()
{
return msg_MSG_CG_ONHOOK_GET_REWARD;
}
public object New_MSG_CG_ONHOOK_GET_REWARD()
{
return msg_MSG_CG_ONHOOK_GET_REWARD;
}
public void OnResponse_MSG_CG_ONHOOK_GET_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_ONHOOK_GET_REWARD MSG_CG_ONHOOK_GET_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONHOOK_GET_REWARD>(stream);
msgName = "MSG_CG_ONHOOK_GET_REWARD";
Parser.Parse(MSG_CG_ONHOOK_GET_REWARD);
}
public object Deserialize_MSG_CG_ONHOOK_GET_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONHOOK_GET_REWARD>(stream);
}

MSG_CG_PUSHFIGURE_FINISHTASK msg_MSG_CG_PUSHFIGURE_FINISHTASK;

public object Init_MSG_CG_PUSHFIGURE_FINISHTASK()
{
msg_MSG_CG_PUSHFIGURE_FINISHTASK = new MSG_CG_PUSHFIGURE_FINISHTASK();
return msg_MSG_CG_PUSHFIGURE_FINISHTASK;
}
public object Get_MSG_CG_PUSHFIGURE_FINISHTASK()
{
return msg_MSG_CG_PUSHFIGURE_FINISHTASK;
}
public object New_MSG_CG_PUSHFIGURE_FINISHTASK()
{
return msg_MSG_CG_PUSHFIGURE_FINISHTASK;
}
public void OnResponse_MSG_CG_PUSHFIGURE_FINISHTASK(MemoryStream stream,out string msgName)
{
MSG_CG_PUSHFIGURE_FINISHTASK MSG_CG_PUSHFIGURE_FINISHTASK = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_PUSHFIGURE_FINISHTASK>(stream);
msgName = "MSG_CG_PUSHFIGURE_FINISHTASK";
Parser.Parse(MSG_CG_PUSHFIGURE_FINISHTASK);
}
public object Deserialize_MSG_CG_PUSHFIGURE_FINISHTASK(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_PUSHFIGURE_FINISHTASK>(stream);
}

MSG_CG_OPEN_RESONANCE_GRID msg_MSG_CG_OPEN_RESONANCE_GRID;

public object Init_MSG_CG_OPEN_RESONANCE_GRID()
{
msg_MSG_CG_OPEN_RESONANCE_GRID = new MSG_CG_OPEN_RESONANCE_GRID();
return msg_MSG_CG_OPEN_RESONANCE_GRID;
}
public object Get_MSG_CG_OPEN_RESONANCE_GRID()
{
return msg_MSG_CG_OPEN_RESONANCE_GRID;
}
public object New_MSG_CG_OPEN_RESONANCE_GRID()
{
return msg_MSG_CG_OPEN_RESONANCE_GRID;
}
public void OnResponse_MSG_CG_OPEN_RESONANCE_GRID(MemoryStream stream,out string msgName)
{
MSG_CG_OPEN_RESONANCE_GRID MSG_CG_OPEN_RESONANCE_GRID = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_OPEN_RESONANCE_GRID>(stream);
msgName = "MSG_CG_OPEN_RESONANCE_GRID";
Parser.Parse(MSG_CG_OPEN_RESONANCE_GRID);
}
public object Deserialize_MSG_CG_OPEN_RESONANCE_GRID(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_OPEN_RESONANCE_GRID>(stream);
}

MSG_CG_ADD_RESONANCE msg_MSG_CG_ADD_RESONANCE;

public object Init_MSG_CG_ADD_RESONANCE()
{
msg_MSG_CG_ADD_RESONANCE = new MSG_CG_ADD_RESONANCE();
return msg_MSG_CG_ADD_RESONANCE;
}
public object Get_MSG_CG_ADD_RESONANCE()
{
return msg_MSG_CG_ADD_RESONANCE;
}
public object New_MSG_CG_ADD_RESONANCE()
{
return msg_MSG_CG_ADD_RESONANCE;
}
public void OnResponse_MSG_CG_ADD_RESONANCE(MemoryStream stream,out string msgName)
{
MSG_CG_ADD_RESONANCE MSG_CG_ADD_RESONANCE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ADD_RESONANCE>(stream);
msgName = "MSG_CG_ADD_RESONANCE";
Parser.Parse(MSG_CG_ADD_RESONANCE);
}
public object Deserialize_MSG_CG_ADD_RESONANCE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ADD_RESONANCE>(stream);
}

MSG_CG_SUB_RESONANCE msg_MSG_CG_SUB_RESONANCE;

public object Init_MSG_CG_SUB_RESONANCE()
{
msg_MSG_CG_SUB_RESONANCE = new MSG_CG_SUB_RESONANCE();
return msg_MSG_CG_SUB_RESONANCE;
}
public object Get_MSG_CG_SUB_RESONANCE()
{
return msg_MSG_CG_SUB_RESONANCE;
}
public object New_MSG_CG_SUB_RESONANCE()
{
return msg_MSG_CG_SUB_RESONANCE;
}
public void OnResponse_MSG_CG_SUB_RESONANCE(MemoryStream stream,out string msgName)
{
MSG_CG_SUB_RESONANCE MSG_CG_SUB_RESONANCE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SUB_RESONANCE>(stream);
msgName = "MSG_CG_SUB_RESONANCE";
Parser.Parse(MSG_CG_SUB_RESONANCE);
}
public object Deserialize_MSG_CG_SUB_RESONANCE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SUB_RESONANCE>(stream);
}

MSG_CG_RESONANCE_LEVEL_UP msg_MSG_CG_RESONANCE_LEVEL_UP;

public object Init_MSG_CG_RESONANCE_LEVEL_UP()
{
msg_MSG_CG_RESONANCE_LEVEL_UP = new MSG_CG_RESONANCE_LEVEL_UP();
return msg_MSG_CG_RESONANCE_LEVEL_UP;
}
public object Get_MSG_CG_RESONANCE_LEVEL_UP()
{
return msg_MSG_CG_RESONANCE_LEVEL_UP;
}
public object New_MSG_CG_RESONANCE_LEVEL_UP()
{
return msg_MSG_CG_RESONANCE_LEVEL_UP;
}
public void OnResponse_MSG_CG_RESONANCE_LEVEL_UP(MemoryStream stream,out string msgName)
{
MSG_CG_RESONANCE_LEVEL_UP MSG_CG_RESONANCE_LEVEL_UP = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RESONANCE_LEVEL_UP>(stream);
msgName = "MSG_CG_RESONANCE_LEVEL_UP";
Parser.Parse(MSG_CG_RESONANCE_LEVEL_UP);
}
public object Deserialize_MSG_CG_RESONANCE_LEVEL_UP(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_RESONANCE_LEVEL_UP>(stream);
}

MSG_CG_GIFT_CODE_REWARD msg_MSG_CG_GIFT_CODE_REWARD;

public object Init_MSG_CG_GIFT_CODE_REWARD()
{
msg_MSG_CG_GIFT_CODE_REWARD = new MSG_CG_GIFT_CODE_REWARD();
return msg_MSG_CG_GIFT_CODE_REWARD;
}
public object Get_MSG_CG_GIFT_CODE_REWARD()
{
return msg_MSG_CG_GIFT_CODE_REWARD;
}
public object New_MSG_CG_GIFT_CODE_REWARD()
{
return msg_MSG_CG_GIFT_CODE_REWARD;
}
public void OnResponse_MSG_CG_GIFT_CODE_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GIFT_CODE_REWARD MSG_CG_GIFT_CODE_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GIFT_CODE_REWARD>(stream);
msgName = "MSG_CG_GIFT_CODE_REWARD";
Parser.Parse(MSG_CG_GIFT_CODE_REWARD);
}
public object Deserialize_MSG_CG_GIFT_CODE_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GIFT_CODE_REWARD>(stream);
}

MSG_CG_CHECK_CODE_UNIQUE msg_MSG_CG_CHECK_CODE_UNIQUE;

public object Init_MSG_CG_CHECK_CODE_UNIQUE()
{
msg_MSG_CG_CHECK_CODE_UNIQUE = new MSG_CG_CHECK_CODE_UNIQUE();
return msg_MSG_CG_CHECK_CODE_UNIQUE;
}
public object Get_MSG_CG_CHECK_CODE_UNIQUE()
{
return msg_MSG_CG_CHECK_CODE_UNIQUE;
}
public object New_MSG_CG_CHECK_CODE_UNIQUE()
{
return msg_MSG_CG_CHECK_CODE_UNIQUE;
}
public void OnResponse_MSG_CG_CHECK_CODE_UNIQUE(MemoryStream stream,out string msgName)
{
MSG_CG_CHECK_CODE_UNIQUE MSG_CG_CHECK_CODE_UNIQUE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHECK_CODE_UNIQUE>(stream);
msgName = "MSG_CG_CHECK_CODE_UNIQUE";
Parser.Parse(MSG_CG_CHECK_CODE_UNIQUE);
}
public object Deserialize_MSG_CG_CHECK_CODE_UNIQUE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CHECK_CODE_UNIQUE>(stream);
}

MSG_CG_BROTHERS_INVITE msg_MSG_CG_BROTHERS_INVITE;

public object Init_MSG_CG_BROTHERS_INVITE()
{
msg_MSG_CG_BROTHERS_INVITE = new MSG_CG_BROTHERS_INVITE();
return msg_MSG_CG_BROTHERS_INVITE;
}
public object Get_MSG_CG_BROTHERS_INVITE()
{
return msg_MSG_CG_BROTHERS_INVITE;
}
public object New_MSG_CG_BROTHERS_INVITE()
{
return msg_MSG_CG_BROTHERS_INVITE;
}
public void OnResponse_MSG_CG_BROTHERS_INVITE(MemoryStream stream,out string msgName)
{
MSG_CG_BROTHERS_INVITE MSG_CG_BROTHERS_INVITE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BROTHERS_INVITE>(stream);
msgName = "MSG_CG_BROTHERS_INVITE";
Parser.Parse(MSG_CG_BROTHERS_INVITE);
}
public object Deserialize_MSG_CG_BROTHERS_INVITE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BROTHERS_INVITE>(stream);
}

MSG_CG_BROTHERS_RESPONSE msg_MSG_CG_BROTHERS_RESPONSE;

public object Init_MSG_CG_BROTHERS_RESPONSE()
{
msg_MSG_CG_BROTHERS_RESPONSE = new MSG_CG_BROTHERS_RESPONSE();
return msg_MSG_CG_BROTHERS_RESPONSE;
}
public object Get_MSG_CG_BROTHERS_RESPONSE()
{
return msg_MSG_CG_BROTHERS_RESPONSE;
}
public object New_MSG_CG_BROTHERS_RESPONSE()
{
return msg_MSG_CG_BROTHERS_RESPONSE;
}
public void OnResponse_MSG_CG_BROTHERS_RESPONSE(MemoryStream stream,out string msgName)
{
MSG_CG_BROTHERS_RESPONSE MSG_CG_BROTHERS_RESPONSE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BROTHERS_RESPONSE>(stream);
msgName = "MSG_CG_BROTHERS_RESPONSE";
Parser.Parse(MSG_CG_BROTHERS_RESPONSE);
}
public object Deserialize_MSG_CG_BROTHERS_RESPONSE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BROTHERS_RESPONSE>(stream);
}

MSG_CG_BROTHERS_REMOVE msg_MSG_CG_BROTHERS_REMOVE;

public object Init_MSG_CG_BROTHERS_REMOVE()
{
msg_MSG_CG_BROTHERS_REMOVE = new MSG_CG_BROTHERS_REMOVE();
return msg_MSG_CG_BROTHERS_REMOVE;
}
public object Get_MSG_CG_BROTHERS_REMOVE()
{
return msg_MSG_CG_BROTHERS_REMOVE;
}
public object New_MSG_CG_BROTHERS_REMOVE()
{
return msg_MSG_CG_BROTHERS_REMOVE;
}
public void OnResponse_MSG_CG_BROTHERS_REMOVE(MemoryStream stream,out string msgName)
{
MSG_CG_BROTHERS_REMOVE MSG_CG_BROTHERS_REMOVE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BROTHERS_REMOVE>(stream);
msgName = "MSG_CG_BROTHERS_REMOVE";
Parser.Parse(MSG_CG_BROTHERS_REMOVE);
}
public object Deserialize_MSG_CG_BROTHERS_REMOVE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_BROTHERS_REMOVE>(stream);
}

MSG_CG_FRIEND_RESPONSE msg_MSG_CG_FRIEND_RESPONSE;

public object Init_MSG_CG_FRIEND_RESPONSE()
{
msg_MSG_CG_FRIEND_RESPONSE = new MSG_CG_FRIEND_RESPONSE();
return msg_MSG_CG_FRIEND_RESPONSE;
}
public object Get_MSG_CG_FRIEND_RESPONSE()
{
return msg_MSG_CG_FRIEND_RESPONSE;
}
public object New_MSG_CG_FRIEND_RESPONSE()
{
return msg_MSG_CG_FRIEND_RESPONSE;
}
public void OnResponse_MSG_CG_FRIEND_RESPONSE(MemoryStream stream,out string msgName)
{
MSG_CG_FRIEND_RESPONSE MSG_CG_FRIEND_RESPONSE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_RESPONSE>(stream);
msgName = "MSG_CG_FRIEND_RESPONSE";
Parser.Parse(MSG_CG_FRIEND_RESPONSE);
}
public object Deserialize_MSG_CG_FRIEND_RESPONSE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_FRIEND_RESPONSE>(stream);
}

MSG_CG_ONEKEY_IGNORE_INVITER msg_MSG_CG_ONEKEY_IGNORE_INVITER;

public object Init_MSG_CG_ONEKEY_IGNORE_INVITER()
{
msg_MSG_CG_ONEKEY_IGNORE_INVITER = new MSG_CG_ONEKEY_IGNORE_INVITER();
return msg_MSG_CG_ONEKEY_IGNORE_INVITER;
}
public object Get_MSG_CG_ONEKEY_IGNORE_INVITER()
{
return msg_MSG_CG_ONEKEY_IGNORE_INVITER;
}
public object New_MSG_CG_ONEKEY_IGNORE_INVITER()
{
return msg_MSG_CG_ONEKEY_IGNORE_INVITER;
}
public void OnResponse_MSG_CG_ONEKEY_IGNORE_INVITER(MemoryStream stream,out string msgName)
{
MSG_CG_ONEKEY_IGNORE_INVITER MSG_CG_ONEKEY_IGNORE_INVITER = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONEKEY_IGNORE_INVITER>(stream);
msgName = "MSG_CG_ONEKEY_IGNORE_INVITER";
Parser.Parse(MSG_CG_ONEKEY_IGNORE_INVITER);
}
public object Deserialize_MSG_CG_ONEKEY_IGNORE_INVITER(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_ONEKEY_IGNORE_INVITER>(stream);
}

MSG_CG_SHOVEL_GAME_REWARDS msg_MSG_CG_SHOVEL_GAME_REWARDS;

public object Init_MSG_CG_SHOVEL_GAME_REWARDS()
{
msg_MSG_CG_SHOVEL_GAME_REWARDS = new MSG_CG_SHOVEL_GAME_REWARDS();
return msg_MSG_CG_SHOVEL_GAME_REWARDS;
}
public object Get_MSG_CG_SHOVEL_GAME_REWARDS()
{
return msg_MSG_CG_SHOVEL_GAME_REWARDS;
}
public object New_MSG_CG_SHOVEL_GAME_REWARDS()
{
return msg_MSG_CG_SHOVEL_GAME_REWARDS;
}
public void OnResponse_MSG_CG_SHOVEL_GAME_REWARDS(MemoryStream stream,out string msgName)
{
MSG_CG_SHOVEL_GAME_REWARDS MSG_CG_SHOVEL_GAME_REWARDS = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOVEL_GAME_REWARDS>(stream);
msgName = "MSG_CG_SHOVEL_GAME_REWARDS";
Parser.Parse(MSG_CG_SHOVEL_GAME_REWARDS);
}
public object Deserialize_MSG_CG_SHOVEL_GAME_REWARDS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOVEL_GAME_REWARDS>(stream);
}

MSG_CG_SHOVEL_GAME_START msg_MSG_CG_SHOVEL_GAME_START;

public object Init_MSG_CG_SHOVEL_GAME_START()
{
msg_MSG_CG_SHOVEL_GAME_START = new MSG_CG_SHOVEL_GAME_START();
return msg_MSG_CG_SHOVEL_GAME_START;
}
public object Get_MSG_CG_SHOVEL_GAME_START()
{
return msg_MSG_CG_SHOVEL_GAME_START;
}
public object New_MSG_CG_SHOVEL_GAME_START()
{
return msg_MSG_CG_SHOVEL_GAME_START;
}
public void OnResponse_MSG_CG_SHOVEL_GAME_START(MemoryStream stream,out string msgName)
{
MSG_CG_SHOVEL_GAME_START MSG_CG_SHOVEL_GAME_START = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOVEL_GAME_START>(stream);
msgName = "MSG_CG_SHOVEL_GAME_START";
Parser.Parse(MSG_CG_SHOVEL_GAME_START);
}
public object Deserialize_MSG_CG_SHOVEL_GAME_START(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_SHOVEL_GAME_START>(stream);
}

MSG_CG_LIGHT_TREASURE_PUZZLE msg_MSG_CG_LIGHT_TREASURE_PUZZLE;

public object Init_MSG_CG_LIGHT_TREASURE_PUZZLE()
{
msg_MSG_CG_LIGHT_TREASURE_PUZZLE = new MSG_CG_LIGHT_TREASURE_PUZZLE();
return msg_MSG_CG_LIGHT_TREASURE_PUZZLE;
}
public object Get_MSG_CG_LIGHT_TREASURE_PUZZLE()
{
return msg_MSG_CG_LIGHT_TREASURE_PUZZLE;
}
public object New_MSG_CG_LIGHT_TREASURE_PUZZLE()
{
return msg_MSG_CG_LIGHT_TREASURE_PUZZLE;
}
public void OnResponse_MSG_CG_LIGHT_TREASURE_PUZZLE(MemoryStream stream,out string msgName)
{
MSG_CG_LIGHT_TREASURE_PUZZLE MSG_CG_LIGHT_TREASURE_PUZZLE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LIGHT_TREASURE_PUZZLE>(stream);
msgName = "MSG_CG_LIGHT_TREASURE_PUZZLE";
Parser.Parse(MSG_CG_LIGHT_TREASURE_PUZZLE);
}
public object Deserialize_MSG_CG_LIGHT_TREASURE_PUZZLE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LIGHT_TREASURE_PUZZLE>(stream);
}

MSG_CG_TREASURE_FLY_START msg_MSG_CG_TREASURE_FLY_START;

public object Init_MSG_CG_TREASURE_FLY_START()
{
msg_MSG_CG_TREASURE_FLY_START = new MSG_CG_TREASURE_FLY_START();
return msg_MSG_CG_TREASURE_FLY_START;
}
public object Get_MSG_CG_TREASURE_FLY_START()
{
return msg_MSG_CG_TREASURE_FLY_START;
}
public object New_MSG_CG_TREASURE_FLY_START()
{
return msg_MSG_CG_TREASURE_FLY_START;
}
public void OnResponse_MSG_CG_TREASURE_FLY_START(MemoryStream stream,out string msgName)
{
MSG_CG_TREASURE_FLY_START MSG_CG_TREASURE_FLY_START = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TREASURE_FLY_START>(stream);
msgName = "MSG_CG_TREASURE_FLY_START";
Parser.Parse(MSG_CG_TREASURE_FLY_START);
}
public object Deserialize_MSG_CG_TREASURE_FLY_START(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TREASURE_FLY_START>(stream);
}

MSG_CG_TREASURE_FLY_DONE msg_MSG_CG_TREASURE_FLY_DONE;

public object Init_MSG_CG_TREASURE_FLY_DONE()
{
msg_MSG_CG_TREASURE_FLY_DONE = new MSG_CG_TREASURE_FLY_DONE();
return msg_MSG_CG_TREASURE_FLY_DONE;
}
public object Get_MSG_CG_TREASURE_FLY_DONE()
{
return msg_MSG_CG_TREASURE_FLY_DONE;
}
public object New_MSG_CG_TREASURE_FLY_DONE()
{
return msg_MSG_CG_TREASURE_FLY_DONE;
}
public void OnResponse_MSG_CG_TREASURE_FLY_DONE(MemoryStream stream,out string msgName)
{
MSG_CG_TREASURE_FLY_DONE MSG_CG_TREASURE_FLY_DONE = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TREASURE_FLY_DONE>(stream);
msgName = "MSG_CG_TREASURE_FLY_DONE";
Parser.Parse(MSG_CG_TREASURE_FLY_DONE);
}
public object Deserialize_MSG_CG_TREASURE_FLY_DONE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_TREASURE_FLY_DONE>(stream);
}

MSG_CG_LOOK_PUZZLE_INFO msg_MSG_CG_LOOK_PUZZLE_INFO;

public object Init_MSG_CG_LOOK_PUZZLE_INFO()
{
msg_MSG_CG_LOOK_PUZZLE_INFO = new MSG_CG_LOOK_PUZZLE_INFO();
return msg_MSG_CG_LOOK_PUZZLE_INFO;
}
public object Get_MSG_CG_LOOK_PUZZLE_INFO()
{
return msg_MSG_CG_LOOK_PUZZLE_INFO;
}
public object New_MSG_CG_LOOK_PUZZLE_INFO()
{
return msg_MSG_CG_LOOK_PUZZLE_INFO;
}
public void OnResponse_MSG_CG_LOOK_PUZZLE_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_LOOK_PUZZLE_INFO MSG_CG_LOOK_PUZZLE_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LOOK_PUZZLE_INFO>(stream);
msgName = "MSG_CG_LOOK_PUZZLE_INFO";
Parser.Parse(MSG_CG_LOOK_PUZZLE_INFO);
}
public object Deserialize_MSG_CG_LOOK_PUZZLE_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_LOOK_PUZZLE_INFO>(stream);
}

MSG_CG_CONTRIBUTION_INFO msg_MSG_CG_CONTRIBUTION_INFO;

public object Init_MSG_CG_CONTRIBUTION_INFO()
{
msg_MSG_CG_CONTRIBUTION_INFO = new MSG_CG_CONTRIBUTION_INFO();
return msg_MSG_CG_CONTRIBUTION_INFO;
}
public object Get_MSG_CG_CONTRIBUTION_INFO()
{
return msg_MSG_CG_CONTRIBUTION_INFO;
}
public object New_MSG_CG_CONTRIBUTION_INFO()
{
return msg_MSG_CG_CONTRIBUTION_INFO;
}
public void OnResponse_MSG_CG_CONTRIBUTION_INFO(MemoryStream stream,out string msgName)
{
MSG_CG_CONTRIBUTION_INFO MSG_CG_CONTRIBUTION_INFO = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CONTRIBUTION_INFO>(stream);
msgName = "MSG_CG_CONTRIBUTION_INFO";
Parser.Parse(MSG_CG_CONTRIBUTION_INFO);
}
public object Deserialize_MSG_CG_CONTRIBUTION_INFO(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_CONTRIBUTION_INFO>(stream);
}

MSG_CG_GET_CONTRIBUTION_REWARD msg_MSG_CG_GET_CONTRIBUTION_REWARD;

public object Init_MSG_CG_GET_CONTRIBUTION_REWARD()
{
msg_MSG_CG_GET_CONTRIBUTION_REWARD = new MSG_CG_GET_CONTRIBUTION_REWARD();
return msg_MSG_CG_GET_CONTRIBUTION_REWARD;
}
public object Get_MSG_CG_GET_CONTRIBUTION_REWARD()
{
return msg_MSG_CG_GET_CONTRIBUTION_REWARD;
}
public object New_MSG_CG_GET_CONTRIBUTION_REWARD()
{
return msg_MSG_CG_GET_CONTRIBUTION_REWARD;
}
public void OnResponse_MSG_CG_GET_CONTRIBUTION_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_CONTRIBUTION_REWARD MSG_CG_GET_CONTRIBUTION_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CONTRIBUTION_REWARD>(stream);
msgName = "MSG_CG_GET_CONTRIBUTION_REWARD";
Parser.Parse(MSG_CG_GET_CONTRIBUTION_REWARD);
}
public object Deserialize_MSG_CG_GET_CONTRIBUTION_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_CONTRIBUTION_REWARD>(stream);
}

MSG_CG_GET_THEMEPASS_REWARD msg_MSG_CG_GET_THEMEPASS_REWARD;

public object Init_MSG_CG_GET_THEMEPASS_REWARD()
{
msg_MSG_CG_GET_THEMEPASS_REWARD = new MSG_CG_GET_THEMEPASS_REWARD();
return msg_MSG_CG_GET_THEMEPASS_REWARD;
}
public object Get_MSG_CG_GET_THEMEPASS_REWARD()
{
return msg_MSG_CG_GET_THEMEPASS_REWARD;
}
public object New_MSG_CG_GET_THEMEPASS_REWARD()
{
return msg_MSG_CG_GET_THEMEPASS_REWARD;
}
public void OnResponse_MSG_CG_GET_THEMEPASS_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_THEMEPASS_REWARD MSG_CG_GET_THEMEPASS_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_THEMEPASS_REWARD>(stream);
msgName = "MSG_CG_GET_THEMEPASS_REWARD";
Parser.Parse(MSG_CG_GET_THEMEPASS_REWARD);
}
public object Deserialize_MSG_CG_GET_THEMEPASS_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_THEMEPASS_REWARD>(stream);
}

MSG_CG_THEMEBOSS_DUNGEON msg_MSG_CG_THEMEBOSS_DUNGEON;

public object Init_MSG_CG_THEMEBOSS_DUNGEON()
{
msg_MSG_CG_THEMEBOSS_DUNGEON = new MSG_CG_THEMEBOSS_DUNGEON();
return msg_MSG_CG_THEMEBOSS_DUNGEON;
}
public object Get_MSG_CG_THEMEBOSS_DUNGEON()
{
return msg_MSG_CG_THEMEBOSS_DUNGEON;
}
public object New_MSG_CG_THEMEBOSS_DUNGEON()
{
return msg_MSG_CG_THEMEBOSS_DUNGEON;
}
public void OnResponse_MSG_CG_THEMEBOSS_DUNGEON(MemoryStream stream,out string msgName)
{
MSG_CG_THEMEBOSS_DUNGEON MSG_CG_THEMEBOSS_DUNGEON = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_THEMEBOSS_DUNGEON>(stream);
msgName = "MSG_CG_THEMEBOSS_DUNGEON";
Parser.Parse(MSG_CG_THEMEBOSS_DUNGEON);
}
public object Deserialize_MSG_CG_THEMEBOSS_DUNGEON(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_THEMEBOSS_DUNGEON>(stream);
}

MSG_CG_GET_THEMEBOSS_REWARD msg_MSG_CG_GET_THEMEBOSS_REWARD;

public object Init_MSG_CG_GET_THEMEBOSS_REWARD()
{
msg_MSG_CG_GET_THEMEBOSS_REWARD = new MSG_CG_GET_THEMEBOSS_REWARD();
return msg_MSG_CG_GET_THEMEBOSS_REWARD;
}
public object Get_MSG_CG_GET_THEMEBOSS_REWARD()
{
return msg_MSG_CG_GET_THEMEBOSS_REWARD;
}
public object New_MSG_CG_GET_THEMEBOSS_REWARD()
{
return msg_MSG_CG_GET_THEMEBOSS_REWARD;
}
public void OnResponse_MSG_CG_GET_THEMEBOSS_REWARD(MemoryStream stream,out string msgName)
{
MSG_CG_GET_THEMEBOSS_REWARD MSG_CG_GET_THEMEBOSS_REWARD = MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_THEMEBOSS_REWARD>(stream);
msgName = "MSG_CG_GET_THEMEBOSS_REWARD";
Parser.Parse(MSG_CG_GET_THEMEBOSS_REWARD);
}
public object Deserialize_MSG_CG_GET_THEMEBOSS_REWARD(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CG_GET_THEMEBOSS_REWARD>(stream);
}

public void OnResponse_MSG_CB_HEARTBEAT(MemoryStream stream,out string msgName)
{
MSG_CB_HEARTBEAT MSG_CB_HEARTBEAT = MessagePacker.ProtobufHelper.Deserialize<MSG_CB_HEARTBEAT>(stream);
msgName = "MSG_CB_HEARTBEAT";
Parser.Parse(MSG_CB_HEARTBEAT);
}
public object Deserialize_MSG_CB_HEARTBEAT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CB_HEARTBEAT>(stream);
}

public void OnResponse_MSG_CB_USER_LOGIN(MemoryStream stream,out string msgName)
{
MSG_CB_USER_LOGIN MSG_CB_USER_LOGIN = MessagePacker.ProtobufHelper.Deserialize<MSG_CB_USER_LOGIN>(stream);
msgName = "MSG_CB_USER_LOGIN";
Parser.Parse(MSG_CB_USER_LOGIN);
}
public object Deserialize_MSG_CB_USER_LOGIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CB_USER_LOGIN>(stream);
}

public void OnResponse_MSG_CB_LOGIN_SERVERS(MemoryStream stream,out string msgName)
{
MSG_CB_LOGIN_SERVERS MSG_CB_LOGIN_SERVERS = MessagePacker.ProtobufHelper.Deserialize<MSG_CB_LOGIN_SERVERS>(stream);
msgName = "MSG_CB_LOGIN_SERVERS";
Parser.Parse(MSG_CB_LOGIN_SERVERS);
}
public object Deserialize_MSG_CB_LOGIN_SERVERS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CB_LOGIN_SERVERS>(stream);
}

public void OnResponse_MSG_CB_SERVER_STATE(MemoryStream stream,out string msgName)
{
MSG_CB_SERVER_STATE MSG_CB_SERVER_STATE = MessagePacker.ProtobufHelper.Deserialize<MSG_CB_SERVER_STATE>(stream);
msgName = "MSG_CB_SERVER_STATE";
Parser.Parse(MSG_CB_SERVER_STATE);
}
public object Deserialize_MSG_CB_SERVER_STATE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_CB_SERVER_STATE>(stream);
}

public void OnResponse_MSG_BC_HEARTBEAT(MemoryStream stream,out string msgName)
{
MSG_BC_HEARTBEAT MSG_BC_HEARTBEAT = MessagePacker.ProtobufHelper.Deserialize<MSG_BC_HEARTBEAT>(stream);
msgName = "MSG_BC_HEARTBEAT";
Parser.Parse(MSG_BC_HEARTBEAT);
}
public object Deserialize_MSG_BC_HEARTBEAT(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_BC_HEARTBEAT>(stream);
}

public void OnResponse_MSG_BC_USER_LOGIN(MemoryStream stream,out string msgName)
{
MSG_BC_USER_LOGIN MSG_BC_USER_LOGIN = MessagePacker.ProtobufHelper.Deserialize<MSG_BC_USER_LOGIN>(stream);
msgName = "MSG_BC_USER_LOGIN";
Parser.Parse(MSG_BC_USER_LOGIN);
}
public object Deserialize_MSG_BC_USER_LOGIN(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_BC_USER_LOGIN>(stream);
}

public void OnResponse_MSG_BC_LOGIN_SERVERS(MemoryStream stream,out string msgName)
{
MSG_BC_LOGIN_SERVERS MSG_BC_LOGIN_SERVERS = MessagePacker.ProtobufHelper.Deserialize<MSG_BC_LOGIN_SERVERS>(stream);
msgName = "MSG_BC_LOGIN_SERVERS";
Parser.Parse(MSG_BC_LOGIN_SERVERS);
}
public object Deserialize_MSG_BC_LOGIN_SERVERS(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_BC_LOGIN_SERVERS>(stream);
}

public void OnResponse_MSG_BC_USER_LOGIN_ERROR(MemoryStream stream,out string msgName)
{
MSG_BC_USER_LOGIN_ERROR MSG_BC_USER_LOGIN_ERROR = MessagePacker.ProtobufHelper.Deserialize<MSG_BC_USER_LOGIN_ERROR>(stream);
msgName = "MSG_BC_USER_LOGIN_ERROR";
Parser.Parse(MSG_BC_USER_LOGIN_ERROR);
}
public object Deserialize_MSG_BC_USER_LOGIN_ERROR(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_BC_USER_LOGIN_ERROR>(stream);
}

public void OnResponse_MSG_BC_SERVER_STATE(MemoryStream stream,out string msgName)
{
MSG_BC_SERVER_STATE MSG_BC_SERVER_STATE = MessagePacker.ProtobufHelper.Deserialize<MSG_BC_SERVER_STATE>(stream);
msgName = "MSG_BC_SERVER_STATE";
Parser.Parse(MSG_BC_SERVER_STATE);
}
public object Deserialize_MSG_BC_SERVER_STATE(MemoryStream stream)
{
return  MessagePacker.ProtobufHelper.Deserialize<MSG_BC_SERVER_STATE>(stream);
}


public object RouteInit(string className)
{
switch (className)
{
case "MSG_CG_CHARACTER_LIST":
return Init_MSG_CG_CHARACTER_LIST();

case "MSG_CG_CREATE_CHARACTER":
return Init_MSG_CG_CREATE_CHARACTER();

case "MSG_CG_TO_ZONE":
return Init_MSG_CG_TO_ZONE();

case "MSG_CG_MAP_LOADING_DONE":
return Init_MSG_CG_MAP_LOADING_DONE();

case "MSG_CG_HEARTBEAT":
return Init_MSG_CG_HEARTBEAT();

case "MSG_CG_SHIP_STEP":
return Init_MSG_CG_SHIP_STEP();

case "MSG_CG_CHARACTER_MOVE":
return Init_MSG_CG_CHARACTER_MOVE();

case "MSG_CG_MOVE_ZONE":
return Init_MSG_CG_MOVE_ZONE();

case "MSG_CG_AUTOPATHFINDING":
return Init_MSG_CG_AUTOPATHFINDING();

case "MSG_CG_GEOGRAPHY":
return Init_MSG_CG_GEOGRAPHY();

case "MSG_CG_RECONNECT_LOGIN":
return Init_MSG_CG_RECONNECT_LOGIN();

case "MSG_CG_CROSS_PORTAL":
return Init_MSG_CG_CROSS_PORTAL();

case "MSG_CG_GET_BLOWFISHKEY":
return Init_MSG_CG_GET_BLOWFISHKEY();

case "MSG_CG_SUGGEST":
return Init_MSG_CG_SUGGEST();

case "MSG_CG_LOGOUT":
return Init_MSG_CG_LOGOUT();

case "MSG_CG_SAVE_GUIDE_ID":
return Init_MSG_CG_SAVE_GUIDE_ID();

case "MSG_CG_SAVE_MAIN_LINE_ID":
return Init_MSG_CG_SAVE_MAIN_LINE_ID();

case "MSG_CG_SAVE_GAME_COMMENT":
return Init_MSG_CG_SAVE_GAME_COMMENT();

case "MSG_CG_CHANGE_CHANNEL":
return Init_MSG_CG_CHANGE_CHANNEL();

case "MSG_CG_LOGIN":
return Init_MSG_CG_LOGIN();

case "MSG_CG_ITEM_USE":
return Init_MSG_CG_ITEM_USE();

case "MSG_CG_ITEM_SELL":
return Init_MSG_CG_ITEM_SELL();

case "MSG_CG_ITEM_BUY":
return Init_MSG_CG_ITEM_BUY();

case "MSG_CG_USE_FIREWORKS":
return Init_MSG_CG_USE_FIREWORKS();

case "MSG_CG_ITEM_ID_NUM":
return Init_MSG_CG_ITEM_ID_NUM();

case "MSG_CG_ITEM_COMPOSE":
return Init_MSG_CG_ITEM_COMPOSE();

case "MSG_CG_ITEM_RESOLVE":
return Init_MSG_CG_ITEM_RESOLVE();

case "MSG_CG_SMELT_SOULBONE":
return Init_MSG_CG_SMELT_SOULBONE();

case "MSG_CG_SOULBONE":
return Init_MSG_CG_SOULBONE();

case "MSG_CG_EQUIP_SOULBONE":
return Init_MSG_CG_EQUIP_SOULBONE();

case "MSG_CG_ITEM_FORGE":
return Init_MSG_CG_ITEM_FORGE();

case "MSG_CG_BAGSPACE_INC":
return Init_MSG_CG_BAGSPACE_INC();

case "MSG_CG_ITEM_BATCH_RESOLVE":
return Init_MSG_CG_ITEM_BATCH_RESOLVE();

case "MSG_CG_ITEM_USE_BATCH":
return Init_MSG_CG_ITEM_USE_BATCH();

case "MSG_CG_ITEM_USER_INFO":
return Init_MSG_CG_ITEM_USER_INFO();

case "MSG_CG_RECEIVE_ITEM":
return Init_MSG_CG_RECEIVE_ITEM();

case "MSG_CG_EMAIL_READ":
return Init_MSG_CG_EMAIL_READ();

case "MSG_CG_PICKUP_ATTACHMENT":
return Init_MSG_CG_PICKUP_ATTACHMENT();

case "MSG_CG_EMAIL_OPENE_BOX":
return Init_MSG_CG_EMAIL_OPENE_BOX();

case "MSG_CG_SHOP_INFO":
return Init_MSG_CG_SHOP_INFO();

case "MSG_CG_SHOP_BUY_ITEM":
return Init_MSG_CG_SHOP_BUY_ITEM();

case "MSG_CG_SHOP_REFRESH":
return Init_MSG_CG_SHOP_REFRESH();

case "MSG_CG_SHOP_SOULBONE_BONUS":
return Init_MSG_CG_SHOP_SOULBONE_BONUS();

case "MSG_CG_SHOP_SOULBONE_REWARD":
return Init_MSG_CG_SHOP_SOULBONE_REWARD();

case "MSG_CG_BUY_SHOP_ITEM":
return Init_MSG_CG_BUY_SHOP_ITEM();

case "MSG_CG_SAVE_ORDER":
return Init_MSG_CG_SAVE_ORDER();

case "MSG_CG_GET_RECHARGE_HISTORY":
return Init_MSG_CG_GET_RECHARGE_HISTORY();

case "MSG_CG_DELETE_RECHARGE_HISTORY":
return Init_MSG_CG_DELETE_RECHARGE_HISTORY();

case "MSG_CG_DEBUG_RECHARGE":
return Init_MSG_CG_DEBUG_RECHARGE();

case "MSG_CG_BUY_RECHARGE_GIFT":
return Init_MSG_CG_BUY_RECHARGE_GIFT();

case "MSG_CG_RECEIVE_RECHARGE_REWARD":
return Init_MSG_CG_RECEIVE_RECHARGE_REWARD();

case "MSG_CG_USE_RECHARGE_TOKEN":
return Init_MSG_CG_USE_RECHARGE_TOKEN();

case "MSG_CG_GET_ORDER_ID":
return Init_MSG_CG_GET_ORDER_ID();

case "MSG_CG_FRIEND_RECOMMEND":
return Init_MSG_CG_FRIEND_RECOMMEND();

case "MSG_CG_FRIEND_SEARCH":
return Init_MSG_CG_FRIEND_SEARCH();

case "MSG_CG_FRIEND_ADD":
return Init_MSG_CG_FRIEND_ADD();

case "MSG_CG_FRIEND_DELETE":
return Init_MSG_CG_FRIEND_DELETE();

case "MSG_CG_FRIEND_RECENT_LIST":
return Init_MSG_CG_FRIEND_RECENT_LIST();

case "MSG_CG_FRIEND_BLACK_LIST":
return Init_MSG_CG_FRIEND_BLACK_LIST();

case "MSG_CG_FRIEND_LIST":
return Init_MSG_CG_FRIEND_LIST();

case "MSG_CG_FRIEND_BLACK_ADD":
return Init_MSG_CG_FRIEND_BLACK_ADD();

case "MSG_CG_FRIEND_BLACK_DEL":
return Init_MSG_CG_FRIEND_BLACK_DEL();

case "MSG_CG_FRIEND_HEART_GIVE":
return Init_MSG_CG_FRIEND_HEART_GIVE();

case "MSG_CG_FRIEND_HEART_COUNT_BUY":
return Init_MSG_CG_FRIEND_HEART_COUNT_BUY();

case "MSG_CG_REPAY_FRIENDS_HEART":
return Init_MSG_CG_REPAY_FRIENDS_HEART();

case "MSG_CG_CREATE_GUILD":
return Init_MSG_CG_CREATE_GUILD();

case "MSG_CG_CHAT_REPORT":
return Init_MSG_CG_CHAT_REPORT();

case "MSG_CG_NEARBY_EMOJI":
return Init_MSG_CG_NEARBY_EMOJI();

case "MSG_CG_TIP_OFF":
return Init_MSG_CG_TIP_OFF();

case "MSG_CG_ACTIVITY_CHAT_BUBBLE":
return Init_MSG_CG_ACTIVITY_CHAT_BUBBLE();

case "MSG_CG_USE_CHAT_TRUMPET":
return Init_MSG_CG_USE_CHAT_TRUMPET();

case "MSG_CG_CHAT":
return Init_MSG_CG_CHAT();

case "MSG_CG_CHECK_CHATLIMIT":
return Init_MSG_CG_CHECK_CHATLIMIT();

case "MSG_CG_BUY_TRUMPET":
return Init_MSG_CG_BUY_TRUMPET();

case "MSG_CG_CLEAR_BUBBLE_REDPOINT":
return Init_MSG_CG_CLEAR_BUBBLE_REDPOINT();

case "MSG_CG_TASK_COMPLETE":
return Init_MSG_CG_TASK_COMPLETE();

case "MSG_CG_TASK_COLLECT":
return Init_MSG_CG_TASK_COLLECT();

case "MSG_CG_TASK_SELECT":
return Init_MSG_CG_TASK_SELECT();

case "MSG_CG_TASKFLY_FLY_DONE":
return Init_MSG_CG_TASKFLY_FLY_DONE();

case "MSG_CG_TASKFLY_STARTPATHFINDING":
return Init_MSG_CG_TASKFLY_STARTPATHFINDING();

case "MSG_CG_TASK_MAKE":
return Init_MSG_CG_TASK_MAKE();

case "MSG_CG_OPENE_EMAIL_TASK":
return Init_MSG_CG_OPENE_EMAIL_TASK();

case "MSG_CG_ACTIVITY_COMPLETE":
return Init_MSG_CG_ACTIVITY_COMPLETE();

case "MSG_CG_ACTIVITY_TYPE_COMPLETE":
return Init_MSG_CG_ACTIVITY_TYPE_COMPLETE();

case "MSG_CG_ACTIVITY_RELATED_COMPLETE":
return Init_MSG_CG_ACTIVITY_RELATED_COMPLETE();

case "MSG_CG_SHOW_PLAYER":
return Init_MSG_CG_SHOW_PLAYER();

case "MSG_CG_CHANGE_NAME":
return Init_MSG_CG_CHANGE_NAME();

case "MSG_CG_SHOW_FACEICON":
return Init_MSG_CG_SHOW_FACEICON();

case "MSG_CG_SHOW_FACEJPG":
return Init_MSG_CG_SHOW_FACEJPG();

case "MSG_CG_SET_SEX":
return Init_MSG_CG_SET_SEX();

case "MSG_CG_SET_BIRTHDAY":
return Init_MSG_CG_SET_BIRTHDAY();

case "MSG_CG_SET_SIGNATURE":
return Init_MSG_CG_SET_SIGNATURE();

case "MSG_CG_SHOW_VOICE":
return Init_MSG_CG_SHOW_VOICE();

case "MSG_CG_PRESENT_GIFT":
return Init_MSG_CG_PRESENT_GIFT();

case "MSG_CG_GET_GIFTRECORD":
return Init_MSG_CG_GET_GIFTRECORD();

case "MSG_CG_SET_SOCIAL_NUM":
return Init_MSG_CG_SET_SOCIAL_NUM();

case "MSG_CG_GET_SOCIAL_NUM":
return Init_MSG_CG_GET_SOCIAL_NUM();

case "MSG_CG_SHOW_CAREER":
return Init_MSG_CG_SHOW_CAREER();

case "MSG_CG_GET_RANKING_FRIEND_LIST":
return Init_MSG_CG_GET_RANKING_FRIEND_LIST();

case "MSG_CG_GET_RANKING_ALL_LIST":
return Init_MSG_CG_GET_RANKING_ALL_LIST();

case "MSG_CG_GET_RANKING_NEARBY_LIST":
return Init_MSG_CG_GET_RANKING_NEARBY_LIST();

case "MSG_CG_CHANGE_TITLE":
return Init_MSG_CG_CHANGE_TITLE();

case "MSG_CG_TITLE_CONDITION_COUNT":
return Init_MSG_CG_TITLE_CONDITION_COUNT();

case "MSG_CG_LOOK_TITLE":
return Init_MSG_CG_LOOK_TITLE();

case "MSG_CG_UPLOAD_PHOTO":
return Init_MSG_CG_UPLOAD_PHOTO();

case "MSG_CG_REMOVE_PHOTO":
return Init_MSG_CG_REMOVE_PHOTO();

case "MSG_CG_PHOTO_LIST":
return Init_MSG_CG_PHOTO_LIST();

case "MSG_CG_POP_RANK":
return Init_MSG_CG_POP_RANK();

case "MSG_CG_QUESTION":
return Init_MSG_CG_QUESTION();

case "MSG_CG_QUESTIONNAIRE":
return Init_MSG_CG_QUESTIONNAIRE();

case "MSG_CG_DAILY_QUESTION_COUNTER":
return Init_MSG_CG_DAILY_QUESTION_COUNTER();

case "MSG_CG_DAILY_QUESTION_REWARD":
return Init_MSG_CG_DAILY_QUESTION_REWARD();

case "MSG_CG_RADIO_GET_ALL_ANCHOR_RANK":
return Init_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK();

case "MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK":
return Init_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK();

case "MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK":
return Init_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK();

case "MSG_CG_RADIO_GET_CONTRIBUTION_REWARD":
return Init_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD();

case "MSG_CG_RADIO_GIVE_GIFT":
return Init_MSG_CG_RADIO_GIVE_GIFT();

case "MSG_CG_RADIO_ENTER":
return Init_MSG_CG_RADIO_ENTER();

case "MSG_CG_RADIO_LEAVE":
return Init_MSG_CG_RADIO_LEAVE();

case "MSG_CG_CALL_PET":
return Init_MSG_CG_CALL_PET();

case "MSG_CG_RECALL_PET":
return Init_MSG_CG_RECALL_PET();

case "MSG_CG_CALL_HERO":
return Init_MSG_CG_CALL_HERO();

case "MSG_CG_RECALL_HERO":
return Init_MSG_CG_RECALL_HERO();

case "MSG_CG_HERO_LEVEL_UP":
return Init_MSG_CG_HERO_LEVEL_UP();

case "MSG_CG_HERO_AWAKEN":
return Init_MSG_CG_HERO_AWAKEN();

case "MSG_CG_HERO_TITLE_UP":
return Init_MSG_CG_HERO_TITLE_UP();

case "MSG_CG_HERO_CLICK_TALENT":
return Init_MSG_CG_HERO_CLICK_TALENT();

case "MSG_CG_HERO_RESET_TALENT":
return Init_MSG_CG_HERO_RESET_TALENT();

case "MSG_CG_HERO_CHANGE_FOLLOWER":
return Init_MSG_CG_HERO_CHANGE_FOLLOWER();

case "MSG_CG_EQUIP_HERO":
return Init_MSG_CG_EQUIP_HERO();

case "MSG_CG_HERO_STEPS_UP":
return Init_MSG_CG_HERO_STEPS_UP();

case "MSG_CG_HERO_REVERT":
return Init_MSG_CG_HERO_REVERT();

case "MSG_CG_MAIN_HERO_CHANGE":
return Init_MSG_CG_MAIN_HERO_CHANGE();

case "MSG_CG_UPDATE_HERO_POS":
return Init_MSG_CG_UPDATE_HERO_POS();

case "MSG_CG_HERO_POS":
return Init_MSG_CG_HERO_POS();

case "MSG_CG_HERO_GOD_UNLOCK":
return Init_MSG_CG_HERO_GOD_UNLOCK();

case "MSG_CG_HERO_GOD_EQUIP":
return Init_MSG_CG_HERO_GOD_EQUIP();

case "MSG_CG_ONEKEY_HERO_STEPS_UP":
return Init_MSG_CG_ONEKEY_HERO_STEPS_UP();

case "MSG_CG_CAST_SKILL":
return Init_MSG_CG_CAST_SKILL();

case "MSG_CG_CAST_HERO_SKILL":
return Init_MSG_CG_CAST_HERO_SKILL();

case "MSG_CG_CHOOSE_CAMP":
return Init_MSG_CG_CHOOSE_CAMP();

case "MSG_CG_SHOW_CAMP_PANEL_INFO":
return Init_MSG_CG_SHOW_CAMP_PANEL_INFO();

case "MSG_CG_SHOW_CAMP_INFO":
return Init_MSG_CG_SHOW_CAMP_INFO();

case "MSG_CG_SHOW_CAMP_ELECTION_INFO":
return Init_MSG_CG_SHOW_CAMP_ELECTION_INFO();

case "MSG_CG_GET_CAMP_REWARD":
return Init_MSG_CG_GET_CAMP_REWARD();

case "MSG_CG_WORSHIP":
return Init_MSG_CG_WORSHIP();

case "MSG_CG_VOTE":
return Init_MSG_CG_VOTE();

case "MSG_CG_RUN_IN_ELECTION":
return Init_MSG_CG_RUN_IN_ELECTION();

case "MSG_CG_CAMP_GATHER":
return Init_MSG_CG_CAMP_GATHER();

case "MSG_CG_GATHER_DIALOGUE_COMPLETE":
return Init_MSG_CG_GATHER_DIALOGUE_COMPLETE();

case "MSG_CG_GET_STARLEVEL":
return Init_MSG_CG_GET_STARLEVEL();

case "MSG_CG_STAR_LEVELUP":
return Init_MSG_CG_STAR_LEVELUP();

case "MSG_CG_TEAM_TYPE_LIST":
return Init_MSG_CG_TEAM_TYPE_LIST();

case "MSG_CG_CREATE_TEAM":
return Init_MSG_CG_CREATE_TEAM();

case "MSG_CG_JOIN_TEAM":
return Init_MSG_CG_JOIN_TEAM();

case "MSG_CG_QUIT_TEAM":
return Init_MSG_CG_QUIT_TEAM();

case "MSG_CG_KICK_TEAM_MEMBER":
return Init_MSG_CG_KICK_TEAM_MEMBER();

case "MSG_CG_TRANDSFER_CAPTAIN":
return Init_MSG_CG_TRANDSFER_CAPTAIN();

case "MSG_CG_ASK_JOIN_TEAM":
return Init_MSG_CG_ASK_JOIN_TEAM();

case "MSG_CG_INVITE_JOIN_TEAM":
return Init_MSG_CG_INVITE_JOIN_TEAM();

case "MSG_CG_ANSWER_INVITE_JOIN_TEAM":
return Init_MSG_CG_ANSWER_INVITE_JOIN_TEAM();

case "MSG_CG_ASK_FOLLOW_CAPTAIN":
return Init_MSG_CG_ASK_FOLLOW_CAPTAIN();

case "MSG_CG_CHANGE_TEAM_TYPE":
return Init_MSG_CG_CHANGE_TEAM_TYPE();

case "MSG_CG_TEAM_RELIVE_TEAMMEMBER":
return Init_MSG_CG_TEAM_RELIVE_TEAMMEMBER();

case "MSG_CG_NEED_TEAM_HELP":
return Init_MSG_CG_NEED_TEAM_HELP();

case "MSG_CG_RESPONSE_TEAM_HELP":
return Init_MSG_CG_RESPONSE_TEAM_HELP();

case "MSG_CG_RELIVE_HERO":
return Init_MSG_CG_RELIVE_HERO();

case "MSG_CG_TRY_ASK_FOLLOW_CAPTAIN":
return Init_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN();

case "MSG_CG_INVITE_FRIEND_JOIN_TEAM":
return Init_MSG_CG_INVITE_FRIEND_JOIN_TEAM();

case "MSG_CG_QUIT_TEAM_INDUNGEON":
return Init_MSG_CG_QUIT_TEAM_INDUNGEON();

case "MSG_CG_CREATE_DUNGEON":
return Init_MSG_CG_CREATE_DUNGEON();

case "MSG_CG_LEAVE_DUNGEON":
return Init_MSG_CG_LEAVE_DUNGEON();

case "MSG_CG_DUNGEON_STOP_BATTLE":
return Init_MSG_CG_DUNGEON_STOP_BATTLE();

case "MSG_CG_DUNGEON_RESULT":
return Init_MSG_CG_DUNGEON_RESULT();

case "MSG_CG_DUNGEON_BATTLE_DATA":
return Init_MSG_CG_DUNGEON_BATTLE_DATA();

case "MSG_CG_VERIFY_QUIT_DUNGEON":
return Init_MSG_CG_VERIFY_QUIT_DUNGEON();

case "MSG_CG_DUNGEON_SKIP_BATTLE":
return Init_MSG_CG_DUNGEON_SKIP_BATTLE();

case "MSG_CG_DUNGEON_SPEED_UP":
return Init_MSG_CG_DUNGEON_SPEED_UP();

case "MSG_CG_ABSORB_SOULRING":
return Init_MSG_CG_ABSORB_SOULRING();

case "MSG_CG_HELP_ABSORB_SOULRING":
return Init_MSG_CG_HELP_ABSORB_SOULRING();

case "MSG_CG_GET_ABSORBINFO":
return Init_MSG_CG_GET_ABSORBINFO();

case "MSG_CG_CANCEL_ABSORB":
return Init_MSG_CG_CANCEL_ABSORB();

case "MSG_CG_ABSORB_FINISH":
return Init_MSG_CG_ABSORB_FINISH();

case "MSG_CG_GET_HELP_THANKS_LIST":
return Init_MSG_CG_GET_HELP_THANKS_LIST();

case "MSG_CG_THANK_FRIEND":
return Init_MSG_CG_THANK_FRIEND();

case "MSG_CG_ENHANCE_SOULRING":
return Init_MSG_CG_ENHANCE_SOULRING();

case "MSG_CG_GET_All_ABSORBINFO":
return Init_MSG_CG_GET_All_ABSORBINFO();

case "MSG_CG_GET_FRIEND_INFO":
return Init_MSG_CG_GET_FRIEND_INFO();

case "MSG_CG_ONEKEY_ENHANCE_SOULRING":
return Init_MSG_CG_ONEKEY_ENHANCE_SOULRING();

case "MSG_CG_SHOW_HERO_SOULRING":
return Init_MSG_CG_SHOW_HERO_SOULRING();

case "MSG_CG_REPLACE_BETTER_SOULRING":
return Init_MSG_CG_REPLACE_BETTER_SOULRING();

case "MSG_CG_EQUIP_EQUIPMENT":
return Init_MSG_CG_EQUIP_EQUIPMENT();

case "MSG_CG_UPGRADE_EQUIPMENT":
return Init_MSG_CG_UPGRADE_EQUIPMENT();

case "MSG_CG_INJECTION_EQUIPMENT":
return Init_MSG_CG_INJECTION_EQUIPMENT();

case "MSG_CG_EQUIP_BETTER_EQUIPMENT":
return Init_MSG_CG_EQUIP_BETTER_EQUIPMENT();

case "MSG_CG_HERO_NATURE":
return Init_MSG_CG_HERO_NATURE();

case "MSG_CG_GET_HERO_POWER":
return Init_MSG_CG_GET_HERO_POWER();

case "MSG_CG_COUNTER_BUY_COUNT":
return Init_MSG_CG_COUNTER_BUY_COUNT();

case "MSG_CG_GET_SPECIAL_COUNT":
return Init_MSG_CG_GET_SPECIAL_COUNT();

case "MSG_CG_DELEGATION_LIST":
return Init_MSG_CG_DELEGATION_LIST();

case "MSG_CG_DELEGATE_HEROS":
return Init_MSG_CG_DELEGATE_HEROS();

case "MSG_CG_COMPLETE_DELEGATION":
return Init_MSG_CG_COMPLETE_DELEGATION();

case "MSG_CG_DELEGATION_REWARDS":
return Init_MSG_CG_DELEGATION_REWARDS();

case "MSG_CG_REFRESH_DELEGATION":
return Init_MSG_CG_REFRESH_DELEGATION();

case "MSG_CG_BUY_DELEGATION_COUNT":
return Init_MSG_CG_BUY_DELEGATION_COUNT();

case "MSG_CG_HUNTING_INFO":
return Init_MSG_CG_HUNTING_INFO();

case "MSG_CG_HUNTING_SWEEP":
return Init_MSG_CG_HUNTING_SWEEP();

case "MSG_CG_CONTINUE_HUNTING":
return Init_MSG_CG_CONTINUE_HUNTING();

case "MSG_CG_HUNTING_ACTICITY_SWEEP":
return Init_MSG_CG_HUNTING_ACTICITY_SWEEP();

case "MSG_CG_HUNTING_ACTICITY_UNLOCK":
return Init_MSG_CG_HUNTING_ACTICITY_UNLOCK();

case "MSG_CG_INTERGRAL_BOSS_INFO":
return Init_MSG_CG_INTERGRAL_BOSS_INFO();

case "MSG_CG_INTERGRAL_BOSS_KILLINFO":
return Init_MSG_CG_INTERGRAL_BOSS_KILLINFO();

case "MSG_CG_SAVE_DEFEMSIVE":
return Init_MSG_CG_SAVE_DEFEMSIVE();

case "MSG_CG_RESET_ARENA_FIGHT_TIME":
return Init_MSG_CG_RESET_ARENA_FIGHT_TIME();

case "MSG_CG_GET_RANK_LEVEL_REWARD":
return Init_MSG_CG_GET_RANK_LEVEL_REWARD();

case "MSG_CG_GET_ARENA_CHALLENGERS":
return Init_MSG_CG_GET_ARENA_CHALLENGERS();

case "MSG_CG_SHOW_ARENA_RANK_INFO":
return Init_MSG_CG_SHOW_ARENA_RANK_INFO();

case "MSG_CG_SHOW_ARENA_CHALLENGER":
return Init_MSG_CG_SHOW_ARENA_CHALLENGER();

case "MSG_CG_ENTER_ARENA_MAP":
return Init_MSG_CG_ENTER_ARENA_MAP();

case "MSG_CG_VERSUS_PLAYER":
return Init_MSG_CG_VERSUS_PLAYER();

case "MSG_CG_SECRET_AREA_INFO":
return Init_MSG_CG_SECRET_AREA_INFO();

case "MSG_CG_SECRET_AREA_SWEEP":
return Init_MSG_CG_SECRET_AREA_SWEEP();

case "MSG_CG_SECRET_AREA_RANK_INFO":
return Init_MSG_CG_SECRET_AREA_RANK_INFO();

case "MSG_CG_SECRET_AREA_CONT_FIGHT":
return Init_MSG_CG_SECRET_AREA_CONT_FIGHT();

case "MSG_CG_GET_PASSCARD_LEVEL_REWARD":
return Init_MSG_CG_GET_PASSCARD_LEVEL_REWARD();

case "MSG_CG_GET_PASSCARD_DAILY_REWARD":
return Init_MSG_CG_GET_PASSCARD_DAILY_REWARD();

case "MSG_CG_GET_PASSCARD_PANEL_INFO":
return Init_MSG_CG_GET_PASSCARD_PANEL_INFO();

case "MSG_CG_GET_PASSCARD_RECHARGED_LEVEL":
return Init_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL();

case "MSG_CG_GET_PASSCARD_RECHARGED":
return Init_MSG_CG_GET_PASSCARD_RECHARGED();

case "MSG_CG_GET_PASSCARD_TASK_EXP":
return Init_MSG_CG_GET_PASSCARD_TASK_EXP();

case "MSG_CG_DRAW_HERO":
return Init_MSG_CG_DRAW_HERO();

case "MSG_CG_ACTIVATE_HERO_COMBO":
return Init_MSG_CG_ACTIVATE_HERO_COMBO();

case "MSG_CG_CHAPTER_INFO":
return Init_MSG_CG_CHAPTER_INFO();

case "MSG_CG_CHAPTER_REWARD":
return Init_MSG_CG_CHAPTER_REWARD();

case "MSG_CG_CHAPTER_SWEEP":
return Init_MSG_CG_CHAPTER_SWEEP();

case "MSG_CG_CHAPTER_BUY_POWER":
return Init_MSG_CG_CHAPTER_BUY_POWER();

case "MSG_CG_CHAPTER_NEXT_PAGE":
return Init_MSG_CG_CHAPTER_NEXT_PAGE();

case "MSG_CG_BENEFIT_INFO":
return Init_MSG_CG_BENEFIT_INFO();

case "MSG_CG_BENEFIT_SWEEP":
return Init_MSG_CG_BENEFIT_SWEEP();

case "MSG_CG_GOD_HERO_INFO":
return Init_MSG_CG_GOD_HERO_INFO();

case "MSG_CG_GOD_PATH_BUY_POWER":
return Init_MSG_CG_GOD_PATH_BUY_POWER();

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_START":
return Init_MSG_CG_GOD_PATH_SEVEN_FIGHT_START();

case "MSG_CG_GOD_PATH_USE_ITEM":
return Init_MSG_CG_GOD_PATH_USE_ITEM();

case "MSG_CG_GOD_PATH_TRAIN_BODY_BUY":
return Init_MSG_CG_GOD_PATH_TRAIN_BODY_BUY();

case "MSG_CG_GOD_PATH_TRAIN_BODY":
return Init_MSG_CG_GOD_PATH_TRAIN_BODY();

case "MSG_CG_GOD_FINISH_STAGE_TASK":
return Init_MSG_CG_GOD_FINISH_STAGE_TASK();

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE":
return Init_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE();

case "MSG_CG_GOD_PATH_BUY_OCEAN_HEART":
return Init_MSG_CG_GOD_PATH_BUY_OCEAN_HEART();

case "MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART":
return Init_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART();

case "MSG_CG_GOD_PATH_OCEAN_HEART_DRAW":
return Init_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW();

case "MSG_CG_GOD_PATH_BUY_TRIDENT":
return Init_MSG_CG_GOD_PATH_BUY_TRIDENT();

case "MSG_CG_GOD_PATH_USE_TRIDENT":
return Init_MSG_CG_GOD_PATH_USE_TRIDENT();

case "MSG_CG_GOD_PATH_TRIDENT_RESULT":
return Init_MSG_CG_GOD_PATH_TRIDENT_RESULT();

case "MSG_CG_GOD_PATH_PUSH_TRIDENT":
return Init_MSG_CG_GOD_PATH_PUSH_TRIDENT();

case "MSG_CG_GOD_PATH_LIGHT_PUZZLE":
return Init_MSG_CG_GOD_PATH_LIGHT_PUZZLE();

case "MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP":
return Init_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP();

case "MSG_CG_GOD_PATH_HEIGHT_ROCK":
return Init_MSG_CG_GOD_PATH_HEIGHT_ROCK();

case "MSG_CG_GOD_PATH_HEIGHT_USE_ITEM":
return Init_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM();

case "MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM":
return Init_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM();

case "MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD":
return Init_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD();

case "MSG_CG_GOD_PATH_HEIGHT_GET_REWARD":
return Init_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD();

case "MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO":
return Init_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO();

case "MSG_CG_WELFARE_TRIGGER_STATE":
return Init_MSG_CG_WELFARE_TRIGGER_STATE();

case "MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE":
return Init_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE();

case "MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD":
return Init_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD();

case "MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD":
return Init_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD();

case "MSG_CG_ENTER_CROSS_BATTLE_MAP":
return Init_MSG_CG_ENTER_CROSS_BATTLE_MAP();

case "MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER":
return Init_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER();

case "MSG_CG_SHOW_CROSS_BATTLE_FINALS":
return Init_MSG_CG_SHOW_CROSS_BATTLE_FINALS();

case "MSG_CG_SHOW_CROSS_LEADER_INFO":
return Init_MSG_CG_SHOW_CROSS_LEADER_INFO();

case "MSG_CG_UPDATE_CROSS_QUEUE":
return Init_MSG_CG_UPDATE_CROSS_QUEUE();

case "MSG_CG_GET_CROSS_VIDEO":
return Init_MSG_CG_GET_CROSS_VIDEO();

case "MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD":
return Init_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD();

case "MSG_CG_GET_GUESSING_INFO":
return Init_MSG_CG_GET_GUESSING_INFO();

case "MSG_CG_CROSS_GUESSING_CHOOSE":
return Init_MSG_CG_CROSS_GUESSING_CHOOSE();

case "MSG_CG_GET_WISHPOOL_UPDATE":
return Init_MSG_CG_GET_WISHPOOL_UPDATE();

case "MSG_CG_USINIG_WISHPOOL":
return Init_MSG_CG_USINIG_WISHPOOL();

case "MSG_CG_CAMPBUILD_GO":
return Init_MSG_CG_CAMPBUILD_GO();

case "MSG_CG_BUY_CAMPBUILD_GO_COUNT":
return Init_MSG_CG_BUY_CAMPBUILD_GO_COUNT();

case "MSG_CG_CAMPBUILD_RANK_LIST":
return Init_MSG_CG_CAMPBUILD_RANK_LIST();

case "MSG_CG_OPEN_CAMPBUILD_BOX":
return Init_MSG_CG_OPEN_CAMPBUILD_BOX();

case "MSG_CG_GET_CAMPBUILD_INFO":
return Init_MSG_CG_GET_CAMPBUILD_INFO();

case "MSG_CG_GET_CAMPBATTLE_INFO":
return Init_MSG_CG_GET_CAMPBATTLE_INFO();

case "MSG_CG_GET_FORT_INFO":
return Init_MSG_CG_GET_FORT_INFO();

case "MSG_CG_GET_CAMPBATTLE_RANK_LIST":
return Init_MSG_CG_GET_CAMPBATTLE_RANK_LIST();

case "MSG_CG_CAMP_CREATE_DUNGEON":
return Init_MSG_CG_CAMP_CREATE_DUNGEON();

case "MSG_CG_OPEN_CAMP_BOX":
return Init_MSG_CG_OPEN_CAMP_BOX();

case "MSG_CG_CHECK_IN_BATTLE_RANK":
return Init_MSG_CG_CHECK_IN_BATTLE_RANK();

case "MSG_CG_USE_NATURE_ITEM":
return Init_MSG_CG_USE_NATURE_ITEM();

case "MSG_CG_UPDATE_DEFENSIVE_QUEUE":
return Init_MSG_CG_UPDATE_DEFENSIVE_QUEUE();

case "MSG_CG_GIVEUP_FORT":
return Init_MSG_CG_GIVEUP_FORT();

case "MSG_CG_HOLD_FORT":
return Init_MSG_CG_HOLD_FORT();

case "MSG_CG_GET_CAMPBATTLE_ANNOUNCE":
return Init_MSG_CG_GET_CAMPBATTLE_ANNOUNCE();

case "MSG_CG_TOWER_INFO":
return Init_MSG_CG_TOWER_INFO();

case "MSG_CG_TOWER_REWARD":
return Init_MSG_CG_TOWER_REWARD();

case "MSG_CG_TOWER_EXECUTE_TASK":
return Init_MSG_CG_TOWER_EXECUTE_TASK();

case "MSG_CG_TOWER_SELECT_BUFF":
return Init_MSG_CG_TOWER_SELECT_BUFF();

case "MSG_CG_TOWER_BUFF":
return Init_MSG_CG_TOWER_BUFF();

case "MSG_CG_UPDATE_TOWER_HERO_POS":
return Init_MSG_CG_UPDATE_TOWER_HERO_POS();

case "MSG_CG_TOWER_HERO_REVIVE":
return Init_MSG_CG_TOWER_HERO_REVIVE();

case "MSG_CG_TOWER_SHOP_ITEM":
return Init_MSG_CG_TOWER_SHOP_ITEM();

case "MSG_CG_GET_RANK_LIST_BY_TYPE":
return Init_MSG_CG_GET_RANK_LIST_BY_TYPE();

case "MSG_CG_RANK_REWARD_LIST":
return Init_MSG_CG_RANK_REWARD_LIST();

case "MSG_CG_GET_RANK_REWARD":
return Init_MSG_CG_GET_RANK_REWARD();

case "MSG_CG_TRANSFER_ENTER_MAP":
return Init_MSG_CG_TRANSFER_ENTER_MAP();

case "MSG_CG_ONHOOK_INFO":
return Init_MSG_CG_ONHOOK_INFO();

case "MSG_CG_ONHOOK_GET_REWARD":
return Init_MSG_CG_ONHOOK_GET_REWARD();

case "MSG_CG_PUSHFIGURE_FINISHTASK":
return Init_MSG_CG_PUSHFIGURE_FINISHTASK();

case "MSG_CG_OPEN_RESONANCE_GRID":
return Init_MSG_CG_OPEN_RESONANCE_GRID();

case "MSG_CG_ADD_RESONANCE":
return Init_MSG_CG_ADD_RESONANCE();

case "MSG_CG_SUB_RESONANCE":
return Init_MSG_CG_SUB_RESONANCE();

case "MSG_CG_RESONANCE_LEVEL_UP":
return Init_MSG_CG_RESONANCE_LEVEL_UP();

case "MSG_CG_GIFT_CODE_REWARD":
return Init_MSG_CG_GIFT_CODE_REWARD();

case "MSG_CG_CHECK_CODE_UNIQUE":
return Init_MSG_CG_CHECK_CODE_UNIQUE();

case "MSG_CG_BROTHERS_INVITE":
return Init_MSG_CG_BROTHERS_INVITE();

case "MSG_CG_BROTHERS_RESPONSE":
return Init_MSG_CG_BROTHERS_RESPONSE();

case "MSG_CG_BROTHERS_REMOVE":
return Init_MSG_CG_BROTHERS_REMOVE();

case "MSG_CG_FRIEND_RESPONSE":
return Init_MSG_CG_FRIEND_RESPONSE();

case "MSG_CG_ONEKEY_IGNORE_INVITER":
return Init_MSG_CG_ONEKEY_IGNORE_INVITER();

case "MSG_CG_SHOVEL_GAME_REWARDS":
return Init_MSG_CG_SHOVEL_GAME_REWARDS();

case "MSG_CG_SHOVEL_GAME_START":
return Init_MSG_CG_SHOVEL_GAME_START();

case "MSG_CG_LIGHT_TREASURE_PUZZLE":
return Init_MSG_CG_LIGHT_TREASURE_PUZZLE();

case "MSG_CG_TREASURE_FLY_START":
return Init_MSG_CG_TREASURE_FLY_START();

case "MSG_CG_TREASURE_FLY_DONE":
return Init_MSG_CG_TREASURE_FLY_DONE();

case "MSG_CG_LOOK_PUZZLE_INFO":
return Init_MSG_CG_LOOK_PUZZLE_INFO();

case "MSG_CG_CONTRIBUTION_INFO":
return Init_MSG_CG_CONTRIBUTION_INFO();

case "MSG_CG_GET_CONTRIBUTION_REWARD":
return Init_MSG_CG_GET_CONTRIBUTION_REWARD();

case "MSG_CG_GET_THEMEPASS_REWARD":
return Init_MSG_CG_GET_THEMEPASS_REWARD();

case "MSG_CG_THEMEBOSS_DUNGEON":
return Init_MSG_CG_THEMEBOSS_DUNGEON();

case "MSG_CG_GET_THEMEBOSS_REWARD":
return Init_MSG_CG_GET_THEMEBOSS_REWARD();


default:
return null;
}
}
public object RouteNew(string className)
{
switch (className)
{
case "MSG_CG_CHARACTER_LIST":
return New_MSG_CG_CHARACTER_LIST();

case "MSG_CG_CREATE_CHARACTER":
return New_MSG_CG_CREATE_CHARACTER();

case "MSG_CG_TO_ZONE":
return New_MSG_CG_TO_ZONE();

case "MSG_CG_MAP_LOADING_DONE":
return New_MSG_CG_MAP_LOADING_DONE();

case "MSG_CG_HEARTBEAT":
return New_MSG_CG_HEARTBEAT();

case "MSG_CG_SHIP_STEP":
return New_MSG_CG_SHIP_STEP();

case "MSG_CG_CHARACTER_MOVE":
return New_MSG_CG_CHARACTER_MOVE();

case "MSG_CG_MOVE_ZONE":
return New_MSG_CG_MOVE_ZONE();

case "MSG_CG_AUTOPATHFINDING":
return New_MSG_CG_AUTOPATHFINDING();

case "MSG_CG_GEOGRAPHY":
return New_MSG_CG_GEOGRAPHY();

case "MSG_CG_RECONNECT_LOGIN":
return New_MSG_CG_RECONNECT_LOGIN();

case "MSG_CG_CROSS_PORTAL":
return New_MSG_CG_CROSS_PORTAL();

case "MSG_CG_GET_BLOWFISHKEY":
return New_MSG_CG_GET_BLOWFISHKEY();

case "MSG_CG_SUGGEST":
return New_MSG_CG_SUGGEST();

case "MSG_CG_LOGOUT":
return New_MSG_CG_LOGOUT();

case "MSG_CG_SAVE_GUIDE_ID":
return New_MSG_CG_SAVE_GUIDE_ID();

case "MSG_CG_SAVE_MAIN_LINE_ID":
return New_MSG_CG_SAVE_MAIN_LINE_ID();

case "MSG_CG_SAVE_GAME_COMMENT":
return New_MSG_CG_SAVE_GAME_COMMENT();

case "MSG_CG_CHANGE_CHANNEL":
return New_MSG_CG_CHANGE_CHANNEL();

case "MSG_CG_LOGIN":
return New_MSG_CG_LOGIN();

case "MSG_CG_ITEM_USE":
return New_MSG_CG_ITEM_USE();

case "MSG_CG_ITEM_SELL":
return New_MSG_CG_ITEM_SELL();

case "MSG_CG_ITEM_BUY":
return New_MSG_CG_ITEM_BUY();

case "MSG_CG_USE_FIREWORKS":
return New_MSG_CG_USE_FIREWORKS();

case "MSG_CG_ITEM_ID_NUM":
return New_MSG_CG_ITEM_ID_NUM();

case "MSG_CG_ITEM_COMPOSE":
return New_MSG_CG_ITEM_COMPOSE();

case "MSG_CG_ITEM_RESOLVE":
return New_MSG_CG_ITEM_RESOLVE();

case "MSG_CG_SMELT_SOULBONE":
return New_MSG_CG_SMELT_SOULBONE();

case "MSG_CG_SOULBONE":
return New_MSG_CG_SOULBONE();

case "MSG_CG_EQUIP_SOULBONE":
return New_MSG_CG_EQUIP_SOULBONE();

case "MSG_CG_ITEM_FORGE":
return New_MSG_CG_ITEM_FORGE();

case "MSG_CG_BAGSPACE_INC":
return New_MSG_CG_BAGSPACE_INC();

case "MSG_CG_ITEM_BATCH_RESOLVE":
return New_MSG_CG_ITEM_BATCH_RESOLVE();

case "MSG_CG_ITEM_USE_BATCH":
return New_MSG_CG_ITEM_USE_BATCH();

case "MSG_CG_ITEM_USER_INFO":
return New_MSG_CG_ITEM_USER_INFO();

case "MSG_CG_RECEIVE_ITEM":
return New_MSG_CG_RECEIVE_ITEM();

case "MSG_CG_EMAIL_READ":
return New_MSG_CG_EMAIL_READ();

case "MSG_CG_PICKUP_ATTACHMENT":
return New_MSG_CG_PICKUP_ATTACHMENT();

case "MSG_CG_EMAIL_OPENE_BOX":
return New_MSG_CG_EMAIL_OPENE_BOX();

case "MSG_CG_SHOP_INFO":
return New_MSG_CG_SHOP_INFO();

case "MSG_CG_SHOP_BUY_ITEM":
return New_MSG_CG_SHOP_BUY_ITEM();

case "MSG_CG_SHOP_REFRESH":
return New_MSG_CG_SHOP_REFRESH();

case "MSG_CG_SHOP_SOULBONE_BONUS":
return New_MSG_CG_SHOP_SOULBONE_BONUS();

case "MSG_CG_SHOP_SOULBONE_REWARD":
return New_MSG_CG_SHOP_SOULBONE_REWARD();

case "MSG_CG_BUY_SHOP_ITEM":
return New_MSG_CG_BUY_SHOP_ITEM();

case "MSG_CG_SAVE_ORDER":
return New_MSG_CG_SAVE_ORDER();

case "MSG_CG_GET_RECHARGE_HISTORY":
return New_MSG_CG_GET_RECHARGE_HISTORY();

case "MSG_CG_DELETE_RECHARGE_HISTORY":
return New_MSG_CG_DELETE_RECHARGE_HISTORY();

case "MSG_CG_DEBUG_RECHARGE":
return New_MSG_CG_DEBUG_RECHARGE();

case "MSG_CG_BUY_RECHARGE_GIFT":
return New_MSG_CG_BUY_RECHARGE_GIFT();

case "MSG_CG_RECEIVE_RECHARGE_REWARD":
return New_MSG_CG_RECEIVE_RECHARGE_REWARD();

case "MSG_CG_USE_RECHARGE_TOKEN":
return New_MSG_CG_USE_RECHARGE_TOKEN();

case "MSG_CG_GET_ORDER_ID":
return New_MSG_CG_GET_ORDER_ID();

case "MSG_CG_FRIEND_RECOMMEND":
return New_MSG_CG_FRIEND_RECOMMEND();

case "MSG_CG_FRIEND_SEARCH":
return New_MSG_CG_FRIEND_SEARCH();

case "MSG_CG_FRIEND_ADD":
return New_MSG_CG_FRIEND_ADD();

case "MSG_CG_FRIEND_DELETE":
return New_MSG_CG_FRIEND_DELETE();

case "MSG_CG_FRIEND_RECENT_LIST":
return New_MSG_CG_FRIEND_RECENT_LIST();

case "MSG_CG_FRIEND_BLACK_LIST":
return New_MSG_CG_FRIEND_BLACK_LIST();

case "MSG_CG_FRIEND_LIST":
return New_MSG_CG_FRIEND_LIST();

case "MSG_CG_FRIEND_BLACK_ADD":
return New_MSG_CG_FRIEND_BLACK_ADD();

case "MSG_CG_FRIEND_BLACK_DEL":
return New_MSG_CG_FRIEND_BLACK_DEL();

case "MSG_CG_FRIEND_HEART_GIVE":
return New_MSG_CG_FRIEND_HEART_GIVE();

case "MSG_CG_FRIEND_HEART_COUNT_BUY":
return New_MSG_CG_FRIEND_HEART_COUNT_BUY();

case "MSG_CG_REPAY_FRIENDS_HEART":
return New_MSG_CG_REPAY_FRIENDS_HEART();

case "MSG_CG_CREATE_GUILD":
return New_MSG_CG_CREATE_GUILD();

case "MSG_CG_CHAT_REPORT":
return New_MSG_CG_CHAT_REPORT();

case "MSG_CG_NEARBY_EMOJI":
return New_MSG_CG_NEARBY_EMOJI();

case "MSG_CG_TIP_OFF":
return New_MSG_CG_TIP_OFF();

case "MSG_CG_ACTIVITY_CHAT_BUBBLE":
return New_MSG_CG_ACTIVITY_CHAT_BUBBLE();

case "MSG_CG_USE_CHAT_TRUMPET":
return New_MSG_CG_USE_CHAT_TRUMPET();

case "MSG_CG_CHAT":
return New_MSG_CG_CHAT();

case "MSG_CG_CHECK_CHATLIMIT":
return New_MSG_CG_CHECK_CHATLIMIT();

case "MSG_CG_BUY_TRUMPET":
return New_MSG_CG_BUY_TRUMPET();

case "MSG_CG_CLEAR_BUBBLE_REDPOINT":
return New_MSG_CG_CLEAR_BUBBLE_REDPOINT();

case "MSG_CG_TASK_COMPLETE":
return New_MSG_CG_TASK_COMPLETE();

case "MSG_CG_TASK_COLLECT":
return New_MSG_CG_TASK_COLLECT();

case "MSG_CG_TASK_SELECT":
return New_MSG_CG_TASK_SELECT();

case "MSG_CG_TASKFLY_FLY_DONE":
return New_MSG_CG_TASKFLY_FLY_DONE();

case "MSG_CG_TASKFLY_STARTPATHFINDING":
return New_MSG_CG_TASKFLY_STARTPATHFINDING();

case "MSG_CG_TASK_MAKE":
return New_MSG_CG_TASK_MAKE();

case "MSG_CG_OPENE_EMAIL_TASK":
return New_MSG_CG_OPENE_EMAIL_TASK();

case "MSG_CG_ACTIVITY_COMPLETE":
return New_MSG_CG_ACTIVITY_COMPLETE();

case "MSG_CG_ACTIVITY_TYPE_COMPLETE":
return New_MSG_CG_ACTIVITY_TYPE_COMPLETE();

case "MSG_CG_ACTIVITY_RELATED_COMPLETE":
return New_MSG_CG_ACTIVITY_RELATED_COMPLETE();

case "MSG_CG_SHOW_PLAYER":
return New_MSG_CG_SHOW_PLAYER();

case "MSG_CG_CHANGE_NAME":
return New_MSG_CG_CHANGE_NAME();

case "MSG_CG_SHOW_FACEICON":
return New_MSG_CG_SHOW_FACEICON();

case "MSG_CG_SHOW_FACEJPG":
return New_MSG_CG_SHOW_FACEJPG();

case "MSG_CG_SET_SEX":
return New_MSG_CG_SET_SEX();

case "MSG_CG_SET_BIRTHDAY":
return New_MSG_CG_SET_BIRTHDAY();

case "MSG_CG_SET_SIGNATURE":
return New_MSG_CG_SET_SIGNATURE();

case "MSG_CG_SHOW_VOICE":
return New_MSG_CG_SHOW_VOICE();

case "MSG_CG_PRESENT_GIFT":
return New_MSG_CG_PRESENT_GIFT();

case "MSG_CG_GET_GIFTRECORD":
return New_MSG_CG_GET_GIFTRECORD();

case "MSG_CG_SET_SOCIAL_NUM":
return New_MSG_CG_SET_SOCIAL_NUM();

case "MSG_CG_GET_SOCIAL_NUM":
return New_MSG_CG_GET_SOCIAL_NUM();

case "MSG_CG_SHOW_CAREER":
return New_MSG_CG_SHOW_CAREER();

case "MSG_CG_GET_RANKING_FRIEND_LIST":
return New_MSG_CG_GET_RANKING_FRIEND_LIST();

case "MSG_CG_GET_RANKING_ALL_LIST":
return New_MSG_CG_GET_RANKING_ALL_LIST();

case "MSG_CG_GET_RANKING_NEARBY_LIST":
return New_MSG_CG_GET_RANKING_NEARBY_LIST();

case "MSG_CG_CHANGE_TITLE":
return New_MSG_CG_CHANGE_TITLE();

case "MSG_CG_TITLE_CONDITION_COUNT":
return New_MSG_CG_TITLE_CONDITION_COUNT();

case "MSG_CG_LOOK_TITLE":
return New_MSG_CG_LOOK_TITLE();

case "MSG_CG_UPLOAD_PHOTO":
return New_MSG_CG_UPLOAD_PHOTO();

case "MSG_CG_REMOVE_PHOTO":
return New_MSG_CG_REMOVE_PHOTO();

case "MSG_CG_PHOTO_LIST":
return New_MSG_CG_PHOTO_LIST();

case "MSG_CG_POP_RANK":
return New_MSG_CG_POP_RANK();

case "MSG_CG_QUESTION":
return New_MSG_CG_QUESTION();

case "MSG_CG_QUESTIONNAIRE":
return New_MSG_CG_QUESTIONNAIRE();

case "MSG_CG_DAILY_QUESTION_COUNTER":
return New_MSG_CG_DAILY_QUESTION_COUNTER();

case "MSG_CG_DAILY_QUESTION_REWARD":
return New_MSG_CG_DAILY_QUESTION_REWARD();

case "MSG_CG_RADIO_GET_ALL_ANCHOR_RANK":
return New_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK();

case "MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK":
return New_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK();

case "MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK":
return New_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK();

case "MSG_CG_RADIO_GET_CONTRIBUTION_REWARD":
return New_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD();

case "MSG_CG_RADIO_GIVE_GIFT":
return New_MSG_CG_RADIO_GIVE_GIFT();

case "MSG_CG_RADIO_ENTER":
return New_MSG_CG_RADIO_ENTER();

case "MSG_CG_RADIO_LEAVE":
return New_MSG_CG_RADIO_LEAVE();

case "MSG_CG_CALL_PET":
return New_MSG_CG_CALL_PET();

case "MSG_CG_RECALL_PET":
return New_MSG_CG_RECALL_PET();

case "MSG_CG_CALL_HERO":
return New_MSG_CG_CALL_HERO();

case "MSG_CG_RECALL_HERO":
return New_MSG_CG_RECALL_HERO();

case "MSG_CG_HERO_LEVEL_UP":
return New_MSG_CG_HERO_LEVEL_UP();

case "MSG_CG_HERO_AWAKEN":
return New_MSG_CG_HERO_AWAKEN();

case "MSG_CG_HERO_TITLE_UP":
return New_MSG_CG_HERO_TITLE_UP();

case "MSG_CG_HERO_CLICK_TALENT":
return New_MSG_CG_HERO_CLICK_TALENT();

case "MSG_CG_HERO_RESET_TALENT":
return New_MSG_CG_HERO_RESET_TALENT();

case "MSG_CG_HERO_CHANGE_FOLLOWER":
return New_MSG_CG_HERO_CHANGE_FOLLOWER();

case "MSG_CG_EQUIP_HERO":
return New_MSG_CG_EQUIP_HERO();

case "MSG_CG_HERO_STEPS_UP":
return New_MSG_CG_HERO_STEPS_UP();

case "MSG_CG_HERO_REVERT":
return New_MSG_CG_HERO_REVERT();

case "MSG_CG_MAIN_HERO_CHANGE":
return New_MSG_CG_MAIN_HERO_CHANGE();

case "MSG_CG_UPDATE_HERO_POS":
return New_MSG_CG_UPDATE_HERO_POS();

case "MSG_CG_HERO_POS":
return New_MSG_CG_HERO_POS();

case "MSG_CG_HERO_GOD_UNLOCK":
return New_MSG_CG_HERO_GOD_UNLOCK();

case "MSG_CG_HERO_GOD_EQUIP":
return New_MSG_CG_HERO_GOD_EQUIP();

case "MSG_CG_ONEKEY_HERO_STEPS_UP":
return New_MSG_CG_ONEKEY_HERO_STEPS_UP();

case "MSG_CG_CAST_SKILL":
return New_MSG_CG_CAST_SKILL();

case "MSG_CG_CAST_HERO_SKILL":
return New_MSG_CG_CAST_HERO_SKILL();

case "MSG_CG_CHOOSE_CAMP":
return New_MSG_CG_CHOOSE_CAMP();

case "MSG_CG_SHOW_CAMP_PANEL_INFO":
return New_MSG_CG_SHOW_CAMP_PANEL_INFO();

case "MSG_CG_SHOW_CAMP_INFO":
return New_MSG_CG_SHOW_CAMP_INFO();

case "MSG_CG_SHOW_CAMP_ELECTION_INFO":
return New_MSG_CG_SHOW_CAMP_ELECTION_INFO();

case "MSG_CG_GET_CAMP_REWARD":
return New_MSG_CG_GET_CAMP_REWARD();

case "MSG_CG_WORSHIP":
return New_MSG_CG_WORSHIP();

case "MSG_CG_VOTE":
return New_MSG_CG_VOTE();

case "MSG_CG_RUN_IN_ELECTION":
return New_MSG_CG_RUN_IN_ELECTION();

case "MSG_CG_CAMP_GATHER":
return New_MSG_CG_CAMP_GATHER();

case "MSG_CG_GATHER_DIALOGUE_COMPLETE":
return New_MSG_CG_GATHER_DIALOGUE_COMPLETE();

case "MSG_CG_GET_STARLEVEL":
return New_MSG_CG_GET_STARLEVEL();

case "MSG_CG_STAR_LEVELUP":
return New_MSG_CG_STAR_LEVELUP();

case "MSG_CG_TEAM_TYPE_LIST":
return New_MSG_CG_TEAM_TYPE_LIST();

case "MSG_CG_CREATE_TEAM":
return New_MSG_CG_CREATE_TEAM();

case "MSG_CG_JOIN_TEAM":
return New_MSG_CG_JOIN_TEAM();

case "MSG_CG_QUIT_TEAM":
return New_MSG_CG_QUIT_TEAM();

case "MSG_CG_KICK_TEAM_MEMBER":
return New_MSG_CG_KICK_TEAM_MEMBER();

case "MSG_CG_TRANDSFER_CAPTAIN":
return New_MSG_CG_TRANDSFER_CAPTAIN();

case "MSG_CG_ASK_JOIN_TEAM":
return New_MSG_CG_ASK_JOIN_TEAM();

case "MSG_CG_INVITE_JOIN_TEAM":
return New_MSG_CG_INVITE_JOIN_TEAM();

case "MSG_CG_ANSWER_INVITE_JOIN_TEAM":
return New_MSG_CG_ANSWER_INVITE_JOIN_TEAM();

case "MSG_CG_ASK_FOLLOW_CAPTAIN":
return New_MSG_CG_ASK_FOLLOW_CAPTAIN();

case "MSG_CG_CHANGE_TEAM_TYPE":
return New_MSG_CG_CHANGE_TEAM_TYPE();

case "MSG_CG_TEAM_RELIVE_TEAMMEMBER":
return New_MSG_CG_TEAM_RELIVE_TEAMMEMBER();

case "MSG_CG_NEED_TEAM_HELP":
return New_MSG_CG_NEED_TEAM_HELP();

case "MSG_CG_RESPONSE_TEAM_HELP":
return New_MSG_CG_RESPONSE_TEAM_HELP();

case "MSG_CG_RELIVE_HERO":
return New_MSG_CG_RELIVE_HERO();

case "MSG_CG_TRY_ASK_FOLLOW_CAPTAIN":
return New_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN();

case "MSG_CG_INVITE_FRIEND_JOIN_TEAM":
return New_MSG_CG_INVITE_FRIEND_JOIN_TEAM();

case "MSG_CG_QUIT_TEAM_INDUNGEON":
return New_MSG_CG_QUIT_TEAM_INDUNGEON();

case "MSG_CG_CREATE_DUNGEON":
return New_MSG_CG_CREATE_DUNGEON();

case "MSG_CG_LEAVE_DUNGEON":
return New_MSG_CG_LEAVE_DUNGEON();

case "MSG_CG_DUNGEON_STOP_BATTLE":
return New_MSG_CG_DUNGEON_STOP_BATTLE();

case "MSG_CG_DUNGEON_RESULT":
return New_MSG_CG_DUNGEON_RESULT();

case "MSG_CG_DUNGEON_BATTLE_DATA":
return New_MSG_CG_DUNGEON_BATTLE_DATA();

case "MSG_CG_VERIFY_QUIT_DUNGEON":
return New_MSG_CG_VERIFY_QUIT_DUNGEON();

case "MSG_CG_DUNGEON_SKIP_BATTLE":
return New_MSG_CG_DUNGEON_SKIP_BATTLE();

case "MSG_CG_DUNGEON_SPEED_UP":
return New_MSG_CG_DUNGEON_SPEED_UP();

case "MSG_CG_ABSORB_SOULRING":
return New_MSG_CG_ABSORB_SOULRING();

case "MSG_CG_HELP_ABSORB_SOULRING":
return New_MSG_CG_HELP_ABSORB_SOULRING();

case "MSG_CG_GET_ABSORBINFO":
return New_MSG_CG_GET_ABSORBINFO();

case "MSG_CG_CANCEL_ABSORB":
return New_MSG_CG_CANCEL_ABSORB();

case "MSG_CG_ABSORB_FINISH":
return New_MSG_CG_ABSORB_FINISH();

case "MSG_CG_GET_HELP_THANKS_LIST":
return New_MSG_CG_GET_HELP_THANKS_LIST();

case "MSG_CG_THANK_FRIEND":
return New_MSG_CG_THANK_FRIEND();

case "MSG_CG_ENHANCE_SOULRING":
return New_MSG_CG_ENHANCE_SOULRING();

case "MSG_CG_GET_All_ABSORBINFO":
return New_MSG_CG_GET_All_ABSORBINFO();

case "MSG_CG_GET_FRIEND_INFO":
return New_MSG_CG_GET_FRIEND_INFO();

case "MSG_CG_ONEKEY_ENHANCE_SOULRING":
return New_MSG_CG_ONEKEY_ENHANCE_SOULRING();

case "MSG_CG_SHOW_HERO_SOULRING":
return New_MSG_CG_SHOW_HERO_SOULRING();

case "MSG_CG_REPLACE_BETTER_SOULRING":
return New_MSG_CG_REPLACE_BETTER_SOULRING();

case "MSG_CG_EQUIP_EQUIPMENT":
return New_MSG_CG_EQUIP_EQUIPMENT();

case "MSG_CG_UPGRADE_EQUIPMENT":
return New_MSG_CG_UPGRADE_EQUIPMENT();

case "MSG_CG_INJECTION_EQUIPMENT":
return New_MSG_CG_INJECTION_EQUIPMENT();

case "MSG_CG_EQUIP_BETTER_EQUIPMENT":
return New_MSG_CG_EQUIP_BETTER_EQUIPMENT();

case "MSG_CG_HERO_NATURE":
return New_MSG_CG_HERO_NATURE();

case "MSG_CG_GET_HERO_POWER":
return New_MSG_CG_GET_HERO_POWER();

case "MSG_CG_COUNTER_BUY_COUNT":
return New_MSG_CG_COUNTER_BUY_COUNT();

case "MSG_CG_GET_SPECIAL_COUNT":
return New_MSG_CG_GET_SPECIAL_COUNT();

case "MSG_CG_DELEGATION_LIST":
return New_MSG_CG_DELEGATION_LIST();

case "MSG_CG_DELEGATE_HEROS":
return New_MSG_CG_DELEGATE_HEROS();

case "MSG_CG_COMPLETE_DELEGATION":
return New_MSG_CG_COMPLETE_DELEGATION();

case "MSG_CG_DELEGATION_REWARDS":
return New_MSG_CG_DELEGATION_REWARDS();

case "MSG_CG_REFRESH_DELEGATION":
return New_MSG_CG_REFRESH_DELEGATION();

case "MSG_CG_BUY_DELEGATION_COUNT":
return New_MSG_CG_BUY_DELEGATION_COUNT();

case "MSG_CG_HUNTING_INFO":
return New_MSG_CG_HUNTING_INFO();

case "MSG_CG_HUNTING_SWEEP":
return New_MSG_CG_HUNTING_SWEEP();

case "MSG_CG_CONTINUE_HUNTING":
return New_MSG_CG_CONTINUE_HUNTING();

case "MSG_CG_HUNTING_ACTICITY_SWEEP":
return New_MSG_CG_HUNTING_ACTICITY_SWEEP();

case "MSG_CG_HUNTING_ACTICITY_UNLOCK":
return New_MSG_CG_HUNTING_ACTICITY_UNLOCK();

case "MSG_CG_INTERGRAL_BOSS_INFO":
return New_MSG_CG_INTERGRAL_BOSS_INFO();

case "MSG_CG_INTERGRAL_BOSS_KILLINFO":
return New_MSG_CG_INTERGRAL_BOSS_KILLINFO();

case "MSG_CG_SAVE_DEFEMSIVE":
return New_MSG_CG_SAVE_DEFEMSIVE();

case "MSG_CG_RESET_ARENA_FIGHT_TIME":
return New_MSG_CG_RESET_ARENA_FIGHT_TIME();

case "MSG_CG_GET_RANK_LEVEL_REWARD":
return New_MSG_CG_GET_RANK_LEVEL_REWARD();

case "MSG_CG_GET_ARENA_CHALLENGERS":
return New_MSG_CG_GET_ARENA_CHALLENGERS();

case "MSG_CG_SHOW_ARENA_RANK_INFO":
return New_MSG_CG_SHOW_ARENA_RANK_INFO();

case "MSG_CG_SHOW_ARENA_CHALLENGER":
return New_MSG_CG_SHOW_ARENA_CHALLENGER();

case "MSG_CG_ENTER_ARENA_MAP":
return New_MSG_CG_ENTER_ARENA_MAP();

case "MSG_CG_VERSUS_PLAYER":
return New_MSG_CG_VERSUS_PLAYER();

case "MSG_CG_SECRET_AREA_INFO":
return New_MSG_CG_SECRET_AREA_INFO();

case "MSG_CG_SECRET_AREA_SWEEP":
return New_MSG_CG_SECRET_AREA_SWEEP();

case "MSG_CG_SECRET_AREA_RANK_INFO":
return New_MSG_CG_SECRET_AREA_RANK_INFO();

case "MSG_CG_SECRET_AREA_CONT_FIGHT":
return New_MSG_CG_SECRET_AREA_CONT_FIGHT();

case "MSG_CG_GET_PASSCARD_LEVEL_REWARD":
return New_MSG_CG_GET_PASSCARD_LEVEL_REWARD();

case "MSG_CG_GET_PASSCARD_DAILY_REWARD":
return New_MSG_CG_GET_PASSCARD_DAILY_REWARD();

case "MSG_CG_GET_PASSCARD_PANEL_INFO":
return New_MSG_CG_GET_PASSCARD_PANEL_INFO();

case "MSG_CG_GET_PASSCARD_RECHARGED_LEVEL":
return New_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL();

case "MSG_CG_GET_PASSCARD_RECHARGED":
return New_MSG_CG_GET_PASSCARD_RECHARGED();

case "MSG_CG_GET_PASSCARD_TASK_EXP":
return New_MSG_CG_GET_PASSCARD_TASK_EXP();

case "MSG_CG_DRAW_HERO":
return New_MSG_CG_DRAW_HERO();

case "MSG_CG_ACTIVATE_HERO_COMBO":
return New_MSG_CG_ACTIVATE_HERO_COMBO();

case "MSG_CG_CHAPTER_INFO":
return New_MSG_CG_CHAPTER_INFO();

case "MSG_CG_CHAPTER_REWARD":
return New_MSG_CG_CHAPTER_REWARD();

case "MSG_CG_CHAPTER_SWEEP":
return New_MSG_CG_CHAPTER_SWEEP();

case "MSG_CG_CHAPTER_BUY_POWER":
return New_MSG_CG_CHAPTER_BUY_POWER();

case "MSG_CG_CHAPTER_NEXT_PAGE":
return New_MSG_CG_CHAPTER_NEXT_PAGE();

case "MSG_CG_BENEFIT_INFO":
return New_MSG_CG_BENEFIT_INFO();

case "MSG_CG_BENEFIT_SWEEP":
return New_MSG_CG_BENEFIT_SWEEP();

case "MSG_CG_GOD_HERO_INFO":
return New_MSG_CG_GOD_HERO_INFO();

case "MSG_CG_GOD_PATH_BUY_POWER":
return New_MSG_CG_GOD_PATH_BUY_POWER();

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_START":
return New_MSG_CG_GOD_PATH_SEVEN_FIGHT_START();

case "MSG_CG_GOD_PATH_USE_ITEM":
return New_MSG_CG_GOD_PATH_USE_ITEM();

case "MSG_CG_GOD_PATH_TRAIN_BODY_BUY":
return New_MSG_CG_GOD_PATH_TRAIN_BODY_BUY();

case "MSG_CG_GOD_PATH_TRAIN_BODY":
return New_MSG_CG_GOD_PATH_TRAIN_BODY();

case "MSG_CG_GOD_FINISH_STAGE_TASK":
return New_MSG_CG_GOD_FINISH_STAGE_TASK();

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE":
return New_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE();

case "MSG_CG_GOD_PATH_BUY_OCEAN_HEART":
return New_MSG_CG_GOD_PATH_BUY_OCEAN_HEART();

case "MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART":
return New_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART();

case "MSG_CG_GOD_PATH_OCEAN_HEART_DRAW":
return New_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW();

case "MSG_CG_GOD_PATH_BUY_TRIDENT":
return New_MSG_CG_GOD_PATH_BUY_TRIDENT();

case "MSG_CG_GOD_PATH_USE_TRIDENT":
return New_MSG_CG_GOD_PATH_USE_TRIDENT();

case "MSG_CG_GOD_PATH_TRIDENT_RESULT":
return New_MSG_CG_GOD_PATH_TRIDENT_RESULT();

case "MSG_CG_GOD_PATH_PUSH_TRIDENT":
return New_MSG_CG_GOD_PATH_PUSH_TRIDENT();

case "MSG_CG_GOD_PATH_LIGHT_PUZZLE":
return New_MSG_CG_GOD_PATH_LIGHT_PUZZLE();

case "MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP":
return New_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP();

case "MSG_CG_GOD_PATH_HEIGHT_ROCK":
return New_MSG_CG_GOD_PATH_HEIGHT_ROCK();

case "MSG_CG_GOD_PATH_HEIGHT_USE_ITEM":
return New_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM();

case "MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM":
return New_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM();

case "MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD":
return New_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD();

case "MSG_CG_GOD_PATH_HEIGHT_GET_REWARD":
return New_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD();

case "MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO":
return New_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO();

case "MSG_CG_WELFARE_TRIGGER_STATE":
return New_MSG_CG_WELFARE_TRIGGER_STATE();

case "MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE":
return New_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE();

case "MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD":
return New_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD();

case "MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD":
return New_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD();

case "MSG_CG_ENTER_CROSS_BATTLE_MAP":
return New_MSG_CG_ENTER_CROSS_BATTLE_MAP();

case "MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER":
return New_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER();

case "MSG_CG_SHOW_CROSS_BATTLE_FINALS":
return New_MSG_CG_SHOW_CROSS_BATTLE_FINALS();

case "MSG_CG_SHOW_CROSS_LEADER_INFO":
return New_MSG_CG_SHOW_CROSS_LEADER_INFO();

case "MSG_CG_UPDATE_CROSS_QUEUE":
return New_MSG_CG_UPDATE_CROSS_QUEUE();

case "MSG_CG_GET_CROSS_VIDEO":
return New_MSG_CG_GET_CROSS_VIDEO();

case "MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD":
return New_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD();

case "MSG_CG_GET_GUESSING_INFO":
return New_MSG_CG_GET_GUESSING_INFO();

case "MSG_CG_CROSS_GUESSING_CHOOSE":
return New_MSG_CG_CROSS_GUESSING_CHOOSE();

case "MSG_CG_GET_WISHPOOL_UPDATE":
return New_MSG_CG_GET_WISHPOOL_UPDATE();

case "MSG_CG_USINIG_WISHPOOL":
return New_MSG_CG_USINIG_WISHPOOL();

case "MSG_CG_CAMPBUILD_GO":
return New_MSG_CG_CAMPBUILD_GO();

case "MSG_CG_BUY_CAMPBUILD_GO_COUNT":
return New_MSG_CG_BUY_CAMPBUILD_GO_COUNT();

case "MSG_CG_CAMPBUILD_RANK_LIST":
return New_MSG_CG_CAMPBUILD_RANK_LIST();

case "MSG_CG_OPEN_CAMPBUILD_BOX":
return New_MSG_CG_OPEN_CAMPBUILD_BOX();

case "MSG_CG_GET_CAMPBUILD_INFO":
return New_MSG_CG_GET_CAMPBUILD_INFO();

case "MSG_CG_GET_CAMPBATTLE_INFO":
return New_MSG_CG_GET_CAMPBATTLE_INFO();

case "MSG_CG_GET_FORT_INFO":
return New_MSG_CG_GET_FORT_INFO();

case "MSG_CG_GET_CAMPBATTLE_RANK_LIST":
return New_MSG_CG_GET_CAMPBATTLE_RANK_LIST();

case "MSG_CG_CAMP_CREATE_DUNGEON":
return New_MSG_CG_CAMP_CREATE_DUNGEON();

case "MSG_CG_OPEN_CAMP_BOX":
return New_MSG_CG_OPEN_CAMP_BOX();

case "MSG_CG_CHECK_IN_BATTLE_RANK":
return New_MSG_CG_CHECK_IN_BATTLE_RANK();

case "MSG_CG_USE_NATURE_ITEM":
return New_MSG_CG_USE_NATURE_ITEM();

case "MSG_CG_UPDATE_DEFENSIVE_QUEUE":
return New_MSG_CG_UPDATE_DEFENSIVE_QUEUE();

case "MSG_CG_GIVEUP_FORT":
return New_MSG_CG_GIVEUP_FORT();

case "MSG_CG_HOLD_FORT":
return New_MSG_CG_HOLD_FORT();

case "MSG_CG_GET_CAMPBATTLE_ANNOUNCE":
return New_MSG_CG_GET_CAMPBATTLE_ANNOUNCE();

case "MSG_CG_TOWER_INFO":
return New_MSG_CG_TOWER_INFO();

case "MSG_CG_TOWER_REWARD":
return New_MSG_CG_TOWER_REWARD();

case "MSG_CG_TOWER_EXECUTE_TASK":
return New_MSG_CG_TOWER_EXECUTE_TASK();

case "MSG_CG_TOWER_SELECT_BUFF":
return New_MSG_CG_TOWER_SELECT_BUFF();

case "MSG_CG_TOWER_BUFF":
return New_MSG_CG_TOWER_BUFF();

case "MSG_CG_UPDATE_TOWER_HERO_POS":
return New_MSG_CG_UPDATE_TOWER_HERO_POS();

case "MSG_CG_TOWER_HERO_REVIVE":
return New_MSG_CG_TOWER_HERO_REVIVE();

case "MSG_CG_TOWER_SHOP_ITEM":
return New_MSG_CG_TOWER_SHOP_ITEM();

case "MSG_CG_GET_RANK_LIST_BY_TYPE":
return New_MSG_CG_GET_RANK_LIST_BY_TYPE();

case "MSG_CG_RANK_REWARD_LIST":
return New_MSG_CG_RANK_REWARD_LIST();

case "MSG_CG_GET_RANK_REWARD":
return New_MSG_CG_GET_RANK_REWARD();

case "MSG_CG_TRANSFER_ENTER_MAP":
return New_MSG_CG_TRANSFER_ENTER_MAP();

case "MSG_CG_ONHOOK_INFO":
return New_MSG_CG_ONHOOK_INFO();

case "MSG_CG_ONHOOK_GET_REWARD":
return New_MSG_CG_ONHOOK_GET_REWARD();

case "MSG_CG_PUSHFIGURE_FINISHTASK":
return New_MSG_CG_PUSHFIGURE_FINISHTASK();

case "MSG_CG_OPEN_RESONANCE_GRID":
return New_MSG_CG_OPEN_RESONANCE_GRID();

case "MSG_CG_ADD_RESONANCE":
return New_MSG_CG_ADD_RESONANCE();

case "MSG_CG_SUB_RESONANCE":
return New_MSG_CG_SUB_RESONANCE();

case "MSG_CG_RESONANCE_LEVEL_UP":
return New_MSG_CG_RESONANCE_LEVEL_UP();

case "MSG_CG_GIFT_CODE_REWARD":
return New_MSG_CG_GIFT_CODE_REWARD();

case "MSG_CG_CHECK_CODE_UNIQUE":
return New_MSG_CG_CHECK_CODE_UNIQUE();

case "MSG_CG_BROTHERS_INVITE":
return New_MSG_CG_BROTHERS_INVITE();

case "MSG_CG_BROTHERS_RESPONSE":
return New_MSG_CG_BROTHERS_RESPONSE();

case "MSG_CG_BROTHERS_REMOVE":
return New_MSG_CG_BROTHERS_REMOVE();

case "MSG_CG_FRIEND_RESPONSE":
return New_MSG_CG_FRIEND_RESPONSE();

case "MSG_CG_ONEKEY_IGNORE_INVITER":
return New_MSG_CG_ONEKEY_IGNORE_INVITER();

case "MSG_CG_SHOVEL_GAME_REWARDS":
return New_MSG_CG_SHOVEL_GAME_REWARDS();

case "MSG_CG_SHOVEL_GAME_START":
return New_MSG_CG_SHOVEL_GAME_START();

case "MSG_CG_LIGHT_TREASURE_PUZZLE":
return New_MSG_CG_LIGHT_TREASURE_PUZZLE();

case "MSG_CG_TREASURE_FLY_START":
return New_MSG_CG_TREASURE_FLY_START();

case "MSG_CG_TREASURE_FLY_DONE":
return New_MSG_CG_TREASURE_FLY_DONE();

case "MSG_CG_LOOK_PUZZLE_INFO":
return New_MSG_CG_LOOK_PUZZLE_INFO();

case "MSG_CG_CONTRIBUTION_INFO":
return New_MSG_CG_CONTRIBUTION_INFO();

case "MSG_CG_GET_CONTRIBUTION_REWARD":
return New_MSG_CG_GET_CONTRIBUTION_REWARD();

case "MSG_CG_GET_THEMEPASS_REWARD":
return New_MSG_CG_GET_THEMEPASS_REWARD();

case "MSG_CG_THEMEBOSS_DUNGEON":
return New_MSG_CG_THEMEBOSS_DUNGEON();

case "MSG_CG_GET_THEMEBOSS_REWARD":
return New_MSG_CG_GET_THEMEBOSS_REWARD();


default:
return null;
}
}
public object RouteGet(string className)
{
switch (className)
{
case "MSG_CG_CHARACTER_LIST":
return Get_MSG_CG_CHARACTER_LIST();

case "MSG_CG_CREATE_CHARACTER":
return Get_MSG_CG_CREATE_CHARACTER();

case "MSG_CG_TO_ZONE":
return Get_MSG_CG_TO_ZONE();

case "MSG_CG_MAP_LOADING_DONE":
return Get_MSG_CG_MAP_LOADING_DONE();

case "MSG_CG_HEARTBEAT":
return Get_MSG_CG_HEARTBEAT();

case "MSG_CG_SHIP_STEP":
return Get_MSG_CG_SHIP_STEP();

case "MSG_CG_CHARACTER_MOVE":
return Get_MSG_CG_CHARACTER_MOVE();

case "MSG_CG_MOVE_ZONE":
return Get_MSG_CG_MOVE_ZONE();

case "MSG_CG_AUTOPATHFINDING":
return Get_MSG_CG_AUTOPATHFINDING();

case "MSG_CG_GEOGRAPHY":
return Get_MSG_CG_GEOGRAPHY();

case "MSG_CG_RECONNECT_LOGIN":
return Get_MSG_CG_RECONNECT_LOGIN();

case "MSG_CG_CROSS_PORTAL":
return Get_MSG_CG_CROSS_PORTAL();

case "MSG_CG_GET_BLOWFISHKEY":
return Get_MSG_CG_GET_BLOWFISHKEY();

case "MSG_CG_SUGGEST":
return Get_MSG_CG_SUGGEST();

case "MSG_CG_LOGOUT":
return Get_MSG_CG_LOGOUT();

case "MSG_CG_SAVE_GUIDE_ID":
return Get_MSG_CG_SAVE_GUIDE_ID();

case "MSG_CG_SAVE_MAIN_LINE_ID":
return Get_MSG_CG_SAVE_MAIN_LINE_ID();

case "MSG_CG_SAVE_GAME_COMMENT":
return Get_MSG_CG_SAVE_GAME_COMMENT();

case "MSG_CG_CHANGE_CHANNEL":
return Get_MSG_CG_CHANGE_CHANNEL();

case "MSG_CG_LOGIN":
return Get_MSG_CG_LOGIN();

case "MSG_CG_ITEM_USE":
return Get_MSG_CG_ITEM_USE();

case "MSG_CG_ITEM_SELL":
return Get_MSG_CG_ITEM_SELL();

case "MSG_CG_ITEM_BUY":
return Get_MSG_CG_ITEM_BUY();

case "MSG_CG_USE_FIREWORKS":
return Get_MSG_CG_USE_FIREWORKS();

case "MSG_CG_ITEM_ID_NUM":
return Get_MSG_CG_ITEM_ID_NUM();

case "MSG_CG_ITEM_COMPOSE":
return Get_MSG_CG_ITEM_COMPOSE();

case "MSG_CG_ITEM_RESOLVE":
return Get_MSG_CG_ITEM_RESOLVE();

case "MSG_CG_SMELT_SOULBONE":
return Get_MSG_CG_SMELT_SOULBONE();

case "MSG_CG_SOULBONE":
return Get_MSG_CG_SOULBONE();

case "MSG_CG_EQUIP_SOULBONE":
return Get_MSG_CG_EQUIP_SOULBONE();

case "MSG_CG_ITEM_FORGE":
return Get_MSG_CG_ITEM_FORGE();

case "MSG_CG_BAGSPACE_INC":
return Get_MSG_CG_BAGSPACE_INC();

case "MSG_CG_ITEM_BATCH_RESOLVE":
return Get_MSG_CG_ITEM_BATCH_RESOLVE();

case "MSG_CG_ITEM_USE_BATCH":
return Get_MSG_CG_ITEM_USE_BATCH();

case "MSG_CG_ITEM_USER_INFO":
return Get_MSG_CG_ITEM_USER_INFO();

case "MSG_CG_RECEIVE_ITEM":
return Get_MSG_CG_RECEIVE_ITEM();

case "MSG_CG_EMAIL_READ":
return Get_MSG_CG_EMAIL_READ();

case "MSG_CG_PICKUP_ATTACHMENT":
return Get_MSG_CG_PICKUP_ATTACHMENT();

case "MSG_CG_EMAIL_OPENE_BOX":
return Get_MSG_CG_EMAIL_OPENE_BOX();

case "MSG_CG_SHOP_INFO":
return Get_MSG_CG_SHOP_INFO();

case "MSG_CG_SHOP_BUY_ITEM":
return Get_MSG_CG_SHOP_BUY_ITEM();

case "MSG_CG_SHOP_REFRESH":
return Get_MSG_CG_SHOP_REFRESH();

case "MSG_CG_SHOP_SOULBONE_BONUS":
return Get_MSG_CG_SHOP_SOULBONE_BONUS();

case "MSG_CG_SHOP_SOULBONE_REWARD":
return Get_MSG_CG_SHOP_SOULBONE_REWARD();

case "MSG_CG_BUY_SHOP_ITEM":
return Get_MSG_CG_BUY_SHOP_ITEM();

case "MSG_CG_SAVE_ORDER":
return Get_MSG_CG_SAVE_ORDER();

case "MSG_CG_GET_RECHARGE_HISTORY":
return Get_MSG_CG_GET_RECHARGE_HISTORY();

case "MSG_CG_DELETE_RECHARGE_HISTORY":
return Get_MSG_CG_DELETE_RECHARGE_HISTORY();

case "MSG_CG_DEBUG_RECHARGE":
return Get_MSG_CG_DEBUG_RECHARGE();

case "MSG_CG_BUY_RECHARGE_GIFT":
return Get_MSG_CG_BUY_RECHARGE_GIFT();

case "MSG_CG_RECEIVE_RECHARGE_REWARD":
return Get_MSG_CG_RECEIVE_RECHARGE_REWARD();

case "MSG_CG_USE_RECHARGE_TOKEN":
return Get_MSG_CG_USE_RECHARGE_TOKEN();

case "MSG_CG_GET_ORDER_ID":
return Get_MSG_CG_GET_ORDER_ID();

case "MSG_CG_FRIEND_RECOMMEND":
return Get_MSG_CG_FRIEND_RECOMMEND();

case "MSG_CG_FRIEND_SEARCH":
return Get_MSG_CG_FRIEND_SEARCH();

case "MSG_CG_FRIEND_ADD":
return Get_MSG_CG_FRIEND_ADD();

case "MSG_CG_FRIEND_DELETE":
return Get_MSG_CG_FRIEND_DELETE();

case "MSG_CG_FRIEND_RECENT_LIST":
return Get_MSG_CG_FRIEND_RECENT_LIST();

case "MSG_CG_FRIEND_BLACK_LIST":
return Get_MSG_CG_FRIEND_BLACK_LIST();

case "MSG_CG_FRIEND_LIST":
return Get_MSG_CG_FRIEND_LIST();

case "MSG_CG_FRIEND_BLACK_ADD":
return Get_MSG_CG_FRIEND_BLACK_ADD();

case "MSG_CG_FRIEND_BLACK_DEL":
return Get_MSG_CG_FRIEND_BLACK_DEL();

case "MSG_CG_FRIEND_HEART_GIVE":
return Get_MSG_CG_FRIEND_HEART_GIVE();

case "MSG_CG_FRIEND_HEART_COUNT_BUY":
return Get_MSG_CG_FRIEND_HEART_COUNT_BUY();

case "MSG_CG_REPAY_FRIENDS_HEART":
return Get_MSG_CG_REPAY_FRIENDS_HEART();

case "MSG_CG_CREATE_GUILD":
return Get_MSG_CG_CREATE_GUILD();

case "MSG_CG_CHAT_REPORT":
return Get_MSG_CG_CHAT_REPORT();

case "MSG_CG_NEARBY_EMOJI":
return Get_MSG_CG_NEARBY_EMOJI();

case "MSG_CG_TIP_OFF":
return Get_MSG_CG_TIP_OFF();

case "MSG_CG_ACTIVITY_CHAT_BUBBLE":
return Get_MSG_CG_ACTIVITY_CHAT_BUBBLE();

case "MSG_CG_USE_CHAT_TRUMPET":
return Get_MSG_CG_USE_CHAT_TRUMPET();

case "MSG_CG_CHAT":
return Get_MSG_CG_CHAT();

case "MSG_CG_CHECK_CHATLIMIT":
return Get_MSG_CG_CHECK_CHATLIMIT();

case "MSG_CG_BUY_TRUMPET":
return Get_MSG_CG_BUY_TRUMPET();

case "MSG_CG_CLEAR_BUBBLE_REDPOINT":
return Get_MSG_CG_CLEAR_BUBBLE_REDPOINT();

case "MSG_CG_TASK_COMPLETE":
return Get_MSG_CG_TASK_COMPLETE();

case "MSG_CG_TASK_COLLECT":
return Get_MSG_CG_TASK_COLLECT();

case "MSG_CG_TASK_SELECT":
return Get_MSG_CG_TASK_SELECT();

case "MSG_CG_TASKFLY_FLY_DONE":
return Get_MSG_CG_TASKFLY_FLY_DONE();

case "MSG_CG_TASKFLY_STARTPATHFINDING":
return Get_MSG_CG_TASKFLY_STARTPATHFINDING();

case "MSG_CG_TASK_MAKE":
return Get_MSG_CG_TASK_MAKE();

case "MSG_CG_OPENE_EMAIL_TASK":
return Get_MSG_CG_OPENE_EMAIL_TASK();

case "MSG_CG_ACTIVITY_COMPLETE":
return Get_MSG_CG_ACTIVITY_COMPLETE();

case "MSG_CG_ACTIVITY_TYPE_COMPLETE":
return Get_MSG_CG_ACTIVITY_TYPE_COMPLETE();

case "MSG_CG_ACTIVITY_RELATED_COMPLETE":
return Get_MSG_CG_ACTIVITY_RELATED_COMPLETE();

case "MSG_CG_SHOW_PLAYER":
return Get_MSG_CG_SHOW_PLAYER();

case "MSG_CG_CHANGE_NAME":
return Get_MSG_CG_CHANGE_NAME();

case "MSG_CG_SHOW_FACEICON":
return Get_MSG_CG_SHOW_FACEICON();

case "MSG_CG_SHOW_FACEJPG":
return Get_MSG_CG_SHOW_FACEJPG();

case "MSG_CG_SET_SEX":
return Get_MSG_CG_SET_SEX();

case "MSG_CG_SET_BIRTHDAY":
return Get_MSG_CG_SET_BIRTHDAY();

case "MSG_CG_SET_SIGNATURE":
return Get_MSG_CG_SET_SIGNATURE();

case "MSG_CG_SHOW_VOICE":
return Get_MSG_CG_SHOW_VOICE();

case "MSG_CG_PRESENT_GIFT":
return Get_MSG_CG_PRESENT_GIFT();

case "MSG_CG_GET_GIFTRECORD":
return Get_MSG_CG_GET_GIFTRECORD();

case "MSG_CG_SET_SOCIAL_NUM":
return Get_MSG_CG_SET_SOCIAL_NUM();

case "MSG_CG_GET_SOCIAL_NUM":
return Get_MSG_CG_GET_SOCIAL_NUM();

case "MSG_CG_SHOW_CAREER":
return Get_MSG_CG_SHOW_CAREER();

case "MSG_CG_GET_RANKING_FRIEND_LIST":
return Get_MSG_CG_GET_RANKING_FRIEND_LIST();

case "MSG_CG_GET_RANKING_ALL_LIST":
return Get_MSG_CG_GET_RANKING_ALL_LIST();

case "MSG_CG_GET_RANKING_NEARBY_LIST":
return Get_MSG_CG_GET_RANKING_NEARBY_LIST();

case "MSG_CG_CHANGE_TITLE":
return Get_MSG_CG_CHANGE_TITLE();

case "MSG_CG_TITLE_CONDITION_COUNT":
return Get_MSG_CG_TITLE_CONDITION_COUNT();

case "MSG_CG_LOOK_TITLE":
return Get_MSG_CG_LOOK_TITLE();

case "MSG_CG_UPLOAD_PHOTO":
return Get_MSG_CG_UPLOAD_PHOTO();

case "MSG_CG_REMOVE_PHOTO":
return Get_MSG_CG_REMOVE_PHOTO();

case "MSG_CG_PHOTO_LIST":
return Get_MSG_CG_PHOTO_LIST();

case "MSG_CG_POP_RANK":
return Get_MSG_CG_POP_RANK();

case "MSG_CG_QUESTION":
return Get_MSG_CG_QUESTION();

case "MSG_CG_QUESTIONNAIRE":
return Get_MSG_CG_QUESTIONNAIRE();

case "MSG_CG_DAILY_QUESTION_COUNTER":
return Get_MSG_CG_DAILY_QUESTION_COUNTER();

case "MSG_CG_DAILY_QUESTION_REWARD":
return Get_MSG_CG_DAILY_QUESTION_REWARD();

case "MSG_CG_RADIO_GET_ALL_ANCHOR_RANK":
return Get_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK();

case "MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK":
return Get_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK();

case "MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK":
return Get_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK();

case "MSG_CG_RADIO_GET_CONTRIBUTION_REWARD":
return Get_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD();

case "MSG_CG_RADIO_GIVE_GIFT":
return Get_MSG_CG_RADIO_GIVE_GIFT();

case "MSG_CG_RADIO_ENTER":
return Get_MSG_CG_RADIO_ENTER();

case "MSG_CG_RADIO_LEAVE":
return Get_MSG_CG_RADIO_LEAVE();

case "MSG_CG_CALL_PET":
return Get_MSG_CG_CALL_PET();

case "MSG_CG_RECALL_PET":
return Get_MSG_CG_RECALL_PET();

case "MSG_CG_CALL_HERO":
return Get_MSG_CG_CALL_HERO();

case "MSG_CG_RECALL_HERO":
return Get_MSG_CG_RECALL_HERO();

case "MSG_CG_HERO_LEVEL_UP":
return Get_MSG_CG_HERO_LEVEL_UP();

case "MSG_CG_HERO_AWAKEN":
return Get_MSG_CG_HERO_AWAKEN();

case "MSG_CG_HERO_TITLE_UP":
return Get_MSG_CG_HERO_TITLE_UP();

case "MSG_CG_HERO_CLICK_TALENT":
return Get_MSG_CG_HERO_CLICK_TALENT();

case "MSG_CG_HERO_RESET_TALENT":
return Get_MSG_CG_HERO_RESET_TALENT();

case "MSG_CG_HERO_CHANGE_FOLLOWER":
return Get_MSG_CG_HERO_CHANGE_FOLLOWER();

case "MSG_CG_EQUIP_HERO":
return Get_MSG_CG_EQUIP_HERO();

case "MSG_CG_HERO_STEPS_UP":
return Get_MSG_CG_HERO_STEPS_UP();

case "MSG_CG_HERO_REVERT":
return Get_MSG_CG_HERO_REVERT();

case "MSG_CG_MAIN_HERO_CHANGE":
return Get_MSG_CG_MAIN_HERO_CHANGE();

case "MSG_CG_UPDATE_HERO_POS":
return Get_MSG_CG_UPDATE_HERO_POS();

case "MSG_CG_HERO_POS":
return Get_MSG_CG_HERO_POS();

case "MSG_CG_HERO_GOD_UNLOCK":
return Get_MSG_CG_HERO_GOD_UNLOCK();

case "MSG_CG_HERO_GOD_EQUIP":
return Get_MSG_CG_HERO_GOD_EQUIP();

case "MSG_CG_ONEKEY_HERO_STEPS_UP":
return Get_MSG_CG_ONEKEY_HERO_STEPS_UP();

case "MSG_CG_CAST_SKILL":
return Get_MSG_CG_CAST_SKILL();

case "MSG_CG_CAST_HERO_SKILL":
return Get_MSG_CG_CAST_HERO_SKILL();

case "MSG_CG_CHOOSE_CAMP":
return Get_MSG_CG_CHOOSE_CAMP();

case "MSG_CG_SHOW_CAMP_PANEL_INFO":
return Get_MSG_CG_SHOW_CAMP_PANEL_INFO();

case "MSG_CG_SHOW_CAMP_INFO":
return Get_MSG_CG_SHOW_CAMP_INFO();

case "MSG_CG_SHOW_CAMP_ELECTION_INFO":
return Get_MSG_CG_SHOW_CAMP_ELECTION_INFO();

case "MSG_CG_GET_CAMP_REWARD":
return Get_MSG_CG_GET_CAMP_REWARD();

case "MSG_CG_WORSHIP":
return Get_MSG_CG_WORSHIP();

case "MSG_CG_VOTE":
return Get_MSG_CG_VOTE();

case "MSG_CG_RUN_IN_ELECTION":
return Get_MSG_CG_RUN_IN_ELECTION();

case "MSG_CG_CAMP_GATHER":
return Get_MSG_CG_CAMP_GATHER();

case "MSG_CG_GATHER_DIALOGUE_COMPLETE":
return Get_MSG_CG_GATHER_DIALOGUE_COMPLETE();

case "MSG_CG_GET_STARLEVEL":
return Get_MSG_CG_GET_STARLEVEL();

case "MSG_CG_STAR_LEVELUP":
return Get_MSG_CG_STAR_LEVELUP();

case "MSG_CG_TEAM_TYPE_LIST":
return Get_MSG_CG_TEAM_TYPE_LIST();

case "MSG_CG_CREATE_TEAM":
return Get_MSG_CG_CREATE_TEAM();

case "MSG_CG_JOIN_TEAM":
return Get_MSG_CG_JOIN_TEAM();

case "MSG_CG_QUIT_TEAM":
return Get_MSG_CG_QUIT_TEAM();

case "MSG_CG_KICK_TEAM_MEMBER":
return Get_MSG_CG_KICK_TEAM_MEMBER();

case "MSG_CG_TRANDSFER_CAPTAIN":
return Get_MSG_CG_TRANDSFER_CAPTAIN();

case "MSG_CG_ASK_JOIN_TEAM":
return Get_MSG_CG_ASK_JOIN_TEAM();

case "MSG_CG_INVITE_JOIN_TEAM":
return Get_MSG_CG_INVITE_JOIN_TEAM();

case "MSG_CG_ANSWER_INVITE_JOIN_TEAM":
return Get_MSG_CG_ANSWER_INVITE_JOIN_TEAM();

case "MSG_CG_ASK_FOLLOW_CAPTAIN":
return Get_MSG_CG_ASK_FOLLOW_CAPTAIN();

case "MSG_CG_CHANGE_TEAM_TYPE":
return Get_MSG_CG_CHANGE_TEAM_TYPE();

case "MSG_CG_TEAM_RELIVE_TEAMMEMBER":
return Get_MSG_CG_TEAM_RELIVE_TEAMMEMBER();

case "MSG_CG_NEED_TEAM_HELP":
return Get_MSG_CG_NEED_TEAM_HELP();

case "MSG_CG_RESPONSE_TEAM_HELP":
return Get_MSG_CG_RESPONSE_TEAM_HELP();

case "MSG_CG_RELIVE_HERO":
return Get_MSG_CG_RELIVE_HERO();

case "MSG_CG_TRY_ASK_FOLLOW_CAPTAIN":
return Get_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN();

case "MSG_CG_INVITE_FRIEND_JOIN_TEAM":
return Get_MSG_CG_INVITE_FRIEND_JOIN_TEAM();

case "MSG_CG_QUIT_TEAM_INDUNGEON":
return Get_MSG_CG_QUIT_TEAM_INDUNGEON();

case "MSG_CG_CREATE_DUNGEON":
return Get_MSG_CG_CREATE_DUNGEON();

case "MSG_CG_LEAVE_DUNGEON":
return Get_MSG_CG_LEAVE_DUNGEON();

case "MSG_CG_DUNGEON_STOP_BATTLE":
return Get_MSG_CG_DUNGEON_STOP_BATTLE();

case "MSG_CG_DUNGEON_RESULT":
return Get_MSG_CG_DUNGEON_RESULT();

case "MSG_CG_DUNGEON_BATTLE_DATA":
return Get_MSG_CG_DUNGEON_BATTLE_DATA();

case "MSG_CG_VERIFY_QUIT_DUNGEON":
return Get_MSG_CG_VERIFY_QUIT_DUNGEON();

case "MSG_CG_DUNGEON_SKIP_BATTLE":
return Get_MSG_CG_DUNGEON_SKIP_BATTLE();

case "MSG_CG_DUNGEON_SPEED_UP":
return Get_MSG_CG_DUNGEON_SPEED_UP();

case "MSG_CG_ABSORB_SOULRING":
return Get_MSG_CG_ABSORB_SOULRING();

case "MSG_CG_HELP_ABSORB_SOULRING":
return Get_MSG_CG_HELP_ABSORB_SOULRING();

case "MSG_CG_GET_ABSORBINFO":
return Get_MSG_CG_GET_ABSORBINFO();

case "MSG_CG_CANCEL_ABSORB":
return Get_MSG_CG_CANCEL_ABSORB();

case "MSG_CG_ABSORB_FINISH":
return Get_MSG_CG_ABSORB_FINISH();

case "MSG_CG_GET_HELP_THANKS_LIST":
return Get_MSG_CG_GET_HELP_THANKS_LIST();

case "MSG_CG_THANK_FRIEND":
return Get_MSG_CG_THANK_FRIEND();

case "MSG_CG_ENHANCE_SOULRING":
return Get_MSG_CG_ENHANCE_SOULRING();

case "MSG_CG_GET_All_ABSORBINFO":
return Get_MSG_CG_GET_All_ABSORBINFO();

case "MSG_CG_GET_FRIEND_INFO":
return Get_MSG_CG_GET_FRIEND_INFO();

case "MSG_CG_ONEKEY_ENHANCE_SOULRING":
return Get_MSG_CG_ONEKEY_ENHANCE_SOULRING();

case "MSG_CG_SHOW_HERO_SOULRING":
return Get_MSG_CG_SHOW_HERO_SOULRING();

case "MSG_CG_REPLACE_BETTER_SOULRING":
return Get_MSG_CG_REPLACE_BETTER_SOULRING();

case "MSG_CG_EQUIP_EQUIPMENT":
return Get_MSG_CG_EQUIP_EQUIPMENT();

case "MSG_CG_UPGRADE_EQUIPMENT":
return Get_MSG_CG_UPGRADE_EQUIPMENT();

case "MSG_CG_INJECTION_EQUIPMENT":
return Get_MSG_CG_INJECTION_EQUIPMENT();

case "MSG_CG_EQUIP_BETTER_EQUIPMENT":
return Get_MSG_CG_EQUIP_BETTER_EQUIPMENT();

case "MSG_CG_HERO_NATURE":
return Get_MSG_CG_HERO_NATURE();

case "MSG_CG_GET_HERO_POWER":
return Get_MSG_CG_GET_HERO_POWER();

case "MSG_CG_COUNTER_BUY_COUNT":
return Get_MSG_CG_COUNTER_BUY_COUNT();

case "MSG_CG_GET_SPECIAL_COUNT":
return Get_MSG_CG_GET_SPECIAL_COUNT();

case "MSG_CG_DELEGATION_LIST":
return Get_MSG_CG_DELEGATION_LIST();

case "MSG_CG_DELEGATE_HEROS":
return Get_MSG_CG_DELEGATE_HEROS();

case "MSG_CG_COMPLETE_DELEGATION":
return Get_MSG_CG_COMPLETE_DELEGATION();

case "MSG_CG_DELEGATION_REWARDS":
return Get_MSG_CG_DELEGATION_REWARDS();

case "MSG_CG_REFRESH_DELEGATION":
return Get_MSG_CG_REFRESH_DELEGATION();

case "MSG_CG_BUY_DELEGATION_COUNT":
return Get_MSG_CG_BUY_DELEGATION_COUNT();

case "MSG_CG_HUNTING_INFO":
return Get_MSG_CG_HUNTING_INFO();

case "MSG_CG_HUNTING_SWEEP":
return Get_MSG_CG_HUNTING_SWEEP();

case "MSG_CG_CONTINUE_HUNTING":
return Get_MSG_CG_CONTINUE_HUNTING();

case "MSG_CG_HUNTING_ACTICITY_SWEEP":
return Get_MSG_CG_HUNTING_ACTICITY_SWEEP();

case "MSG_CG_HUNTING_ACTICITY_UNLOCK":
return Get_MSG_CG_HUNTING_ACTICITY_UNLOCK();

case "MSG_CG_INTERGRAL_BOSS_INFO":
return Get_MSG_CG_INTERGRAL_BOSS_INFO();

case "MSG_CG_INTERGRAL_BOSS_KILLINFO":
return Get_MSG_CG_INTERGRAL_BOSS_KILLINFO();

case "MSG_CG_SAVE_DEFEMSIVE":
return Get_MSG_CG_SAVE_DEFEMSIVE();

case "MSG_CG_RESET_ARENA_FIGHT_TIME":
return Get_MSG_CG_RESET_ARENA_FIGHT_TIME();

case "MSG_CG_GET_RANK_LEVEL_REWARD":
return Get_MSG_CG_GET_RANK_LEVEL_REWARD();

case "MSG_CG_GET_ARENA_CHALLENGERS":
return Get_MSG_CG_GET_ARENA_CHALLENGERS();

case "MSG_CG_SHOW_ARENA_RANK_INFO":
return Get_MSG_CG_SHOW_ARENA_RANK_INFO();

case "MSG_CG_SHOW_ARENA_CHALLENGER":
return Get_MSG_CG_SHOW_ARENA_CHALLENGER();

case "MSG_CG_ENTER_ARENA_MAP":
return Get_MSG_CG_ENTER_ARENA_MAP();

case "MSG_CG_VERSUS_PLAYER":
return Get_MSG_CG_VERSUS_PLAYER();

case "MSG_CG_SECRET_AREA_INFO":
return Get_MSG_CG_SECRET_AREA_INFO();

case "MSG_CG_SECRET_AREA_SWEEP":
return Get_MSG_CG_SECRET_AREA_SWEEP();

case "MSG_CG_SECRET_AREA_RANK_INFO":
return Get_MSG_CG_SECRET_AREA_RANK_INFO();

case "MSG_CG_SECRET_AREA_CONT_FIGHT":
return Get_MSG_CG_SECRET_AREA_CONT_FIGHT();

case "MSG_CG_GET_PASSCARD_LEVEL_REWARD":
return Get_MSG_CG_GET_PASSCARD_LEVEL_REWARD();

case "MSG_CG_GET_PASSCARD_DAILY_REWARD":
return Get_MSG_CG_GET_PASSCARD_DAILY_REWARD();

case "MSG_CG_GET_PASSCARD_PANEL_INFO":
return Get_MSG_CG_GET_PASSCARD_PANEL_INFO();

case "MSG_CG_GET_PASSCARD_RECHARGED_LEVEL":
return Get_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL();

case "MSG_CG_GET_PASSCARD_RECHARGED":
return Get_MSG_CG_GET_PASSCARD_RECHARGED();

case "MSG_CG_GET_PASSCARD_TASK_EXP":
return Get_MSG_CG_GET_PASSCARD_TASK_EXP();

case "MSG_CG_DRAW_HERO":
return Get_MSG_CG_DRAW_HERO();

case "MSG_CG_ACTIVATE_HERO_COMBO":
return Get_MSG_CG_ACTIVATE_HERO_COMBO();

case "MSG_CG_CHAPTER_INFO":
return Get_MSG_CG_CHAPTER_INFO();

case "MSG_CG_CHAPTER_REWARD":
return Get_MSG_CG_CHAPTER_REWARD();

case "MSG_CG_CHAPTER_SWEEP":
return Get_MSG_CG_CHAPTER_SWEEP();

case "MSG_CG_CHAPTER_BUY_POWER":
return Get_MSG_CG_CHAPTER_BUY_POWER();

case "MSG_CG_CHAPTER_NEXT_PAGE":
return Get_MSG_CG_CHAPTER_NEXT_PAGE();

case "MSG_CG_BENEFIT_INFO":
return Get_MSG_CG_BENEFIT_INFO();

case "MSG_CG_BENEFIT_SWEEP":
return Get_MSG_CG_BENEFIT_SWEEP();

case "MSG_CG_GOD_HERO_INFO":
return Get_MSG_CG_GOD_HERO_INFO();

case "MSG_CG_GOD_PATH_BUY_POWER":
return Get_MSG_CG_GOD_PATH_BUY_POWER();

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_START":
return Get_MSG_CG_GOD_PATH_SEVEN_FIGHT_START();

case "MSG_CG_GOD_PATH_USE_ITEM":
return Get_MSG_CG_GOD_PATH_USE_ITEM();

case "MSG_CG_GOD_PATH_TRAIN_BODY_BUY":
return Get_MSG_CG_GOD_PATH_TRAIN_BODY_BUY();

case "MSG_CG_GOD_PATH_TRAIN_BODY":
return Get_MSG_CG_GOD_PATH_TRAIN_BODY();

case "MSG_CG_GOD_FINISH_STAGE_TASK":
return Get_MSG_CG_GOD_FINISH_STAGE_TASK();

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE":
return Get_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE();

case "MSG_CG_GOD_PATH_BUY_OCEAN_HEART":
return Get_MSG_CG_GOD_PATH_BUY_OCEAN_HEART();

case "MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART":
return Get_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART();

case "MSG_CG_GOD_PATH_OCEAN_HEART_DRAW":
return Get_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW();

case "MSG_CG_GOD_PATH_BUY_TRIDENT":
return Get_MSG_CG_GOD_PATH_BUY_TRIDENT();

case "MSG_CG_GOD_PATH_USE_TRIDENT":
return Get_MSG_CG_GOD_PATH_USE_TRIDENT();

case "MSG_CG_GOD_PATH_TRIDENT_RESULT":
return Get_MSG_CG_GOD_PATH_TRIDENT_RESULT();

case "MSG_CG_GOD_PATH_PUSH_TRIDENT":
return Get_MSG_CG_GOD_PATH_PUSH_TRIDENT();

case "MSG_CG_GOD_PATH_LIGHT_PUZZLE":
return Get_MSG_CG_GOD_PATH_LIGHT_PUZZLE();

case "MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP":
return Get_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP();

case "MSG_CG_GOD_PATH_HEIGHT_ROCK":
return Get_MSG_CG_GOD_PATH_HEIGHT_ROCK();

case "MSG_CG_GOD_PATH_HEIGHT_USE_ITEM":
return Get_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM();

case "MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM":
return Get_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM();

case "MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD":
return Get_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD();

case "MSG_CG_GOD_PATH_HEIGHT_GET_REWARD":
return Get_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD();

case "MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO":
return Get_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO();

case "MSG_CG_WELFARE_TRIGGER_STATE":
return Get_MSG_CG_WELFARE_TRIGGER_STATE();

case "MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE":
return Get_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE();

case "MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD":
return Get_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD();

case "MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD":
return Get_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD();

case "MSG_CG_ENTER_CROSS_BATTLE_MAP":
return Get_MSG_CG_ENTER_CROSS_BATTLE_MAP();

case "MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER":
return Get_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER();

case "MSG_CG_SHOW_CROSS_BATTLE_FINALS":
return Get_MSG_CG_SHOW_CROSS_BATTLE_FINALS();

case "MSG_CG_SHOW_CROSS_LEADER_INFO":
return Get_MSG_CG_SHOW_CROSS_LEADER_INFO();

case "MSG_CG_UPDATE_CROSS_QUEUE":
return Get_MSG_CG_UPDATE_CROSS_QUEUE();

case "MSG_CG_GET_CROSS_VIDEO":
return Get_MSG_CG_GET_CROSS_VIDEO();

case "MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD":
return Get_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD();

case "MSG_CG_GET_GUESSING_INFO":
return Get_MSG_CG_GET_GUESSING_INFO();

case "MSG_CG_CROSS_GUESSING_CHOOSE":
return Get_MSG_CG_CROSS_GUESSING_CHOOSE();

case "MSG_CG_GET_WISHPOOL_UPDATE":
return Get_MSG_CG_GET_WISHPOOL_UPDATE();

case "MSG_CG_USINIG_WISHPOOL":
return Get_MSG_CG_USINIG_WISHPOOL();

case "MSG_CG_CAMPBUILD_GO":
return Get_MSG_CG_CAMPBUILD_GO();

case "MSG_CG_BUY_CAMPBUILD_GO_COUNT":
return Get_MSG_CG_BUY_CAMPBUILD_GO_COUNT();

case "MSG_CG_CAMPBUILD_RANK_LIST":
return Get_MSG_CG_CAMPBUILD_RANK_LIST();

case "MSG_CG_OPEN_CAMPBUILD_BOX":
return Get_MSG_CG_OPEN_CAMPBUILD_BOX();

case "MSG_CG_GET_CAMPBUILD_INFO":
return Get_MSG_CG_GET_CAMPBUILD_INFO();

case "MSG_CG_GET_CAMPBATTLE_INFO":
return Get_MSG_CG_GET_CAMPBATTLE_INFO();

case "MSG_CG_GET_FORT_INFO":
return Get_MSG_CG_GET_FORT_INFO();

case "MSG_CG_GET_CAMPBATTLE_RANK_LIST":
return Get_MSG_CG_GET_CAMPBATTLE_RANK_LIST();

case "MSG_CG_CAMP_CREATE_DUNGEON":
return Get_MSG_CG_CAMP_CREATE_DUNGEON();

case "MSG_CG_OPEN_CAMP_BOX":
return Get_MSG_CG_OPEN_CAMP_BOX();

case "MSG_CG_CHECK_IN_BATTLE_RANK":
return Get_MSG_CG_CHECK_IN_BATTLE_RANK();

case "MSG_CG_USE_NATURE_ITEM":
return Get_MSG_CG_USE_NATURE_ITEM();

case "MSG_CG_UPDATE_DEFENSIVE_QUEUE":
return Get_MSG_CG_UPDATE_DEFENSIVE_QUEUE();

case "MSG_CG_GIVEUP_FORT":
return Get_MSG_CG_GIVEUP_FORT();

case "MSG_CG_HOLD_FORT":
return Get_MSG_CG_HOLD_FORT();

case "MSG_CG_GET_CAMPBATTLE_ANNOUNCE":
return Get_MSG_CG_GET_CAMPBATTLE_ANNOUNCE();

case "MSG_CG_TOWER_INFO":
return Get_MSG_CG_TOWER_INFO();

case "MSG_CG_TOWER_REWARD":
return Get_MSG_CG_TOWER_REWARD();

case "MSG_CG_TOWER_EXECUTE_TASK":
return Get_MSG_CG_TOWER_EXECUTE_TASK();

case "MSG_CG_TOWER_SELECT_BUFF":
return Get_MSG_CG_TOWER_SELECT_BUFF();

case "MSG_CG_TOWER_BUFF":
return Get_MSG_CG_TOWER_BUFF();

case "MSG_CG_UPDATE_TOWER_HERO_POS":
return Get_MSG_CG_UPDATE_TOWER_HERO_POS();

case "MSG_CG_TOWER_HERO_REVIVE":
return Get_MSG_CG_TOWER_HERO_REVIVE();

case "MSG_CG_TOWER_SHOP_ITEM":
return Get_MSG_CG_TOWER_SHOP_ITEM();

case "MSG_CG_GET_RANK_LIST_BY_TYPE":
return Get_MSG_CG_GET_RANK_LIST_BY_TYPE();

case "MSG_CG_RANK_REWARD_LIST":
return Get_MSG_CG_RANK_REWARD_LIST();

case "MSG_CG_GET_RANK_REWARD":
return Get_MSG_CG_GET_RANK_REWARD();

case "MSG_CG_TRANSFER_ENTER_MAP":
return Get_MSG_CG_TRANSFER_ENTER_MAP();

case "MSG_CG_ONHOOK_INFO":
return Get_MSG_CG_ONHOOK_INFO();

case "MSG_CG_ONHOOK_GET_REWARD":
return Get_MSG_CG_ONHOOK_GET_REWARD();

case "MSG_CG_PUSHFIGURE_FINISHTASK":
return Get_MSG_CG_PUSHFIGURE_FINISHTASK();

case "MSG_CG_OPEN_RESONANCE_GRID":
return Get_MSG_CG_OPEN_RESONANCE_GRID();

case "MSG_CG_ADD_RESONANCE":
return Get_MSG_CG_ADD_RESONANCE();

case "MSG_CG_SUB_RESONANCE":
return Get_MSG_CG_SUB_RESONANCE();

case "MSG_CG_RESONANCE_LEVEL_UP":
return Get_MSG_CG_RESONANCE_LEVEL_UP();

case "MSG_CG_GIFT_CODE_REWARD":
return Get_MSG_CG_GIFT_CODE_REWARD();

case "MSG_CG_CHECK_CODE_UNIQUE":
return Get_MSG_CG_CHECK_CODE_UNIQUE();

case "MSG_CG_BROTHERS_INVITE":
return Get_MSG_CG_BROTHERS_INVITE();

case "MSG_CG_BROTHERS_RESPONSE":
return Get_MSG_CG_BROTHERS_RESPONSE();

case "MSG_CG_BROTHERS_REMOVE":
return Get_MSG_CG_BROTHERS_REMOVE();

case "MSG_CG_FRIEND_RESPONSE":
return Get_MSG_CG_FRIEND_RESPONSE();

case "MSG_CG_ONEKEY_IGNORE_INVITER":
return Get_MSG_CG_ONEKEY_IGNORE_INVITER();

case "MSG_CG_SHOVEL_GAME_REWARDS":
return Get_MSG_CG_SHOVEL_GAME_REWARDS();

case "MSG_CG_SHOVEL_GAME_START":
return Get_MSG_CG_SHOVEL_GAME_START();

case "MSG_CG_LIGHT_TREASURE_PUZZLE":
return Get_MSG_CG_LIGHT_TREASURE_PUZZLE();

case "MSG_CG_TREASURE_FLY_START":
return Get_MSG_CG_TREASURE_FLY_START();

case "MSG_CG_TREASURE_FLY_DONE":
return Get_MSG_CG_TREASURE_FLY_DONE();

case "MSG_CG_LOOK_PUZZLE_INFO":
return Get_MSG_CG_LOOK_PUZZLE_INFO();

case "MSG_CG_CONTRIBUTION_INFO":
return Get_MSG_CG_CONTRIBUTION_INFO();

case "MSG_CG_GET_CONTRIBUTION_REWARD":
return Get_MSG_CG_GET_CONTRIBUTION_REWARD();

case "MSG_CG_GET_THEMEPASS_REWARD":
return Get_MSG_CG_GET_THEMEPASS_REWARD();

case "MSG_CG_THEMEBOSS_DUNGEON":
return Get_MSG_CG_THEMEBOSS_DUNGEON();

case "MSG_CG_GET_THEMEBOSS_REWARD":
return Get_MSG_CG_GET_THEMEBOSS_REWARD();


default:
return null;
}
}
public object RouteDeserialize(string className,MemoryStream stream)
{
switch (className)
{
case "MSG_CG_CHARACTER_LIST":
return Deserialize_MSG_CG_CHARACTER_LIST(stream);

case "MSG_CG_CREATE_CHARACTER":
return Deserialize_MSG_CG_CREATE_CHARACTER(stream);

case "MSG_CG_TO_ZONE":
return Deserialize_MSG_CG_TO_ZONE(stream);

case "MSG_CG_MAP_LOADING_DONE":
return Deserialize_MSG_CG_MAP_LOADING_DONE(stream);

case "MSG_CG_HEARTBEAT":
return Deserialize_MSG_CG_HEARTBEAT(stream);

case "MSG_CG_SHIP_STEP":
return Deserialize_MSG_CG_SHIP_STEP(stream);

case "MSG_CG_CHARACTER_MOVE":
return Deserialize_MSG_CG_CHARACTER_MOVE(stream);

case "MSG_CG_MOVE_ZONE":
return Deserialize_MSG_CG_MOVE_ZONE(stream);

case "MSG_CG_AUTOPATHFINDING":
return Deserialize_MSG_CG_AUTOPATHFINDING(stream);

case "MSG_CG_GEOGRAPHY":
return Deserialize_MSG_CG_GEOGRAPHY(stream);

case "MSG_CG_RECONNECT_LOGIN":
return Deserialize_MSG_CG_RECONNECT_LOGIN(stream);

case "MSG_CG_CROSS_PORTAL":
return Deserialize_MSG_CG_CROSS_PORTAL(stream);

case "MSG_CG_GET_BLOWFISHKEY":
return Deserialize_MSG_CG_GET_BLOWFISHKEY(stream);

case "MSG_CG_SUGGEST":
return Deserialize_MSG_CG_SUGGEST(stream);

case "MSG_CG_LOGOUT":
return Deserialize_MSG_CG_LOGOUT(stream);

case "MSG_CG_SAVE_GUIDE_ID":
return Deserialize_MSG_CG_SAVE_GUIDE_ID(stream);

case "MSG_CG_SAVE_MAIN_LINE_ID":
return Deserialize_MSG_CG_SAVE_MAIN_LINE_ID(stream);

case "MSG_CG_SAVE_GAME_COMMENT":
return Deserialize_MSG_CG_SAVE_GAME_COMMENT(stream);

case "MSG_CG_CHANGE_CHANNEL":
return Deserialize_MSG_CG_CHANGE_CHANNEL(stream);

case "MSG_CG_LOGIN":
return Deserialize_MSG_CG_LOGIN(stream);

case "MSG_CG_ITEM_USE":
return Deserialize_MSG_CG_ITEM_USE(stream);

case "MSG_CG_ITEM_SELL":
return Deserialize_MSG_CG_ITEM_SELL(stream);

case "MSG_CG_ITEM_BUY":
return Deserialize_MSG_CG_ITEM_BUY(stream);

case "MSG_CG_USE_FIREWORKS":
return Deserialize_MSG_CG_USE_FIREWORKS(stream);

case "MSG_CG_ITEM_ID_NUM":
return Deserialize_MSG_CG_ITEM_ID_NUM(stream);

case "MSG_CG_ITEM_COMPOSE":
return Deserialize_MSG_CG_ITEM_COMPOSE(stream);

case "MSG_CG_ITEM_RESOLVE":
return Deserialize_MSG_CG_ITEM_RESOLVE(stream);

case "MSG_CG_SMELT_SOULBONE":
return Deserialize_MSG_CG_SMELT_SOULBONE(stream);

case "MSG_CG_SOULBONE":
return Deserialize_MSG_CG_SOULBONE(stream);

case "MSG_CG_EQUIP_SOULBONE":
return Deserialize_MSG_CG_EQUIP_SOULBONE(stream);

case "MSG_CG_ITEM_FORGE":
return Deserialize_MSG_CG_ITEM_FORGE(stream);

case "MSG_CG_BAGSPACE_INC":
return Deserialize_MSG_CG_BAGSPACE_INC(stream);

case "MSG_CG_ITEM_BATCH_RESOLVE":
return Deserialize_MSG_CG_ITEM_BATCH_RESOLVE(stream);

case "MSG_CG_ITEM_USE_BATCH":
return Deserialize_MSG_CG_ITEM_USE_BATCH(stream);

case "MSG_CG_ITEM_USER_INFO":
return Deserialize_MSG_CG_ITEM_USER_INFO(stream);

case "MSG_CG_RECEIVE_ITEM":
return Deserialize_MSG_CG_RECEIVE_ITEM(stream);

case "MSG_CG_EMAIL_READ":
return Deserialize_MSG_CG_EMAIL_READ(stream);

case "MSG_CG_PICKUP_ATTACHMENT":
return Deserialize_MSG_CG_PICKUP_ATTACHMENT(stream);

case "MSG_CG_EMAIL_OPENE_BOX":
return Deserialize_MSG_CG_EMAIL_OPENE_BOX(stream);

case "MSG_CG_SHOP_INFO":
return Deserialize_MSG_CG_SHOP_INFO(stream);

case "MSG_CG_SHOP_BUY_ITEM":
return Deserialize_MSG_CG_SHOP_BUY_ITEM(stream);

case "MSG_CG_SHOP_REFRESH":
return Deserialize_MSG_CG_SHOP_REFRESH(stream);

case "MSG_CG_SHOP_SOULBONE_BONUS":
return Deserialize_MSG_CG_SHOP_SOULBONE_BONUS(stream);

case "MSG_CG_SHOP_SOULBONE_REWARD":
return Deserialize_MSG_CG_SHOP_SOULBONE_REWARD(stream);

case "MSG_CG_BUY_SHOP_ITEM":
return Deserialize_MSG_CG_BUY_SHOP_ITEM(stream);

case "MSG_CG_SAVE_ORDER":
return Deserialize_MSG_CG_SAVE_ORDER(stream);

case "MSG_CG_GET_RECHARGE_HISTORY":
return Deserialize_MSG_CG_GET_RECHARGE_HISTORY(stream);

case "MSG_CG_DELETE_RECHARGE_HISTORY":
return Deserialize_MSG_CG_DELETE_RECHARGE_HISTORY(stream);

case "MSG_CG_DEBUG_RECHARGE":
return Deserialize_MSG_CG_DEBUG_RECHARGE(stream);

case "MSG_CG_BUY_RECHARGE_GIFT":
return Deserialize_MSG_CG_BUY_RECHARGE_GIFT(stream);

case "MSG_CG_RECEIVE_RECHARGE_REWARD":
return Deserialize_MSG_CG_RECEIVE_RECHARGE_REWARD(stream);

case "MSG_CG_USE_RECHARGE_TOKEN":
return Deserialize_MSG_CG_USE_RECHARGE_TOKEN(stream);

case "MSG_CG_GET_ORDER_ID":
return Deserialize_MSG_CG_GET_ORDER_ID(stream);

case "MSG_CG_FRIEND_RECOMMEND":
return Deserialize_MSG_CG_FRIEND_RECOMMEND(stream);

case "MSG_CG_FRIEND_SEARCH":
return Deserialize_MSG_CG_FRIEND_SEARCH(stream);

case "MSG_CG_FRIEND_ADD":
return Deserialize_MSG_CG_FRIEND_ADD(stream);

case "MSG_CG_FRIEND_DELETE":
return Deserialize_MSG_CG_FRIEND_DELETE(stream);

case "MSG_CG_FRIEND_RECENT_LIST":
return Deserialize_MSG_CG_FRIEND_RECENT_LIST(stream);

case "MSG_CG_FRIEND_BLACK_LIST":
return Deserialize_MSG_CG_FRIEND_BLACK_LIST(stream);

case "MSG_CG_FRIEND_LIST":
return Deserialize_MSG_CG_FRIEND_LIST(stream);

case "MSG_CG_FRIEND_BLACK_ADD":
return Deserialize_MSG_CG_FRIEND_BLACK_ADD(stream);

case "MSG_CG_FRIEND_BLACK_DEL":
return Deserialize_MSG_CG_FRIEND_BLACK_DEL(stream);

case "MSG_CG_FRIEND_HEART_GIVE":
return Deserialize_MSG_CG_FRIEND_HEART_GIVE(stream);

case "MSG_CG_FRIEND_HEART_COUNT_BUY":
return Deserialize_MSG_CG_FRIEND_HEART_COUNT_BUY(stream);

case "MSG_CG_REPAY_FRIENDS_HEART":
return Deserialize_MSG_CG_REPAY_FRIENDS_HEART(stream);

case "MSG_CG_CREATE_GUILD":
return Deserialize_MSG_CG_CREATE_GUILD(stream);

case "MSG_CG_CHAT_REPORT":
return Deserialize_MSG_CG_CHAT_REPORT(stream);

case "MSG_CG_NEARBY_EMOJI":
return Deserialize_MSG_CG_NEARBY_EMOJI(stream);

case "MSG_CG_TIP_OFF":
return Deserialize_MSG_CG_TIP_OFF(stream);

case "MSG_CG_ACTIVITY_CHAT_BUBBLE":
return Deserialize_MSG_CG_ACTIVITY_CHAT_BUBBLE(stream);

case "MSG_CG_USE_CHAT_TRUMPET":
return Deserialize_MSG_CG_USE_CHAT_TRUMPET(stream);

case "MSG_CG_CHAT":
return Deserialize_MSG_CG_CHAT(stream);

case "MSG_CG_CHECK_CHATLIMIT":
return Deserialize_MSG_CG_CHECK_CHATLIMIT(stream);

case "MSG_CG_BUY_TRUMPET":
return Deserialize_MSG_CG_BUY_TRUMPET(stream);

case "MSG_CG_CLEAR_BUBBLE_REDPOINT":
return Deserialize_MSG_CG_CLEAR_BUBBLE_REDPOINT(stream);

case "MSG_CG_TASK_COMPLETE":
return Deserialize_MSG_CG_TASK_COMPLETE(stream);

case "MSG_CG_TASK_COLLECT":
return Deserialize_MSG_CG_TASK_COLLECT(stream);

case "MSG_CG_TASK_SELECT":
return Deserialize_MSG_CG_TASK_SELECT(stream);

case "MSG_CG_TASKFLY_FLY_DONE":
return Deserialize_MSG_CG_TASKFLY_FLY_DONE(stream);

case "MSG_CG_TASKFLY_STARTPATHFINDING":
return Deserialize_MSG_CG_TASKFLY_STARTPATHFINDING(stream);

case "MSG_CG_TASK_MAKE":
return Deserialize_MSG_CG_TASK_MAKE(stream);

case "MSG_CG_OPENE_EMAIL_TASK":
return Deserialize_MSG_CG_OPENE_EMAIL_TASK(stream);

case "MSG_CG_ACTIVITY_COMPLETE":
return Deserialize_MSG_CG_ACTIVITY_COMPLETE(stream);

case "MSG_CG_ACTIVITY_TYPE_COMPLETE":
return Deserialize_MSG_CG_ACTIVITY_TYPE_COMPLETE(stream);

case "MSG_CG_ACTIVITY_RELATED_COMPLETE":
return Deserialize_MSG_CG_ACTIVITY_RELATED_COMPLETE(stream);

case "MSG_CG_SHOW_PLAYER":
return Deserialize_MSG_CG_SHOW_PLAYER(stream);

case "MSG_CG_CHANGE_NAME":
return Deserialize_MSG_CG_CHANGE_NAME(stream);

case "MSG_CG_SHOW_FACEICON":
return Deserialize_MSG_CG_SHOW_FACEICON(stream);

case "MSG_CG_SHOW_FACEJPG":
return Deserialize_MSG_CG_SHOW_FACEJPG(stream);

case "MSG_CG_SET_SEX":
return Deserialize_MSG_CG_SET_SEX(stream);

case "MSG_CG_SET_BIRTHDAY":
return Deserialize_MSG_CG_SET_BIRTHDAY(stream);

case "MSG_CG_SET_SIGNATURE":
return Deserialize_MSG_CG_SET_SIGNATURE(stream);

case "MSG_CG_SHOW_VOICE":
return Deserialize_MSG_CG_SHOW_VOICE(stream);

case "MSG_CG_PRESENT_GIFT":
return Deserialize_MSG_CG_PRESENT_GIFT(stream);

case "MSG_CG_GET_GIFTRECORD":
return Deserialize_MSG_CG_GET_GIFTRECORD(stream);

case "MSG_CG_SET_SOCIAL_NUM":
return Deserialize_MSG_CG_SET_SOCIAL_NUM(stream);

case "MSG_CG_GET_SOCIAL_NUM":
return Deserialize_MSG_CG_GET_SOCIAL_NUM(stream);

case "MSG_CG_SHOW_CAREER":
return Deserialize_MSG_CG_SHOW_CAREER(stream);

case "MSG_CG_GET_RANKING_FRIEND_LIST":
return Deserialize_MSG_CG_GET_RANKING_FRIEND_LIST(stream);

case "MSG_CG_GET_RANKING_ALL_LIST":
return Deserialize_MSG_CG_GET_RANKING_ALL_LIST(stream);

case "MSG_CG_GET_RANKING_NEARBY_LIST":
return Deserialize_MSG_CG_GET_RANKING_NEARBY_LIST(stream);

case "MSG_CG_CHANGE_TITLE":
return Deserialize_MSG_CG_CHANGE_TITLE(stream);

case "MSG_CG_TITLE_CONDITION_COUNT":
return Deserialize_MSG_CG_TITLE_CONDITION_COUNT(stream);

case "MSG_CG_LOOK_TITLE":
return Deserialize_MSG_CG_LOOK_TITLE(stream);

case "MSG_CG_UPLOAD_PHOTO":
return Deserialize_MSG_CG_UPLOAD_PHOTO(stream);

case "MSG_CG_REMOVE_PHOTO":
return Deserialize_MSG_CG_REMOVE_PHOTO(stream);

case "MSG_CG_PHOTO_LIST":
return Deserialize_MSG_CG_PHOTO_LIST(stream);

case "MSG_CG_POP_RANK":
return Deserialize_MSG_CG_POP_RANK(stream);

case "MSG_CG_QUESTION":
return Deserialize_MSG_CG_QUESTION(stream);

case "MSG_CG_QUESTIONNAIRE":
return Deserialize_MSG_CG_QUESTIONNAIRE(stream);

case "MSG_CG_DAILY_QUESTION_COUNTER":
return Deserialize_MSG_CG_DAILY_QUESTION_COUNTER(stream);

case "MSG_CG_DAILY_QUESTION_REWARD":
return Deserialize_MSG_CG_DAILY_QUESTION_REWARD(stream);

case "MSG_CG_RADIO_GET_ALL_ANCHOR_RANK":
return Deserialize_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK(stream);

case "MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK":
return Deserialize_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK(stream);

case "MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK":
return Deserialize_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK(stream);

case "MSG_CG_RADIO_GET_CONTRIBUTION_REWARD":
return Deserialize_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD(stream);

case "MSG_CG_RADIO_GIVE_GIFT":
return Deserialize_MSG_CG_RADIO_GIVE_GIFT(stream);

case "MSG_CG_RADIO_ENTER":
return Deserialize_MSG_CG_RADIO_ENTER(stream);

case "MSG_CG_RADIO_LEAVE":
return Deserialize_MSG_CG_RADIO_LEAVE(stream);

case "MSG_CG_CALL_PET":
return Deserialize_MSG_CG_CALL_PET(stream);

case "MSG_CG_RECALL_PET":
return Deserialize_MSG_CG_RECALL_PET(stream);

case "MSG_CG_CALL_HERO":
return Deserialize_MSG_CG_CALL_HERO(stream);

case "MSG_CG_RECALL_HERO":
return Deserialize_MSG_CG_RECALL_HERO(stream);

case "MSG_CG_HERO_LEVEL_UP":
return Deserialize_MSG_CG_HERO_LEVEL_UP(stream);

case "MSG_CG_HERO_AWAKEN":
return Deserialize_MSG_CG_HERO_AWAKEN(stream);

case "MSG_CG_HERO_TITLE_UP":
return Deserialize_MSG_CG_HERO_TITLE_UP(stream);

case "MSG_CG_HERO_CLICK_TALENT":
return Deserialize_MSG_CG_HERO_CLICK_TALENT(stream);

case "MSG_CG_HERO_RESET_TALENT":
return Deserialize_MSG_CG_HERO_RESET_TALENT(stream);

case "MSG_CG_HERO_CHANGE_FOLLOWER":
return Deserialize_MSG_CG_HERO_CHANGE_FOLLOWER(stream);

case "MSG_CG_EQUIP_HERO":
return Deserialize_MSG_CG_EQUIP_HERO(stream);

case "MSG_CG_HERO_STEPS_UP":
return Deserialize_MSG_CG_HERO_STEPS_UP(stream);

case "MSG_CG_HERO_REVERT":
return Deserialize_MSG_CG_HERO_REVERT(stream);

case "MSG_CG_MAIN_HERO_CHANGE":
return Deserialize_MSG_CG_MAIN_HERO_CHANGE(stream);

case "MSG_CG_UPDATE_HERO_POS":
return Deserialize_MSG_CG_UPDATE_HERO_POS(stream);

case "MSG_CG_HERO_POS":
return Deserialize_MSG_CG_HERO_POS(stream);

case "MSG_CG_HERO_GOD_UNLOCK":
return Deserialize_MSG_CG_HERO_GOD_UNLOCK(stream);

case "MSG_CG_HERO_GOD_EQUIP":
return Deserialize_MSG_CG_HERO_GOD_EQUIP(stream);

case "MSG_CG_ONEKEY_HERO_STEPS_UP":
return Deserialize_MSG_CG_ONEKEY_HERO_STEPS_UP(stream);

case "MSG_CG_CAST_SKILL":
return Deserialize_MSG_CG_CAST_SKILL(stream);

case "MSG_CG_CAST_HERO_SKILL":
return Deserialize_MSG_CG_CAST_HERO_SKILL(stream);

case "MSG_CG_CHOOSE_CAMP":
return Deserialize_MSG_CG_CHOOSE_CAMP(stream);

case "MSG_CG_SHOW_CAMP_PANEL_INFO":
return Deserialize_MSG_CG_SHOW_CAMP_PANEL_INFO(stream);

case "MSG_CG_SHOW_CAMP_INFO":
return Deserialize_MSG_CG_SHOW_CAMP_INFO(stream);

case "MSG_CG_SHOW_CAMP_ELECTION_INFO":
return Deserialize_MSG_CG_SHOW_CAMP_ELECTION_INFO(stream);

case "MSG_CG_GET_CAMP_REWARD":
return Deserialize_MSG_CG_GET_CAMP_REWARD(stream);

case "MSG_CG_WORSHIP":
return Deserialize_MSG_CG_WORSHIP(stream);

case "MSG_CG_VOTE":
return Deserialize_MSG_CG_VOTE(stream);

case "MSG_CG_RUN_IN_ELECTION":
return Deserialize_MSG_CG_RUN_IN_ELECTION(stream);

case "MSG_CG_CAMP_GATHER":
return Deserialize_MSG_CG_CAMP_GATHER(stream);

case "MSG_CG_GATHER_DIALOGUE_COMPLETE":
return Deserialize_MSG_CG_GATHER_DIALOGUE_COMPLETE(stream);

case "MSG_CG_GET_STARLEVEL":
return Deserialize_MSG_CG_GET_STARLEVEL(stream);

case "MSG_CG_STAR_LEVELUP":
return Deserialize_MSG_CG_STAR_LEVELUP(stream);

case "MSG_CG_TEAM_TYPE_LIST":
return Deserialize_MSG_CG_TEAM_TYPE_LIST(stream);

case "MSG_CG_CREATE_TEAM":
return Deserialize_MSG_CG_CREATE_TEAM(stream);

case "MSG_CG_JOIN_TEAM":
return Deserialize_MSG_CG_JOIN_TEAM(stream);

case "MSG_CG_QUIT_TEAM":
return Deserialize_MSG_CG_QUIT_TEAM(stream);

case "MSG_CG_KICK_TEAM_MEMBER":
return Deserialize_MSG_CG_KICK_TEAM_MEMBER(stream);

case "MSG_CG_TRANDSFER_CAPTAIN":
return Deserialize_MSG_CG_TRANDSFER_CAPTAIN(stream);

case "MSG_CG_ASK_JOIN_TEAM":
return Deserialize_MSG_CG_ASK_JOIN_TEAM(stream);

case "MSG_CG_INVITE_JOIN_TEAM":
return Deserialize_MSG_CG_INVITE_JOIN_TEAM(stream);

case "MSG_CG_ANSWER_INVITE_JOIN_TEAM":
return Deserialize_MSG_CG_ANSWER_INVITE_JOIN_TEAM(stream);

case "MSG_CG_ASK_FOLLOW_CAPTAIN":
return Deserialize_MSG_CG_ASK_FOLLOW_CAPTAIN(stream);

case "MSG_CG_CHANGE_TEAM_TYPE":
return Deserialize_MSG_CG_CHANGE_TEAM_TYPE(stream);

case "MSG_CG_TEAM_RELIVE_TEAMMEMBER":
return Deserialize_MSG_CG_TEAM_RELIVE_TEAMMEMBER(stream);

case "MSG_CG_NEED_TEAM_HELP":
return Deserialize_MSG_CG_NEED_TEAM_HELP(stream);

case "MSG_CG_RESPONSE_TEAM_HELP":
return Deserialize_MSG_CG_RESPONSE_TEAM_HELP(stream);

case "MSG_CG_RELIVE_HERO":
return Deserialize_MSG_CG_RELIVE_HERO(stream);

case "MSG_CG_TRY_ASK_FOLLOW_CAPTAIN":
return Deserialize_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN(stream);

case "MSG_CG_INVITE_FRIEND_JOIN_TEAM":
return Deserialize_MSG_CG_INVITE_FRIEND_JOIN_TEAM(stream);

case "MSG_CG_QUIT_TEAM_INDUNGEON":
return Deserialize_MSG_CG_QUIT_TEAM_INDUNGEON(stream);

case "MSG_CG_CREATE_DUNGEON":
return Deserialize_MSG_CG_CREATE_DUNGEON(stream);

case "MSG_CG_LEAVE_DUNGEON":
return Deserialize_MSG_CG_LEAVE_DUNGEON(stream);

case "MSG_CG_DUNGEON_STOP_BATTLE":
return Deserialize_MSG_CG_DUNGEON_STOP_BATTLE(stream);

case "MSG_CG_DUNGEON_RESULT":
return Deserialize_MSG_CG_DUNGEON_RESULT(stream);

case "MSG_CG_DUNGEON_BATTLE_DATA":
return Deserialize_MSG_CG_DUNGEON_BATTLE_DATA(stream);

case "MSG_CG_VERIFY_QUIT_DUNGEON":
return Deserialize_MSG_CG_VERIFY_QUIT_DUNGEON(stream);

case "MSG_CG_DUNGEON_SKIP_BATTLE":
return Deserialize_MSG_CG_DUNGEON_SKIP_BATTLE(stream);

case "MSG_CG_DUNGEON_SPEED_UP":
return Deserialize_MSG_CG_DUNGEON_SPEED_UP(stream);

case "MSG_CG_ABSORB_SOULRING":
return Deserialize_MSG_CG_ABSORB_SOULRING(stream);

case "MSG_CG_HELP_ABSORB_SOULRING":
return Deserialize_MSG_CG_HELP_ABSORB_SOULRING(stream);

case "MSG_CG_GET_ABSORBINFO":
return Deserialize_MSG_CG_GET_ABSORBINFO(stream);

case "MSG_CG_CANCEL_ABSORB":
return Deserialize_MSG_CG_CANCEL_ABSORB(stream);

case "MSG_CG_ABSORB_FINISH":
return Deserialize_MSG_CG_ABSORB_FINISH(stream);

case "MSG_CG_GET_HELP_THANKS_LIST":
return Deserialize_MSG_CG_GET_HELP_THANKS_LIST(stream);

case "MSG_CG_THANK_FRIEND":
return Deserialize_MSG_CG_THANK_FRIEND(stream);

case "MSG_CG_ENHANCE_SOULRING":
return Deserialize_MSG_CG_ENHANCE_SOULRING(stream);

case "MSG_CG_GET_All_ABSORBINFO":
return Deserialize_MSG_CG_GET_All_ABSORBINFO(stream);

case "MSG_CG_GET_FRIEND_INFO":
return Deserialize_MSG_CG_GET_FRIEND_INFO(stream);

case "MSG_CG_ONEKEY_ENHANCE_SOULRING":
return Deserialize_MSG_CG_ONEKEY_ENHANCE_SOULRING(stream);

case "MSG_CG_SHOW_HERO_SOULRING":
return Deserialize_MSG_CG_SHOW_HERO_SOULRING(stream);

case "MSG_CG_REPLACE_BETTER_SOULRING":
return Deserialize_MSG_CG_REPLACE_BETTER_SOULRING(stream);

case "MSG_CG_EQUIP_EQUIPMENT":
return Deserialize_MSG_CG_EQUIP_EQUIPMENT(stream);

case "MSG_CG_UPGRADE_EQUIPMENT":
return Deserialize_MSG_CG_UPGRADE_EQUIPMENT(stream);

case "MSG_CG_INJECTION_EQUIPMENT":
return Deserialize_MSG_CG_INJECTION_EQUIPMENT(stream);

case "MSG_CG_EQUIP_BETTER_EQUIPMENT":
return Deserialize_MSG_CG_EQUIP_BETTER_EQUIPMENT(stream);

case "MSG_CG_HERO_NATURE":
return Deserialize_MSG_CG_HERO_NATURE(stream);

case "MSG_CG_GET_HERO_POWER":
return Deserialize_MSG_CG_GET_HERO_POWER(stream);

case "MSG_CG_COUNTER_BUY_COUNT":
return Deserialize_MSG_CG_COUNTER_BUY_COUNT(stream);

case "MSG_CG_GET_SPECIAL_COUNT":
return Deserialize_MSG_CG_GET_SPECIAL_COUNT(stream);

case "MSG_CG_DELEGATION_LIST":
return Deserialize_MSG_CG_DELEGATION_LIST(stream);

case "MSG_CG_DELEGATE_HEROS":
return Deserialize_MSG_CG_DELEGATE_HEROS(stream);

case "MSG_CG_COMPLETE_DELEGATION":
return Deserialize_MSG_CG_COMPLETE_DELEGATION(stream);

case "MSG_CG_DELEGATION_REWARDS":
return Deserialize_MSG_CG_DELEGATION_REWARDS(stream);

case "MSG_CG_REFRESH_DELEGATION":
return Deserialize_MSG_CG_REFRESH_DELEGATION(stream);

case "MSG_CG_BUY_DELEGATION_COUNT":
return Deserialize_MSG_CG_BUY_DELEGATION_COUNT(stream);

case "MSG_CG_HUNTING_INFO":
return Deserialize_MSG_CG_HUNTING_INFO(stream);

case "MSG_CG_HUNTING_SWEEP":
return Deserialize_MSG_CG_HUNTING_SWEEP(stream);

case "MSG_CG_CONTINUE_HUNTING":
return Deserialize_MSG_CG_CONTINUE_HUNTING(stream);

case "MSG_CG_HUNTING_ACTICITY_SWEEP":
return Deserialize_MSG_CG_HUNTING_ACTICITY_SWEEP(stream);

case "MSG_CG_HUNTING_ACTICITY_UNLOCK":
return Deserialize_MSG_CG_HUNTING_ACTICITY_UNLOCK(stream);

case "MSG_CG_INTERGRAL_BOSS_INFO":
return Deserialize_MSG_CG_INTERGRAL_BOSS_INFO(stream);

case "MSG_CG_INTERGRAL_BOSS_KILLINFO":
return Deserialize_MSG_CG_INTERGRAL_BOSS_KILLINFO(stream);

case "MSG_CG_SAVE_DEFEMSIVE":
return Deserialize_MSG_CG_SAVE_DEFEMSIVE(stream);

case "MSG_CG_RESET_ARENA_FIGHT_TIME":
return Deserialize_MSG_CG_RESET_ARENA_FIGHT_TIME(stream);

case "MSG_CG_GET_RANK_LEVEL_REWARD":
return Deserialize_MSG_CG_GET_RANK_LEVEL_REWARD(stream);

case "MSG_CG_GET_ARENA_CHALLENGERS":
return Deserialize_MSG_CG_GET_ARENA_CHALLENGERS(stream);

case "MSG_CG_SHOW_ARENA_RANK_INFO":
return Deserialize_MSG_CG_SHOW_ARENA_RANK_INFO(stream);

case "MSG_CG_SHOW_ARENA_CHALLENGER":
return Deserialize_MSG_CG_SHOW_ARENA_CHALLENGER(stream);

case "MSG_CG_ENTER_ARENA_MAP":
return Deserialize_MSG_CG_ENTER_ARENA_MAP(stream);

case "MSG_CG_VERSUS_PLAYER":
return Deserialize_MSG_CG_VERSUS_PLAYER(stream);

case "MSG_CG_SECRET_AREA_INFO":
return Deserialize_MSG_CG_SECRET_AREA_INFO(stream);

case "MSG_CG_SECRET_AREA_SWEEP":
return Deserialize_MSG_CG_SECRET_AREA_SWEEP(stream);

case "MSG_CG_SECRET_AREA_RANK_INFO":
return Deserialize_MSG_CG_SECRET_AREA_RANK_INFO(stream);

case "MSG_CG_SECRET_AREA_CONT_FIGHT":
return Deserialize_MSG_CG_SECRET_AREA_CONT_FIGHT(stream);

case "MSG_CG_GET_PASSCARD_LEVEL_REWARD":
return Deserialize_MSG_CG_GET_PASSCARD_LEVEL_REWARD(stream);

case "MSG_CG_GET_PASSCARD_DAILY_REWARD":
return Deserialize_MSG_CG_GET_PASSCARD_DAILY_REWARD(stream);

case "MSG_CG_GET_PASSCARD_PANEL_INFO":
return Deserialize_MSG_CG_GET_PASSCARD_PANEL_INFO(stream);

case "MSG_CG_GET_PASSCARD_RECHARGED_LEVEL":
return Deserialize_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL(stream);

case "MSG_CG_GET_PASSCARD_RECHARGED":
return Deserialize_MSG_CG_GET_PASSCARD_RECHARGED(stream);

case "MSG_CG_GET_PASSCARD_TASK_EXP":
return Deserialize_MSG_CG_GET_PASSCARD_TASK_EXP(stream);

case "MSG_CG_DRAW_HERO":
return Deserialize_MSG_CG_DRAW_HERO(stream);

case "MSG_CG_ACTIVATE_HERO_COMBO":
return Deserialize_MSG_CG_ACTIVATE_HERO_COMBO(stream);

case "MSG_CG_CHAPTER_INFO":
return Deserialize_MSG_CG_CHAPTER_INFO(stream);

case "MSG_CG_CHAPTER_REWARD":
return Deserialize_MSG_CG_CHAPTER_REWARD(stream);

case "MSG_CG_CHAPTER_SWEEP":
return Deserialize_MSG_CG_CHAPTER_SWEEP(stream);

case "MSG_CG_CHAPTER_BUY_POWER":
return Deserialize_MSG_CG_CHAPTER_BUY_POWER(stream);

case "MSG_CG_CHAPTER_NEXT_PAGE":
return Deserialize_MSG_CG_CHAPTER_NEXT_PAGE(stream);

case "MSG_CG_BENEFIT_INFO":
return Deserialize_MSG_CG_BENEFIT_INFO(stream);

case "MSG_CG_BENEFIT_SWEEP":
return Deserialize_MSG_CG_BENEFIT_SWEEP(stream);

case "MSG_CG_GOD_HERO_INFO":
return Deserialize_MSG_CG_GOD_HERO_INFO(stream);

case "MSG_CG_GOD_PATH_BUY_POWER":
return Deserialize_MSG_CG_GOD_PATH_BUY_POWER(stream);

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_START":
return Deserialize_MSG_CG_GOD_PATH_SEVEN_FIGHT_START(stream);

case "MSG_CG_GOD_PATH_USE_ITEM":
return Deserialize_MSG_CG_GOD_PATH_USE_ITEM(stream);

case "MSG_CG_GOD_PATH_TRAIN_BODY_BUY":
return Deserialize_MSG_CG_GOD_PATH_TRAIN_BODY_BUY(stream);

case "MSG_CG_GOD_PATH_TRAIN_BODY":
return Deserialize_MSG_CG_GOD_PATH_TRAIN_BODY(stream);

case "MSG_CG_GOD_FINISH_STAGE_TASK":
return Deserialize_MSG_CG_GOD_FINISH_STAGE_TASK(stream);

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE":
return Deserialize_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE(stream);

case "MSG_CG_GOD_PATH_BUY_OCEAN_HEART":
return Deserialize_MSG_CG_GOD_PATH_BUY_OCEAN_HEART(stream);

case "MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART":
return Deserialize_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART(stream);

case "MSG_CG_GOD_PATH_OCEAN_HEART_DRAW":
return Deserialize_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW(stream);

case "MSG_CG_GOD_PATH_BUY_TRIDENT":
return Deserialize_MSG_CG_GOD_PATH_BUY_TRIDENT(stream);

case "MSG_CG_GOD_PATH_USE_TRIDENT":
return Deserialize_MSG_CG_GOD_PATH_USE_TRIDENT(stream);

case "MSG_CG_GOD_PATH_TRIDENT_RESULT":
return Deserialize_MSG_CG_GOD_PATH_TRIDENT_RESULT(stream);

case "MSG_CG_GOD_PATH_PUSH_TRIDENT":
return Deserialize_MSG_CG_GOD_PATH_PUSH_TRIDENT(stream);

case "MSG_CG_GOD_PATH_LIGHT_PUZZLE":
return Deserialize_MSG_CG_GOD_PATH_LIGHT_PUZZLE(stream);

case "MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP":
return Deserialize_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP(stream);

case "MSG_CG_GOD_PATH_HEIGHT_ROCK":
return Deserialize_MSG_CG_GOD_PATH_HEIGHT_ROCK(stream);

case "MSG_CG_GOD_PATH_HEIGHT_USE_ITEM":
return Deserialize_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM(stream);

case "MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM":
return Deserialize_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM(stream);

case "MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD":
return Deserialize_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD(stream);

case "MSG_CG_GOD_PATH_HEIGHT_GET_REWARD":
return Deserialize_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD(stream);

case "MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO":
return Deserialize_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO(stream);

case "MSG_CG_WELFARE_TRIGGER_STATE":
return Deserialize_MSG_CG_WELFARE_TRIGGER_STATE(stream);

case "MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE":
return Deserialize_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE(stream);

case "MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD":
return Deserialize_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD(stream);

case "MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD":
return Deserialize_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD(stream);

case "MSG_CG_ENTER_CROSS_BATTLE_MAP":
return Deserialize_MSG_CG_ENTER_CROSS_BATTLE_MAP(stream);

case "MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER":
return Deserialize_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER(stream);

case "MSG_CG_SHOW_CROSS_BATTLE_FINALS":
return Deserialize_MSG_CG_SHOW_CROSS_BATTLE_FINALS(stream);

case "MSG_CG_SHOW_CROSS_LEADER_INFO":
return Deserialize_MSG_CG_SHOW_CROSS_LEADER_INFO(stream);

case "MSG_CG_UPDATE_CROSS_QUEUE":
return Deserialize_MSG_CG_UPDATE_CROSS_QUEUE(stream);

case "MSG_CG_GET_CROSS_VIDEO":
return Deserialize_MSG_CG_GET_CROSS_VIDEO(stream);

case "MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD":
return Deserialize_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD(stream);

case "MSG_CG_GET_GUESSING_INFO":
return Deserialize_MSG_CG_GET_GUESSING_INFO(stream);

case "MSG_CG_CROSS_GUESSING_CHOOSE":
return Deserialize_MSG_CG_CROSS_GUESSING_CHOOSE(stream);

case "MSG_CG_GET_WISHPOOL_UPDATE":
return Deserialize_MSG_CG_GET_WISHPOOL_UPDATE(stream);

case "MSG_CG_USINIG_WISHPOOL":
return Deserialize_MSG_CG_USINIG_WISHPOOL(stream);

case "MSG_CG_CAMPBUILD_GO":
return Deserialize_MSG_CG_CAMPBUILD_GO(stream);

case "MSG_CG_BUY_CAMPBUILD_GO_COUNT":
return Deserialize_MSG_CG_BUY_CAMPBUILD_GO_COUNT(stream);

case "MSG_CG_CAMPBUILD_RANK_LIST":
return Deserialize_MSG_CG_CAMPBUILD_RANK_LIST(stream);

case "MSG_CG_OPEN_CAMPBUILD_BOX":
return Deserialize_MSG_CG_OPEN_CAMPBUILD_BOX(stream);

case "MSG_CG_GET_CAMPBUILD_INFO":
return Deserialize_MSG_CG_GET_CAMPBUILD_INFO(stream);

case "MSG_CG_GET_CAMPBATTLE_INFO":
return Deserialize_MSG_CG_GET_CAMPBATTLE_INFO(stream);

case "MSG_CG_GET_FORT_INFO":
return Deserialize_MSG_CG_GET_FORT_INFO(stream);

case "MSG_CG_GET_CAMPBATTLE_RANK_LIST":
return Deserialize_MSG_CG_GET_CAMPBATTLE_RANK_LIST(stream);

case "MSG_CG_CAMP_CREATE_DUNGEON":
return Deserialize_MSG_CG_CAMP_CREATE_DUNGEON(stream);

case "MSG_CG_OPEN_CAMP_BOX":
return Deserialize_MSG_CG_OPEN_CAMP_BOX(stream);

case "MSG_CG_CHECK_IN_BATTLE_RANK":
return Deserialize_MSG_CG_CHECK_IN_BATTLE_RANK(stream);

case "MSG_CG_USE_NATURE_ITEM":
return Deserialize_MSG_CG_USE_NATURE_ITEM(stream);

case "MSG_CG_UPDATE_DEFENSIVE_QUEUE":
return Deserialize_MSG_CG_UPDATE_DEFENSIVE_QUEUE(stream);

case "MSG_CG_GIVEUP_FORT":
return Deserialize_MSG_CG_GIVEUP_FORT(stream);

case "MSG_CG_HOLD_FORT":
return Deserialize_MSG_CG_HOLD_FORT(stream);

case "MSG_CG_GET_CAMPBATTLE_ANNOUNCE":
return Deserialize_MSG_CG_GET_CAMPBATTLE_ANNOUNCE(stream);

case "MSG_CG_TOWER_INFO":
return Deserialize_MSG_CG_TOWER_INFO(stream);

case "MSG_CG_TOWER_REWARD":
return Deserialize_MSG_CG_TOWER_REWARD(stream);

case "MSG_CG_TOWER_EXECUTE_TASK":
return Deserialize_MSG_CG_TOWER_EXECUTE_TASK(stream);

case "MSG_CG_TOWER_SELECT_BUFF":
return Deserialize_MSG_CG_TOWER_SELECT_BUFF(stream);

case "MSG_CG_TOWER_BUFF":
return Deserialize_MSG_CG_TOWER_BUFF(stream);

case "MSG_CG_UPDATE_TOWER_HERO_POS":
return Deserialize_MSG_CG_UPDATE_TOWER_HERO_POS(stream);

case "MSG_CG_TOWER_HERO_REVIVE":
return Deserialize_MSG_CG_TOWER_HERO_REVIVE(stream);

case "MSG_CG_TOWER_SHOP_ITEM":
return Deserialize_MSG_CG_TOWER_SHOP_ITEM(stream);

case "MSG_CG_GET_RANK_LIST_BY_TYPE":
return Deserialize_MSG_CG_GET_RANK_LIST_BY_TYPE(stream);

case "MSG_CG_RANK_REWARD_LIST":
return Deserialize_MSG_CG_RANK_REWARD_LIST(stream);

case "MSG_CG_GET_RANK_REWARD":
return Deserialize_MSG_CG_GET_RANK_REWARD(stream);

case "MSG_CG_TRANSFER_ENTER_MAP":
return Deserialize_MSG_CG_TRANSFER_ENTER_MAP(stream);

case "MSG_CG_ONHOOK_INFO":
return Deserialize_MSG_CG_ONHOOK_INFO(stream);

case "MSG_CG_ONHOOK_GET_REWARD":
return Deserialize_MSG_CG_ONHOOK_GET_REWARD(stream);

case "MSG_CG_PUSHFIGURE_FINISHTASK":
return Deserialize_MSG_CG_PUSHFIGURE_FINISHTASK(stream);

case "MSG_CG_OPEN_RESONANCE_GRID":
return Deserialize_MSG_CG_OPEN_RESONANCE_GRID(stream);

case "MSG_CG_ADD_RESONANCE":
return Deserialize_MSG_CG_ADD_RESONANCE(stream);

case "MSG_CG_SUB_RESONANCE":
return Deserialize_MSG_CG_SUB_RESONANCE(stream);

case "MSG_CG_RESONANCE_LEVEL_UP":
return Deserialize_MSG_CG_RESONANCE_LEVEL_UP(stream);

case "MSG_CG_GIFT_CODE_REWARD":
return Deserialize_MSG_CG_GIFT_CODE_REWARD(stream);

case "MSG_CG_CHECK_CODE_UNIQUE":
return Deserialize_MSG_CG_CHECK_CODE_UNIQUE(stream);

case "MSG_CG_BROTHERS_INVITE":
return Deserialize_MSG_CG_BROTHERS_INVITE(stream);

case "MSG_CG_BROTHERS_RESPONSE":
return Deserialize_MSG_CG_BROTHERS_RESPONSE(stream);

case "MSG_CG_BROTHERS_REMOVE":
return Deserialize_MSG_CG_BROTHERS_REMOVE(stream);

case "MSG_CG_FRIEND_RESPONSE":
return Deserialize_MSG_CG_FRIEND_RESPONSE(stream);

case "MSG_CG_ONEKEY_IGNORE_INVITER":
return Deserialize_MSG_CG_ONEKEY_IGNORE_INVITER(stream);

case "MSG_CG_SHOVEL_GAME_REWARDS":
return Deserialize_MSG_CG_SHOVEL_GAME_REWARDS(stream);

case "MSG_CG_SHOVEL_GAME_START":
return Deserialize_MSG_CG_SHOVEL_GAME_START(stream);

case "MSG_CG_LIGHT_TREASURE_PUZZLE":
return Deserialize_MSG_CG_LIGHT_TREASURE_PUZZLE(stream);

case "MSG_CG_TREASURE_FLY_START":
return Deserialize_MSG_CG_TREASURE_FLY_START(stream);

case "MSG_CG_TREASURE_FLY_DONE":
return Deserialize_MSG_CG_TREASURE_FLY_DONE(stream);

case "MSG_CG_LOOK_PUZZLE_INFO":
return Deserialize_MSG_CG_LOOK_PUZZLE_INFO(stream);

case "MSG_CG_CONTRIBUTION_INFO":
return Deserialize_MSG_CG_CONTRIBUTION_INFO(stream);

case "MSG_CG_GET_CONTRIBUTION_REWARD":
return Deserialize_MSG_CG_GET_CONTRIBUTION_REWARD(stream);

case "MSG_CG_GET_THEMEPASS_REWARD":
return Deserialize_MSG_CG_GET_THEMEPASS_REWARD(stream);

case "MSG_CG_THEMEBOSS_DUNGEON":
return Deserialize_MSG_CG_THEMEBOSS_DUNGEON(stream);

case "MSG_CG_GET_THEMEBOSS_REWARD":
return Deserialize_MSG_CG_GET_THEMEBOSS_REWARD(stream);


default:
return null;
}
}
public void BindParser()
{
Parser.AddResponser_Msg(Id<MSG_GC_CHARACTER_INFO>.Value, "MSG_GC_CHARACTER_INFO",OnResponse_MSG_GC_CHARACTER_INFO);

Parser.AddResponser_Msg(Id<MSG_GC_CHARACTER_LIST>.Value, "MSG_GC_CHARACTER_LIST",OnResponse_MSG_GC_CHARACTER_LIST);

Parser.AddResponser_Msg(Id<MSG_GC_CREATE_CHARACTER>.Value, "MSG_GC_CREATE_CHARACTER",OnResponse_MSG_GC_CREATE_CHARACTER);

Parser.AddResponser_Msg(Id<MSG_GC_TO_ZONE>.Value, "MSG_GC_TO_ZONE",OnResponse_MSG_GC_TO_ZONE);

Parser.AddResponser_Msg(Id<MSG_GC_HEARTBEAT>.Value, "MSG_GC_HEARTBEAT",OnResponse_MSG_GC_HEARTBEAT);

Parser.AddResponser_Msg(Id<MSG_GC_ENTER_ZONE>.Value, "MSG_GC_ENTER_ZONE",OnResponse_MSG_GC_ENTER_ZONE);

Parser.AddResponser_Msg(Id<MSG_GC_ENTER_WORLD>.Value, "MSG_GC_ENTER_WORLD",OnResponse_MSG_GC_ENTER_WORLD);

Parser.AddResponser_Msg(Id<MSG_GC_TIME_SYNC>.Value, "MSG_GC_TIME_SYNC",OnResponse_MSG_GC_TIME_SYNC);

Parser.AddResponser_Msg(Id<MSG_ZGC_ERROR_CODE>.Value, "MSG_ZGC_ERROR_CODE",OnResponse_MSG_ZGC_ERROR_CODE);

Parser.AddResponser_Msg(Id<MSG_ZGC_NPC_INFO>.Value, "MSG_ZGC_NPC_INFO",OnResponse_MSG_ZGC_NPC_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOODS_INFO>.Value, "MSG_ZGC_GOODS_INFO",OnResponse_MSG_ZGC_GOODS_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_INTERACTION>.Value, "MSG_ZGC_INTERACTION",OnResponse_MSG_ZGC_INTERACTION);

Parser.AddResponser_Msg(Id<MSG_GC_RECONNECT_LOGIN>.Value, "MSG_GC_RECONNECT_LOGIN",OnResponse_MSG_GC_RECONNECT_LOGIN);

Parser.AddResponser_Msg(Id<MSG_ZGC_LOGIN_FREEZE>.Value, "MSG_ZGC_LOGIN_FREEZE",OnResponse_MSG_ZGC_LOGIN_FREEZE);

Parser.AddResponser_Msg(Id<MSG_GC_BLOWFISHKEY>.Value, "MSG_GC_BLOWFISHKEY",OnResponse_MSG_GC_BLOWFISHKEY);

Parser.AddResponser_Msg(Id<MSG_ZGC_SUGGEST>.Value, "MSG_ZGC_SUGGEST",OnResponse_MSG_ZGC_SUGGEST);

Parser.AddResponser_Msg(Id<MSG_ZGC_FIGHTING_COUNT>.Value, "MSG_ZGC_FIGHTING_COUNT",OnResponse_MSG_ZGC_FIGHTING_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_FIRST_ADD_EXP>.Value, "MSG_ZGC_FIRST_ADD_EXP",OnResponse_MSG_ZGC_FIRST_ADD_EXP);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHANGE_CHANNEL>.Value, "MSG_ZGC_CHANGE_CHANNEL",OnResponse_MSG_ZGC_CHANGE_CHANNEL);

Parser.AddResponser_Msg(Id<MSG_GC_ENTER_CHARACTER_INFO>.Value, "MSG_GC_ENTER_CHARACTER_INFO",OnResponse_MSG_GC_ENTER_CHARACTER_INFO);

Parser.AddResponser_Msg(Id<MSG_GC_LOGIN_RESULT>.Value, "MSG_GC_LOGIN_RESULT",OnResponse_MSG_GC_LOGIN_RESULT);

Parser.AddResponser_Msg(Id<MSG_GC_NEED_CREATECHAR>.Value, "MSG_GC_NEED_CREATECHAR",OnResponse_MSG_GC_NEED_CREATECHAR);

Parser.AddResponser_Msg(Id<MSG_ZGC_KICK>.Value, "MSG_ZGC_KICK",OnResponse_MSG_ZGC_KICK);

Parser.AddResponser_Msg(Id<MSG_GC_FieldObject_MOVE>.Value, "MSG_GC_FieldObject_MOVE",OnResponse_MSG_GC_FieldObject_MOVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHARACTER_STOP>.Value, "MSG_ZGC_CHARACTER_STOP",OnResponse_MSG_ZGC_CHARACTER_STOP);

Parser.AddResponser_Msg(Id<MSG_GC_CHAR_SIMPLE_INFO>.Value, "MSG_GC_CHAR_SIMPLE_INFO",OnResponse_MSG_GC_CHAR_SIMPLE_INFO);

Parser.AddResponser_Msg(Id<MSG_GC_BROADCAST_INFO>.Value, "MSG_GC_BROADCAST_INFO",OnResponse_MSG_GC_BROADCAST_INFO);

Parser.AddResponser_Msg(Id<MSG_GC_BROADCAST_LIST>.Value, "MSG_GC_BROADCAST_LIST",OnResponse_MSG_GC_BROADCAST_LIST);

Parser.AddResponser_Msg(Id<MSG_GC_CHARACTER_ENTER_LIST>.Value, "MSG_GC_CHARACTER_ENTER_LIST",OnResponse_MSG_GC_CHARACTER_ENTER_LIST);

Parser.AddResponser_Msg(Id<MSG_GC_CHARACTER_LEAVE>.Value, "MSG_GC_CHARACTER_LEAVE",OnResponse_MSG_GC_CHARACTER_LEAVE);

Parser.AddResponser_Msg(Id<MSG_GC_INSTANCES_REMOVE>.Value, "MSG_GC_INSTANCES_REMOVE",OnResponse_MSG_GC_INSTANCES_REMOVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_PET_SIMPLE_INFO>.Value, "MSG_ZGC_PET_SIMPLE_INFO",OnResponse_MSG_ZGC_PET_SIMPLE_INFO);

Parser.AddResponser_Msg(Id<MSG_GC_PET_ENTER_LIST>.Value, "MSG_GC_PET_ENTER_LIST",OnResponse_MSG_GC_PET_ENTER_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_PET_LEAVE>.Value, "MSG_ZGC_PET_LEAVE",OnResponse_MSG_ZGC_PET_LEAVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_NPC_MOVE>.Value, "MSG_ZGC_NPC_MOVE",OnResponse_MSG_ZGC_NPC_MOVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_NPC_LEAVE>.Value, "MSG_ZGC_NPC_LEAVE",OnResponse_MSG_ZGC_NPC_LEAVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_NPC_SIMPLE_INFO>.Value, "MSG_ZGC_NPC_SIMPLE_INFO",OnResponse_MSG_ZGC_NPC_SIMPLE_INFO);

Parser.AddResponser_Msg(Id<MSG_GC_NPC_ENTER_LIST>.Value, "MSG_GC_NPC_ENTER_LIST",OnResponse_MSG_GC_NPC_ENTER_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_MONSTER_SIMPLE_INFO>.Value, "MSG_ZGC_MONSTER_SIMPLE_INFO",OnResponse_MSG_ZGC_MONSTER_SIMPLE_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_MONSTER_INFO>.Value, "MSG_ZGC_MONSTER_INFO",OnResponse_MSG_ZGC_MONSTER_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_MONSTER_LEAVE>.Value, "MSG_ZGC_MONSTER_LEAVE",OnResponse_MSG_ZGC_MONSTER_LEAVE);

Parser.AddResponser_Msg(Id<MSG_GC_MONSTER_ENTER_LIST>.Value, "MSG_GC_MONSTER_ENTER_LIST",OnResponse_MSG_GC_MONSTER_ENTER_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHARACTER_HP>.Value, "MSG_ZGC_CHARACTER_HP",OnResponse_MSG_ZGC_CHARACTER_HP);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_SIMPLE_INFO>.Value, "MSG_ZGC_HERO_SIMPLE_INFO",OnResponse_MSG_ZGC_HERO_SIMPLE_INFO);

Parser.AddResponser_Msg(Id<MSG_GC_HERO_ENTER_LIST>.Value, "MSG_GC_HERO_ENTER_LIST",OnResponse_MSG_GC_HERO_ENTER_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_LEAVE>.Value, "MSG_ZGC_HERO_LEAVE",OnResponse_MSG_ZGC_HERO_LEAVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_BATTLEPOWER>.Value, "MSG_ZGC_BATTLEPOWER",OnResponse_MSG_ZGC_BATTLEPOWER);

Parser.AddResponser_Msg(Id<MSG_ZGC_FIELDOBJECT_REVIVE>.Value, "MSG_ZGC_FIELDOBJECT_REVIVE",OnResponse_MSG_ZGC_FIELDOBJECT_REVIVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SYNC_CURRENCIES>.Value, "MSG_ZGC_SYNC_CURRENCIES",OnResponse_MSG_ZGC_SYNC_CURRENCIES);

Parser.AddResponser_Msg(Id<MSG_ZGC_COUNTER_INFO>.Value, "MSG_ZGC_COUNTER_INFO",OnResponse_MSG_ZGC_COUNTER_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_PLAYER_LEVEL>.Value, "MSG_ZGC_PLAYER_LEVEL",OnResponse_MSG_ZGC_PLAYER_LEVEL);

Parser.AddResponser_Msg(Id<MSG_ZGC_COUNTER_BUY_COUNT>.Value, "MSG_ZGC_COUNTER_BUY_COUNT",OnResponse_MSG_ZGC_COUNTER_BUY_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_SPECIAL_COUNT>.Value, "MSG_ZGC_GET_SPECIAL_COUNT",OnResponse_MSG_ZGC_GET_SPECIAL_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_BAG_SYNC>.Value, "MSG_ZGC_BAG_SYNC",OnResponse_MSG_ZGC_BAG_SYNC);

Parser.AddResponser_Msg(Id<MSG_ZGC_BAG_UPDATE>.Value, "MSG_ZGC_BAG_UPDATE",OnResponse_MSG_ZGC_BAG_UPDATE);

Parser.AddResponser_Msg(Id<MSG_ZGC_BAGSPACE_INC>.Value, "MSG_ZGC_BAGSPACE_INC",OnResponse_MSG_ZGC_BAGSPACE_INC);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_USE>.Value, "MSG_ZGC_ITEM_USE",OnResponse_MSG_ZGC_ITEM_USE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_SELL>.Value, "MSG_ZGC_ITEM_SELL",OnResponse_MSG_ZGC_ITEM_SELL);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIP_FACEFRAME>.Value, "MSG_ZGC_EQUIP_FACEFRAME",OnResponse_MSG_ZGC_EQUIP_FACEFRAME);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_BUY>.Value, "MSG_ZGC_ITEM_BUY",OnResponse_MSG_ZGC_ITEM_BUY);

Parser.AddResponser_Msg(Id<MSG_ZGC_USE_FIREWORKS>.Value, "MSG_ZGC_USE_FIREWORKS",OnResponse_MSG_ZGC_USE_FIREWORKS);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_COMPOSE>.Value, "MSG_ZGC_ITEM_COMPOSE",OnResponse_MSG_ZGC_ITEM_COMPOSE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_RESOLVE>.Value, "MSG_ZGC_ITEM_RESOLVE",OnResponse_MSG_ZGC_ITEM_RESOLVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SOUL_BONE_ITEM>.Value, "MSG_ZGC_SOUL_BONE_ITEM",OnResponse_MSG_ZGC_SOUL_BONE_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_SOULBONE_SMELT_RESULT>.Value, "MSG_ZGC_SOULBONE_SMELT_RESULT",OnResponse_MSG_ZGC_SOULBONE_SMELT_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIP_SOULBONE_RESULT>.Value, "MSG_ZGC_EQUIP_SOULBONE_RESULT",OnResponse_MSG_ZGC_EQUIP_SOULBONE_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_FORGE>.Value, "MSG_ZGC_ITEM_FORGE",OnResponse_MSG_ZGC_ITEM_FORGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_SOULRING>.Value, "MSG_ZGC_ITEM_SOULRING",OnResponse_MSG_ZGC_ITEM_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_NATURE>.Value, "MSG_ZGC_NATURE",OnResponse_MSG_ZGC_NATURE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_ID>.Value, "MSG_ZGC_ITEM_ID",OnResponse_MSG_ZGC_ITEM_ID);

Parser.AddResponser_Msg(Id<MSG_ZGC_FIREWORK_REWARD>.Value, "MSG_ZGC_FIREWORK_REWARD",OnResponse_MSG_ZGC_FIREWORK_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_BATCH_RESOLVE>.Value, "MSG_ZGC_ITEM_BATCH_RESOLVE",OnResponse_MSG_ZGC_ITEM_BATCH_RESOLVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_USE_BATCH>.Value, "MSG_ZGC_ITEM_USE_BATCH",OnResponse_MSG_ZGC_ITEM_USE_BATCH);

Parser.AddResponser_Msg(Id<MSG_ZGC_RECEIVE_ITEM>.Value, "MSG_ZGC_RECEIVE_ITEM",OnResponse_MSG_ZGC_RECEIVE_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_EMAIL_REMIND>.Value, "MSG_ZGC_EMAIL_REMIND",OnResponse_MSG_ZGC_EMAIL_REMIND);

Parser.AddResponser_Msg(Id<MSG_ZGC_EMAIL_OPENE_BOX>.Value, "MSG_ZGC_EMAIL_OPENE_BOX",OnResponse_MSG_ZGC_EMAIL_OPENE_BOX);

Parser.AddResponser_Msg(Id<MSG_ZGC_EMAIL_ITEM>.Value, "MSG_ZGC_EMAIL_ITEM",OnResponse_MSG_ZGC_EMAIL_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_EMAIL_READ>.Value, "MSG_ZGC_EMAIL_READ",OnResponse_MSG_ZGC_EMAIL_READ);

Parser.AddResponser_Msg(Id<MSG_ZGC_PICKUP_ATTACHMENT>.Value, "MSG_ZGC_PICKUP_ATTACHMENT",OnResponse_MSG_ZGC_PICKUP_ATTACHMENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_PICKUP_ATTACHMENT_BATCH>.Value, "MSG_ZGC_PICKUP_ATTACHMENT_BATCH",OnResponse_MSG_ZGC_PICKUP_ATTACHMENT_BATCH);

Parser.AddResponser_Msg(Id<MSG_ZGC_EMAIL_READ_BATCH>.Value, "MSG_ZGC_EMAIL_READ_BATCH",OnResponse_MSG_ZGC_EMAIL_READ_BATCH);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOP_ITEM>.Value, "MSG_ZGC_SHOP_ITEM",OnResponse_MSG_ZGC_SHOP_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOP_INFO>.Value, "MSG_ZGC_SHOP_INFO",OnResponse_MSG_ZGC_SHOP_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOP_REFRESH>.Value, "MSG_ZGC_SHOP_REFRESH",OnResponse_MSG_ZGC_SHOP_REFRESH);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOP_BUY>.Value, "MSG_ZGC_SHOP_BUY",OnResponse_MSG_ZGC_SHOP_BUY);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOP_SOULBONE_BONUS>.Value, "MSG_ZGC_SHOP_SOULBONE_BONUS",OnResponse_MSG_ZGC_SHOP_SOULBONE_BONUS);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOP_SOULBONE_REWARD>.Value, "MSG_ZGC_SHOP_SOULBONE_REWARD",OnResponse_MSG_ZGC_SHOP_SOULBONE_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOP_DAILY_REFRESH>.Value, "MSG_ZGC_SHOP_DAILY_REFRESH",OnResponse_MSG_ZGC_SHOP_DAILY_REFRESH);

Parser.AddResponser_Msg(Id<MSG_ZGC_BUY_SHOP_ITEM>.Value, "MSG_ZGC_BUY_SHOP_ITEM",OnResponse_MSG_ZGC_BUY_SHOP_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_RECHARGE_HISTORY>.Value, "MSG_ZGC_RECHARGE_HISTORY",OnResponse_MSG_ZGC_RECHARGE_HISTORY);

Parser.AddResponser_Msg(Id<MSG_ZGC_RECHARGE_INFO>.Value, "MSG_ZGC_RECHARGE_INFO",OnResponse_MSG_ZGC_RECHARGE_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_RECHARGE_MANAGER>.Value, "MSG_ZGC_RECHARGE_MANAGER",OnResponse_MSG_ZGC_RECHARGE_MANAGER);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_ORDER_ID>.Value, "MSG_ZGC_GET_ORDER_ID",OnResponse_MSG_ZGC_GET_ORDER_ID);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_RECOMMEND>.Value, "MSG_ZGC_FRIEND_RECOMMEND",OnResponse_MSG_ZGC_FRIEND_RECOMMEND);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_SEARCH>.Value, "MSG_ZGC_FRIEND_SEARCH",OnResponse_MSG_ZGC_FRIEND_SEARCH);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_ADD>.Value, "MSG_ZGC_FRIEND_ADD",OnResponse_MSG_ZGC_FRIEND_ADD);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_DELETE>.Value, "MSG_ZGC_FRIEND_DELETE",OnResponse_MSG_ZGC_FRIEND_DELETE);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_LIST>.Value, "MSG_ZGC_FRIEND_LIST",OnResponse_MSG_ZGC_FRIEND_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_BLACK_ADD>.Value, "MSG_ZGC_FRIEND_BLACK_ADD",OnResponse_MSG_ZGC_FRIEND_BLACK_ADD);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_BLACK_DEL>.Value, "MSG_ZGC_FRIEND_BLACK_DEL",OnResponse_MSG_ZGC_FRIEND_BLACK_DEL);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_BLACK_LIST>.Value, "MSG_ZGC_FRIEND_BLACK_LIST",OnResponse_MSG_ZGC_FRIEND_BLACK_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_HEART_GIVE>.Value, "MSG_ZGC_FRIEND_HEART_GIVE",OnResponse_MSG_ZGC_FRIEND_HEART_GIVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_HEART_GIVE_COUNT>.Value, "MSG_ZGC_FRIEND_HEART_GIVE_COUNT",OnResponse_MSG_ZGC_FRIEND_HEART_GIVE_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_HEART_TAKE_COUNT>.Value, "MSG_ZGC_FRIEND_HEART_TAKE_COUNT",OnResponse_MSG_ZGC_FRIEND_HEART_TAKE_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_HEART_COUNT_BUY>.Value, "MSG_ZGC_FRIEND_HEART_COUNT_BUY",OnResponse_MSG_ZGC_FRIEND_HEART_COUNT_BUY);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_RECENT_LIST>.Value, "MSG_ZGC_FRIEND_RECENT_LIST",OnResponse_MSG_ZGC_FRIEND_RECENT_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_RANKING_FRIEND_LIST>.Value, "MSG_ZGC_RANKING_FRIEND_LIST",OnResponse_MSG_ZGC_RANKING_FRIEND_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_RANKING_ALL_LIST>.Value, "MSG_ZGC_RANKING_ALL_LIST",OnResponse_MSG_ZGC_RANKING_ALL_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_RANKING_NEARBY_LIST>.Value, "MSG_ZGC_RANKING_NEARBY_LIST",OnResponse_MSG_ZGC_RANKING_NEARBY_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_REPAY_FRIENDS_HEART>.Value, "MSG_ZGC_REPAY_FRIENDS_HEART",OnResponse_MSG_ZGC_REPAY_FRIENDS_HEART);

Parser.AddResponser_Msg(Id<MSG_ZGC_CREATE_GUILD>.Value, "MSG_ZGC_CREATE_GUILD",OnResponse_MSG_ZGC_CREATE_GUILD);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAT_TRUMPET>.Value, "MSG_ZGC_CHAT_TRUMPET",OnResponse_MSG_ZGC_CHAT_TRUMPET);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAT_TRUMPET_RESULT>.Value, "MSG_ZGC_CHAT_TRUMPET_RESULT",OnResponse_MSG_ZGC_CHAT_TRUMPET_RESULT);

Parser.AddResponser_Msg(Id<MSG_GC_ANNOUNCEMENT>.Value, "MSG_GC_ANNOUNCEMENT",OnResponse_MSG_GC_ANNOUNCEMENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_NEARBY_EMOJI>.Value, "MSG_ZGC_NEARBY_EMOJI",OnResponse_MSG_ZGC_NEARBY_EMOJI);

Parser.AddResponser_Msg(Id<MSG_ZGC_TIP_OFF>.Value, "MSG_ZGC_TIP_OFF",OnResponse_MSG_ZGC_TIP_OFF);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAT_BROADCAST>.Value, "MSG_ZGC_CHAT_BROADCAST",OnResponse_MSG_ZGC_CHAT_BROADCAST);

Parser.AddResponser_Msg(Id<MSG_ZGC_SILENCE>.Value, "MSG_ZGC_SILENCE",OnResponse_MSG_ZGC_SILENCE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ACTIVITY_CHAT_BUBBLE>.Value, "MSG_ZGC_ACTIVITY_CHAT_BUBBLE",OnResponse_MSG_ZGC_ACTIVITY_CHAT_BUBBLE);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHECK_CHATLIMIT>.Value, "MSG_ZGC_CHECK_CHATLIMIT",OnResponse_MSG_ZGC_CHECK_CHATLIMIT);

Parser.AddResponser_Msg(Id<MSG_ZGC_BUY_TRUMPET>.Value, "MSG_ZGC_BUY_TRUMPET",OnResponse_MSG_ZGC_BUY_TRUMPET);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAT_INFO>.Value, "MSG_ZGC_CHAT_INFO",OnResponse_MSG_ZGC_CHAT_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAT_LIST>.Value, "MSG_ZGC_CHAT_LIST",OnResponse_MSG_ZGC_CHAT_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAT>.Value, "MSG_ZGC_CHAT",OnResponse_MSG_ZGC_CHAT);

Parser.AddResponser_Msg(Id<MSG_ZGC_NEW_BUBBLE_LIST>.Value, "MSG_ZGC_NEW_BUBBLE_LIST",OnResponse_MSG_ZGC_NEW_BUBBLE_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_TASK_INFO>.Value, "MSG_ZGC_TASK_INFO",OnResponse_MSG_ZGC_TASK_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_TASK_CHANGE>.Value, "MSG_ZGC_TASK_CHANGE",OnResponse_MSG_ZGC_TASK_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_TASK_RESULT>.Value, "MSG_ZGC_GET_TASK_RESULT",OnResponse_MSG_ZGC_GET_TASK_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_TASK_COLLECT>.Value, "MSG_ZGC_TASK_COLLECT",OnResponse_MSG_ZGC_TASK_COLLECT);

Parser.AddResponser_Msg(Id<MSG_ZGC_TASK_COMPLETE>.Value, "MSG_ZGC_TASK_COMPLETE",OnResponse_MSG_ZGC_TASK_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_ZGC_USE_TASKFLY_ANSWER>.Value, "MSG_ZGC_USE_TASKFLY_ANSWER",OnResponse_MSG_ZGC_USE_TASKFLY_ANSWER);

Parser.AddResponser_Msg(Id<MSG_ZGC_TASKFLY_POSITION_SETDONE>.Value, "MSG_ZGC_TASKFLY_POSITION_SETDONE",OnResponse_MSG_ZGC_TASKFLY_POSITION_SETDONE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ACTIVITY_LIST>.Value, "MSG_ZGC_ACTIVITY_LIST",OnResponse_MSG_ZGC_ACTIVITY_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_ACTIVITY_INFO>.Value, "MSG_ZGC_ACTIVITY_INFO",OnResponse_MSG_ZGC_ACTIVITY_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_ACTIVITY_CHANGE>.Value, "MSG_ZGC_ACTIVITY_CHANGE",OnResponse_MSG_ZGC_ACTIVITY_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ACTIVITY_COMPLETE>.Value, "MSG_ZGC_ACTIVITY_COMPLETE",OnResponse_MSG_ZGC_ACTIVITY_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_ZGC_QUESTIONNAIRE_COMPLETE>.Value, "MSG_ZGC_QUESTIONNAIRE_COMPLETE",OnResponse_MSG_ZGC_QUESTIONNAIRE_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_GC_LOGIN_WAIT_QUEUE>.Value, "MSG_GC_LOGIN_WAIT_QUEUE",OnResponse_MSG_GC_LOGIN_WAIT_QUEUE);

Parser.AddResponser_Msg(Id<MSG_ZGC_DAILY_QUESTION_COUNTER>.Value, "MSG_ZGC_DAILY_QUESTION_COUNTER",OnResponse_MSG_ZGC_DAILY_QUESTION_COUNTER);

Parser.AddResponser_Msg(Id<MSG_ZGC_DAILY_QUESTION_REWARD>.Value, "MSG_ZGC_DAILY_QUESTION_REWARD",OnResponse_MSG_ZGC_DAILY_QUESTION_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_ACTIVITY_TYPE_COMPLETE>.Value, "MSG_ZGC_ACTIVITY_TYPE_COMPLETE",OnResponse_MSG_ZGC_ACTIVITY_TYPE_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ACTIVITY_RELATED_COMPLETE>.Value, "MSG_ZGC_ACTIVITY_RELATED_COMPLETE",OnResponse_MSG_ZGC_ACTIVITY_RELATED_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOW_PLAYER>.Value, "MSG_ZGC_SHOW_PLAYER",OnResponse_MSG_ZGC_SHOW_PLAYER);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHANGE_NAME>.Value, "MSG_ZGC_CHANGE_NAME",OnResponse_MSG_ZGC_CHANGE_NAME);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOW_FACEICON>.Value, "MSG_ZGC_SHOW_FACEICON",OnResponse_MSG_ZGC_SHOW_FACEICON);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOW_FACEJPG>.Value, "MSG_ZGC_SHOW_FACEJPG",OnResponse_MSG_ZGC_SHOW_FACEJPG);

Parser.AddResponser_Msg(Id<MSG_ZGC_SET_SEX>.Value, "MSG_ZGC_SET_SEX",OnResponse_MSG_ZGC_SET_SEX);

Parser.AddResponser_Msg(Id<MSG_ZGC_SET_BIRTHDAY>.Value, "MSG_ZGC_SET_BIRTHDAY",OnResponse_MSG_ZGC_SET_BIRTHDAY);

Parser.AddResponser_Msg(Id<MSG_ZGC_SET_SIGNATURE>.Value, "MSG_ZGC_SET_SIGNATURE",OnResponse_MSG_ZGC_SET_SIGNATURE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOW_VOICE>.Value, "MSG_ZGC_SHOW_VOICE",OnResponse_MSG_ZGC_SHOW_VOICE);

Parser.AddResponser_Msg(Id<MSG_ZGC_PRESENT_GIFT>.Value, "MSG_ZGC_PRESENT_GIFT",OnResponse_MSG_ZGC_PRESENT_GIFT);

Parser.AddResponser_Msg(Id<MSG_ZGC_SET_SOCIAL_NUM>.Value, "MSG_ZGC_SET_SOCIAL_NUM",OnResponse_MSG_ZGC_SET_SOCIAL_NUM);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_SOCIAL_NUM>.Value, "MSG_ZGC_GET_SOCIAL_NUM",OnResponse_MSG_ZGC_GET_SOCIAL_NUM);

Parser.AddResponser_Msg(Id<MSG_ZGC_GEOGRAPHY>.Value, "MSG_ZGC_GEOGRAPHY",OnResponse_MSG_ZGC_GEOGRAPHY);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPDATE_SOME_SHOW>.Value, "MSG_ZGC_UPDATE_SOME_SHOW",OnResponse_MSG_ZGC_UPDATE_SOME_SHOW);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOW_CAREER>.Value, "MSG_ZGC_SHOW_CAREER",OnResponse_MSG_ZGC_SHOW_CAREER);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAREER_ITEM>.Value, "MSG_ZGC_CAREER_ITEM",OnResponse_MSG_ZGC_CAREER_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_GIFTRECORD>.Value, "MSG_ZGC_GET_GIFTRECORD",OnResponse_MSG_ZGC_GET_GIFTRECORD);

Parser.AddResponser_Msg(Id<MSG_ZGC_TITLE_INFO>.Value, "MSG_ZGC_TITLE_INFO",OnResponse_MSG_ZGC_TITLE_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHANGE_TITLE_ANSWER>.Value, "MSG_ZGC_CHANGE_TITLE_ANSWER",OnResponse_MSG_ZGC_CHANGE_TITLE_ANSWER);

Parser.AddResponser_Msg(Id<MSG_ZGC_NOTIFY_PLAYER_SHOW>.Value, "MSG_ZGC_NOTIFY_PLAYER_SHOW",OnResponse_MSG_ZGC_NOTIFY_PLAYER_SHOW);

Parser.AddResponser_Msg(Id<MSG_ZRZ_RETURN_PLAYER_SHOW>.Value, "MSG_ZRZ_RETURN_PLAYER_SHOW",OnResponse_MSG_ZRZ_RETURN_PLAYER_SHOW);

Parser.AddResponser_Msg(Id<MSG_ZR_ADD_PLAYER_SHOW>.Value, "MSG_ZR_ADD_PLAYER_SHOW",OnResponse_MSG_ZR_ADD_PLAYER_SHOW);

Parser.AddResponser_Msg(Id<MSG_ZGC_NEW_TITLE>.Value, "MSG_ZGC_NEW_TITLE",OnResponse_MSG_ZGC_NEW_TITLE);

Parser.AddResponser_Msg(Id<MSG_ZGC_TITLE_CONDITION_COUNT>.Value, "MSG_ZGC_TITLE_CONDITION_COUNT",OnResponse_MSG_ZGC_TITLE_CONDITION_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_LOOK_TITLE>.Value, "MSG_ZGC_LOOK_TITLE",OnResponse_MSG_ZGC_LOOK_TITLE);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPLOAD_PHOTO>.Value, "MSG_ZGC_UPLOAD_PHOTO",OnResponse_MSG_ZGC_UPLOAD_PHOTO);

Parser.AddResponser_Msg(Id<MSG_ZGC_REMOVE_PHOTO>.Value, "MSG_ZGC_REMOVE_PHOTO",OnResponse_MSG_ZGC_REMOVE_PHOTO);

Parser.AddResponser_Msg(Id<MSG_ZGC_PHOTO_LIST>.Value, "MSG_ZGC_PHOTO_LIST",OnResponse_MSG_ZGC_PHOTO_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_POP_RANK>.Value, "MSG_ZGC_POP_RANK",OnResponse_MSG_ZGC_POP_RANK);

Parser.AddResponser_Msg(Id<MSG_ZGC_RADIO_ALL_ANCHOR_RANK>.Value, "MSG_ZGC_RADIO_ALL_ANCHOR_RANK",OnResponse_MSG_ZGC_RADIO_ALL_ANCHOR_RANK);

Parser.AddResponser_Msg(Id<MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK>.Value, "MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK",OnResponse_MSG_ZGC_RADIO_ANCHOR_CONTRIBUTION_RANK);

Parser.AddResponser_Msg(Id<MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK>.Value, "MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK",OnResponse_MSG_ZGC_RADIO_ALL_CONTRIBUTION_RANK);

Parser.AddResponser_Msg(Id<MSG_ZGC_RADIO_CONTRIBUTION_REWARD>.Value, "MSG_ZGC_RADIO_CONTRIBUTION_REWARD",OnResponse_MSG_ZGC_RADIO_CONTRIBUTION_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_RADIO_GIFT>.Value, "MSG_ZGC_RADIO_GIFT",OnResponse_MSG_ZGC_RADIO_GIFT);

Parser.AddResponser_Msg(Id<MSG_ZGC_ANCHOR_INFO>.Value, "MSG_ZGC_ANCHOR_INFO",OnResponse_MSG_ZGC_ANCHOR_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_DAMAGE>.Value, "MSG_ZGC_DAMAGE",OnResponse_MSG_ZGC_DAMAGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SKILL_START>.Value, "MSG_ZGC_SKILL_START",OnResponse_MSG_ZGC_SKILL_START);

Parser.AddResponser_Msg(Id<MSG_ZGC_SKILL_EFF>.Value, "MSG_ZGC_SKILL_EFF",OnResponse_MSG_ZGC_SKILL_EFF);

Parser.AddResponser_Msg(Id<MSG_ZGC_SKILL_ALARM>.Value, "MSG_ZGC_SKILL_ALARM",OnResponse_MSG_ZGC_SKILL_ALARM);

Parser.AddResponser_Msg(Id<MSG_ZGC_SKILL_ENERGY>.Value, "MSG_ZGC_SKILL_ENERGY",OnResponse_MSG_ZGC_SKILL_ENERGY);

Parser.AddResponser_Msg(Id<MSG_ZGC_SKILL_ENERGY_LIST>.Value, "MSG_ZGC_SKILL_ENERGY_LIST",OnResponse_MSG_ZGC_SKILL_ENERGY_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_SKILL_READY>.Value, "MSG_ZGC_HERO_SKILL_READY",OnResponse_MSG_ZGC_HERO_SKILL_READY);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAST_HERO_SKILL>.Value, "MSG_ZGC_CAST_HERO_SKILL",OnResponse_MSG_ZGC_CAST_HERO_SKILL);

Parser.AddResponser_Msg(Id<MSG_ZGC_ADD_NORMAL_SKILL_ENERGY>.Value, "MSG_ZGC_ADD_NORMAL_SKILL_ENERGY",OnResponse_MSG_ZGC_ADD_NORMAL_SKILL_ENERGY);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAST_SKILL>.Value, "MSG_ZGC_CAST_SKILL",OnResponse_MSG_ZGC_CAST_SKILL);

Parser.AddResponser_Msg(Id<MSG_ZGC_ADD_BUFF>.Value, "MSG_ZGC_ADD_BUFF",OnResponse_MSG_ZGC_ADD_BUFF);

Parser.AddResponser_Msg(Id<MSG_ZGC_REMOVE_BUFF>.Value, "MSG_ZGC_REMOVE_BUFF",OnResponse_MSG_ZGC_REMOVE_BUFF);

Parser.AddResponser_Msg(Id<MSG_ZGC_REALBODY_TIME>.Value, "MSG_ZGC_REALBODY_TIME",OnResponse_MSG_ZGC_REALBODY_TIME);

Parser.AddResponser_Msg(Id<MSG_ZGC_BUFF_SPEC_END>.Value, "MSG_ZGC_BUFF_SPEC_END",OnResponse_MSG_ZGC_BUFF_SPEC_END);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPDATE_BASIC_NATURE>.Value, "MSG_ZGC_UPDATE_BASIC_NATURE",OnResponse_MSG_ZGC_UPDATE_BASIC_NATURE);

Parser.AddResponser_Msg(Id<MSG_ZGC_HATE_INFO>.Value, "MSG_ZGC_HATE_INFO",OnResponse_MSG_ZGC_HATE_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_MARK>.Value, "MSG_ZGC_MARK",OnResponse_MSG_ZGC_MARK);

Parser.AddResponser_Msg(Id<MSG_ZGC_MIX_SKILL_NODE>.Value, "MSG_ZGC_MIX_SKILL_NODE",OnResponse_MSG_ZGC_MIX_SKILL_NODE);

Parser.AddResponser_Msg(Id<MSG_ZGC_MIX_SKILL>.Value, "MSG_ZGC_MIX_SKILL",OnResponse_MSG_ZGC_MIX_SKILL);

Parser.AddResponser_Msg(Id<MSG_ZGC_MIX_SKILL_EFFECT>.Value, "MSG_ZGC_MIX_SKILL_EFFECT",OnResponse_MSG_ZGC_MIX_SKILL_EFFECT);

Parser.AddResponser_Msg(Id<MSG_ZGC_STARTFIGHTING>.Value, "MSG_ZGC_STARTFIGHTING",OnResponse_MSG_ZGC_STARTFIGHTING);

Parser.AddResponser_Msg(Id<MSG_ZGC_SKILL_ENERGY_INFO>.Value, "MSG_ZGC_SKILL_ENERGY_INFO",OnResponse_MSG_ZGC_SKILL_ENERGY_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_SKILL_ENERGY_CHANGE>.Value, "MSG_ZGC_SKILL_ENERGY_CHANGE",OnResponse_MSG_ZGC_SKILL_ENERGY_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_CALL_PET>.Value, "MSG_ZGC_CALL_PET",OnResponse_MSG_ZGC_CALL_PET);

Parser.AddResponser_Msg(Id<MSG_ZGC_RECALL_PET>.Value, "MSG_ZGC_RECALL_PET",OnResponse_MSG_ZGC_RECALL_PET);

Parser.AddResponser_Msg(Id<MSG_ZGC_CALL_HERO>.Value, "MSG_ZGC_CALL_HERO",OnResponse_MSG_ZGC_CALL_HERO);

Parser.AddResponser_Msg(Id<MSG_ZGC_RECALL_HERO>.Value, "MSG_ZGC_RECALL_HERO",OnResponse_MSG_ZGC_RECALL_HERO);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_LIST>.Value, "MSG_ZGC_HERO_LIST",OnResponse_MSG_ZGC_HERO_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_INFO>.Value, "MSG_ZGC_HERO_INFO",OnResponse_MSG_ZGC_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_CHANGE>.Value, "MSG_ZGC_HERO_CHANGE",OnResponse_MSG_ZGC_HERO_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_TALENT>.Value, "MSG_ZGC_HERO_TALENT",OnResponse_MSG_ZGC_HERO_TALENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_LEVEL_UP>.Value, "MSG_ZGC_HERO_LEVEL_UP",OnResponse_MSG_ZGC_HERO_LEVEL_UP);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_AWAKEN>.Value, "MSG_ZGC_HERO_AWAKEN",OnResponse_MSG_ZGC_HERO_AWAKEN);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_CHANGE_FOLLOWER>.Value, "MSG_ZGC_HERO_CHANGE_FOLLOWER",OnResponse_MSG_ZGC_HERO_CHANGE_FOLLOWER);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIP_HERO_RESULT>.Value, "MSG_ZGC_EQUIP_HERO_RESULT",OnResponse_MSG_ZGC_EQUIP_HERO_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_TITLE_UP>.Value, "MSG_ZGC_HERO_TITLE_UP",OnResponse_MSG_ZGC_HERO_TITLE_UP);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_STEPS_UP>.Value, "MSG_ZGC_HERO_STEPS_UP",OnResponse_MSG_ZGC_HERO_STEPS_UP);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_REVERT>.Value, "MSG_ZGC_HERO_REVERT",OnResponse_MSG_ZGC_HERO_REVERT);

Parser.AddResponser_Msg(Id<MSG_ZGC_MAIN_HERO_CHANGE>.Value, "MSG_ZGC_MAIN_HERO_CHANGE",OnResponse_MSG_ZGC_MAIN_HERO_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_INIT_HERO_POS>.Value, "MSG_ZGC_INIT_HERO_POS",OnResponse_MSG_ZGC_INIT_HERO_POS);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_POS>.Value, "MSG_ZGC_HERO_POS",OnResponse_MSG_ZGC_HERO_POS);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPDATE_HERO_POS_RESULT>.Value, "MSG_ZGC_UPDATE_HERO_POS_RESULT",OnResponse_MSG_ZGC_UPDATE_HERO_POS_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_GOD_INFO_LIST>.Value, "MSG_ZGC_HERO_GOD_INFO_LIST",OnResponse_MSG_ZGC_HERO_GOD_INFO_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_GOD_INFO>.Value, "MSG_ZGC_HERO_GOD_INFO",OnResponse_MSG_ZGC_HERO_GOD_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_GOD_UNLOCK>.Value, "MSG_ZGC_HERO_GOD_UNLOCK",OnResponse_MSG_ZGC_HERO_GOD_UNLOCK);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_GOD_EQUIP>.Value, "MSG_ZGC_HERO_GOD_EQUIP",OnResponse_MSG_ZGC_HERO_GOD_EQUIP);

Parser.AddResponser_Msg(Id<MSG_ZGC_ONEKEY_HERO_STEPS_UP>.Value, "MSG_ZGC_ONEKEY_HERO_STEPS_UP",OnResponse_MSG_ZGC_ONEKEY_HERO_STEPS_UP);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHOOSE_CAMP_RESULT>.Value, "MSG_ZGC_CHOOSE_CAMP_RESULT",OnResponse_MSG_ZGC_CHOOSE_CAMP_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_PANEL_INFO>.Value, "MSG_ZGC_CAMP_PANEL_INFO",OnResponse_MSG_ZGC_CAMP_PANEL_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_INFO>.Value, "MSG_ZGC_CAMP_INFO",OnResponse_MSG_ZGC_CAMP_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_RANK_INFO>.Value, "MSG_ZGC_CAMP_RANK_INFO",OnResponse_MSG_ZGC_CAMP_RANK_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_ELECTION_INFO>.Value, "MSG_ZGC_CAMP_ELECTION_INFO",OnResponse_MSG_ZGC_CAMP_ELECTION_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_ELECTION_INFO>.Value, "MSG_ZGC_ELECTION_INFO",OnResponse_MSG_ZGC_ELECTION_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_BASE>.Value, "MSG_ZGC_CAMP_BASE",OnResponse_MSG_ZGC_CAMP_BASE);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_CAMP_REWARD>.Value, "MSG_ZGC_GET_CAMP_REWARD",OnResponse_MSG_ZGC_GET_CAMP_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_WORSHIP_INFO>.Value, "MSG_ZGC_CAMP_WORSHIP_INFO",OnResponse_MSG_ZGC_CAMP_WORSHIP_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_WORSHIP_RESULT>.Value, "MSG_ZGC_CAMP_WORSHIP_RESULT",OnResponse_MSG_ZGC_CAMP_WORSHIP_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_VOTE_RESULT>.Value, "MSG_ZGC_CAMP_VOTE_RESULT",OnResponse_MSG_ZGC_CAMP_VOTE_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_RUN_IN_ELECTION_RESULT>.Value, "MSG_ZGC_RUN_IN_ELECTION_RESULT",OnResponse_MSG_ZGC_RUN_IN_ELECTION_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_GATHER>.Value, "MSG_ZGC_CAMP_GATHER",OnResponse_MSG_ZGC_CAMP_GATHER);

Parser.AddResponser_Msg(Id<MSG_ZGC_GATHER_DIALOGUE_COMPLETE>.Value, "MSG_ZGC_GATHER_DIALOGUE_COMPLETE",OnResponse_MSG_ZGC_GATHER_DIALOGUE_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_ZGC_OPEN_CAMP_BOX>.Value, "MSG_ZGC_OPEN_CAMP_BOX",OnResponse_MSG_ZGC_OPEN_CAMP_BOX);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_WORSHIP_SHOW>.Value, "MSG_ZGC_CAMP_WORSHIP_SHOW",OnResponse_MSG_ZGC_CAMP_WORSHIP_SHOW);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE>.Value, "MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE",OnResponse_MSG_ZGC_CAMP_WORSHIP_SHOW_UPDATE);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_STARLEVEL>.Value, "MSG_ZGC_GET_STARLEVEL",OnResponse_MSG_ZGC_GET_STARLEVEL);

Parser.AddResponser_Msg(Id<MSG_ZGC_STAR_LEVELUP>.Value, "MSG_ZGC_STAR_LEVELUP",OnResponse_MSG_ZGC_STAR_LEVELUP);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEAM_INFO>.Value, "MSG_ZGC_TEAM_INFO",OnResponse_MSG_ZGC_TEAM_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEAM_TYPE_LIST>.Value, "MSG_ZGC_TEAM_TYPE_LIST",OnResponse_MSG_ZGC_TEAM_TYPE_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_CREATE_TEAM>.Value, "MSG_ZGC_CREATE_TEAM",OnResponse_MSG_ZGC_CREATE_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_JOIN_TEAM>.Value, "MSG_ZGC_JOIN_TEAM",OnResponse_MSG_ZGC_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_NEW_TEAM_MEMBER_JOIN>.Value, "MSG_ZGC_NEW_TEAM_MEMBER_JOIN",OnResponse_MSG_ZGC_NEW_TEAM_MEMBER_JOIN);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEAM_MEMBER_LEAVE>.Value, "MSG_ZGC_TEAM_MEMBER_LEAVE",OnResponse_MSG_ZGC_TEAM_MEMBER_LEAVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_QUIT_TEAM>.Value, "MSG_ZGC_QUIT_TEAM",OnResponse_MSG_ZGC_QUIT_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_KICK_TEAM_MEMBER>.Value, "MSG_ZGC_KICK_TEAM_MEMBER",OnResponse_MSG_ZGC_KICK_TEAM_MEMBER);

Parser.AddResponser_Msg(Id<MSG_ZGC_TRANSFER_CAPTAIN>.Value, "MSG_ZGC_TRANSFER_CAPTAIN",OnResponse_MSG_ZGC_TRANSFER_CAPTAIN);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAPTAIN_CHANGE>.Value, "MSG_ZGC_CAPTAIN_CHANGE",OnResponse_MSG_ZGC_CAPTAIN_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ASK_JOIN_TEAM>.Value, "MSG_ZGC_ASK_JOIN_TEAM",OnResponse_MSG_ZGC_ASK_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEAM_MEMBER_OFFLINE>.Value, "MSG_ZGC_TEAM_MEMBER_OFFLINE",OnResponse_MSG_ZGC_TEAM_MEMBER_OFFLINE);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEAM_MEMBER_ONLINE>.Value, "MSG_ZGC_TEAM_MEMBER_ONLINE",OnResponse_MSG_ZGC_TEAM_MEMBER_ONLINE);

Parser.AddResponser_Msg(Id<MSG_ZGC_INVITE_JOIN_TEAM>.Value, "MSG_ZGC_INVITE_JOIN_TEAM",OnResponse_MSG_ZGC_INVITE_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_ASK_INVITE_JOIN_TEAM>.Value, "MSG_ZGC_ASK_INVITE_JOIN_TEAM",OnResponse_MSG_ZGC_ASK_INVITE_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_ANSWER_INVITE_JOIN_TEAM>.Value, "MSG_ZGC_ANSWER_INVITE_JOIN_TEAM",OnResponse_MSG_ZGC_ANSWER_INVITE_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_FOLLOW_CAPTAIN>.Value, "MSG_ZGC_FOLLOW_CAPTAIN",OnResponse_MSG_ZGC_FOLLOW_CAPTAIN);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHANGE_TEAM_TYPE>.Value, "MSG_ZGC_CHANGE_TEAM_TYPE",OnResponse_MSG_ZGC_CHANGE_TEAM_TYPE);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEAM_RELIVE_TEAMMEMBER>.Value, "MSG_ZGC_TEAM_RELIVE_TEAMMEMBER",OnResponse_MSG_ZGC_TEAM_RELIVE_TEAMMEMBER);

Parser.AddResponser_Msg(Id<MSG_ZGC_NEED_TEAM_HELP>.Value, "MSG_ZGC_NEED_TEAM_HELP",OnResponse_MSG_ZGC_NEED_TEAM_HELP);

Parser.AddResponser_Msg(Id<MSG_ZGC_REQUEST_TEAM_HELP>.Value, "MSG_ZGC_REQUEST_TEAM_HELP",OnResponse_MSG_ZGC_REQUEST_TEAM_HELP);

Parser.AddResponser_Msg(Id<MSG_ZGC_RESPONSE_TEAM_HELP>.Value, "MSG_ZGC_RESPONSE_TEAM_HELP",OnResponse_MSG_ZGC_RESPONSE_TEAM_HELP);

Parser.AddResponser_Msg(Id<MSG_ZGC_RELIVE_HERO>.Value, "MSG_ZGC_RELIVE_HERO",OnResponse_MSG_ZGC_RELIVE_HERO);

Parser.AddResponser_Msg(Id<MSG_ZGC_TRY_FOLLOW_CAPTAIN>.Value, "MSG_ZGC_TRY_FOLLOW_CAPTAIN",OnResponse_MSG_ZGC_TRY_FOLLOW_CAPTAIN);

Parser.AddResponser_Msg(Id<MSG_ZGC_QUIT_TEAM_INDUNGEON>.Value, "MSG_ZGC_QUIT_TEAM_INDUNGEON",OnResponse_MSG_ZGC_QUIT_TEAM_INDUNGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_MEMBER_LEAVE_MAP>.Value, "MSG_ZGC_MEMBER_LEAVE_MAP",OnResponse_MSG_ZGC_MEMBER_LEAVE_MAP);

Parser.AddResponser_Msg(Id<MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE>.Value, "MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE",OnResponse_MSG_ZGC_NOTIFY_CAPTAIN_MEMBERLEAVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_CREATE_DUGEON>.Value, "MSG_ZGC_CREATE_DUGEON",OnResponse_MSG_ZGC_CREATE_DUGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_LEAVE_DUGEON>.Value, "MSG_ZGC_LEAVE_DUGEON",OnResponse_MSG_ZGC_LEAVE_DUGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_REWARD>.Value, "MSG_ZGC_DUNGEON_REWARD",OnResponse_MSG_ZGC_DUNGEON_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_STOPTIME>.Value, "MSG_ZGC_DUNGEON_STOPTIME",OnResponse_MSG_ZGC_DUNGEON_STOPTIME);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO>.Value, "MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO",OnResponse_MSG_ZGC_TEAM_DUNGEON_ENERGY_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_REENTER_DUNGEON>.Value, "MSG_ZGC_REENTER_DUNGEON",OnResponse_MSG_ZGC_REENTER_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_REVIVE>.Value, "MSG_ZGC_REVIVE",OnResponse_MSG_ZGC_REVIVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_BATTLE_END_TIME>.Value, "MSG_ZGC_BATTLE_END_TIME",OnResponse_MSG_ZGC_BATTLE_END_TIME);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_START>.Value, "MSG_ZGC_DUNGEON_START",OnResponse_MSG_ZGC_DUNGEON_START);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_LOADINGDONE>.Value, "MSG_ZGC_DUNGEON_LOADINGDONE",OnResponse_MSG_ZGC_DUNGEON_LOADINGDONE);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEAMMEMBER_LOADINGDONE>.Value, "MSG_ZGC_TEAMMEMBER_LOADINGDONE",OnResponse_MSG_ZGC_TEAMMEMBER_LOADINGDONE);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_BATTLE_STAGE>.Value, "MSG_ZGC_DUNGEON_BATTLE_STAGE",OnResponse_MSG_ZGC_DUNGEON_BATTLE_STAGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_EQUIPED_HERO>.Value, "MSG_ZGC_DUNGEON_EQUIPED_HERO",OnResponse_MSG_ZGC_DUNGEON_EQUIPED_HERO);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIP_HERO_INFO>.Value, "MSG_ZGC_EQUIP_HERO_INFO",OnResponse_MSG_ZGC_EQUIP_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIP_HERO_SOULRING>.Value, "MSG_ZGC_EQUIP_HERO_SOULRING",OnResponse_MSG_ZGC_EQUIP_HERO_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_MONSTER_GENERATED_WALK>.Value, "MSG_ZGC_MONSTER_GENERATED_WALK",OnResponse_MSG_ZGC_MONSTER_GENERATED_WALK);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_BATTLE_DATA>.Value, "MSG_ZGC_DUNGEON_BATTLE_DATA",OnResponse_MSG_ZGC_DUNGEON_BATTLE_DATA);

Parser.AddResponser_Msg(Id<MSG_ZGC_BATTLE_DATA>.Value, "MSG_ZGC_BATTLE_DATA",OnResponse_MSG_ZGC_BATTLE_DATA);

Parser.AddResponser_Msg(Id<MSG_ZGC_REQUEST_QUIT_DUNGEON>.Value, "MSG_ZGC_REQUEST_QUIT_DUNGEON",OnResponse_MSG_ZGC_REQUEST_QUIT_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_INVITE_FRIEND_JOIN_TEAM>.Value, "MSG_ZGC_INVITE_FRIEND_JOIN_TEAM",OnResponse_MSG_ZGC_INVITE_FRIEND_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON>.Value, "MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON",OnResponse_MSG_ZGC_RSPONSE_VERIFY_QUIT_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_SKIP_BATTLE>.Value, "MSG_ZGC_DUNGEON_SKIP_BATTLE",OnResponse_MSG_ZGC_DUNGEON_SKIP_BATTLE);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_SPEEDUP_END>.Value, "MSG_ZGC_DUNGEON_SPEEDUP_END",OnResponse_MSG_ZGC_DUNGEON_SPEEDUP_END);

Parser.AddResponser_Msg(Id<MSG_ZGC_DUNGEON_SPEED_UP>.Value, "MSG_ZGC_DUNGEON_SPEED_UP",OnResponse_MSG_ZGC_DUNGEON_SPEED_UP);

Parser.AddResponser_Msg(Id<MSG_ZGC_DESTROY_TEAM>.Value, "MSG_ZGC_DESTROY_TEAM",OnResponse_MSG_ZGC_DESTROY_TEAM);

Parser.AddResponser_Msg(Id<MSG_ZGC_ABSORB_SOULRING>.Value, "MSG_ZGC_ABSORB_SOULRING",OnResponse_MSG_ZGC_ABSORB_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_HELP_ABSORB_SOULRING>.Value, "MSG_ZGC_HELP_ABSORB_SOULRING",OnResponse_MSG_ZGC_HELP_ABSORB_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_ABSORBINFO>.Value, "MSG_ZGC_GET_ABSORBINFO",OnResponse_MSG_ZGC_GET_ABSORBINFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CANCEL_ABSORB>.Value, "MSG_ZGC_CANCEL_ABSORB",OnResponse_MSG_ZGC_CANCEL_ABSORB);

Parser.AddResponser_Msg(Id<MSG_ZGC_ABSORB_FINISH>.Value, "MSG_ZGC_ABSORB_FINISH",OnResponse_MSG_ZGC_ABSORB_FINISH);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_HELP_THANKS_LIST>.Value, "MSG_ZGC_GET_HELP_THANKS_LIST",OnResponse_MSG_ZGC_GET_HELP_THANKS_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_THANK_FRIEND>.Value, "MSG_ZGC_THANK_FRIEND",OnResponse_MSG_ZGC_THANK_FRIEND);

Parser.AddResponser_Msg(Id<MSG_ZGC_ENHANCE_SOULRING>.Value, "MSG_ZGC_ENHANCE_SOULRING",OnResponse_MSG_ZGC_ENHANCE_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_All_ABSORBINFO>.Value, "MSG_ZGC_GET_All_ABSORBINFO",OnResponse_MSG_ZGC_GET_All_ABSORBINFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_FRIEND_INFO>.Value, "MSG_ZGC_GET_FRIEND_INFO",OnResponse_MSG_ZGC_GET_FRIEND_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_ONEKEY_ENHANCE_SOULRING>.Value, "MSG_ZGC_ONEKEY_ENHANCE_SOULRING",OnResponse_MSG_ZGC_ONEKEY_ENHANCE_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOW_HERO_SOULRING>.Value, "MSG_ZGC_SHOW_HERO_SOULRING",OnResponse_MSG_ZGC_SHOW_HERO_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_REPLACE_BETTER_SOULRING>.Value, "MSG_ZGC_REPLACE_BETTER_SOULRING",OnResponse_MSG_ZGC_REPLACE_BETTER_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIP_EQUIPMENT_RESULT>.Value, "MSG_ZGC_EQUIP_EQUIPMENT_RESULT",OnResponse_MSG_ZGC_EQUIP_EQUIPMENT_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_ITEM_EQUIPMENT>.Value, "MSG_ZGC_ITEM_EQUIPMENT",OnResponse_MSG_ZGC_ITEM_EQUIPMENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIPMENT_SLOT>.Value, "MSG_ZGC_EQUIPMENT_SLOT",OnResponse_MSG_ZGC_EQUIPMENT_SLOT);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIPMENT_INJECTION>.Value, "MSG_ZGC_EQUIPMENT_INJECTION",OnResponse_MSG_ZGC_EQUIPMENT_INJECTION);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIPMENT_ENCHANTMENT>.Value, "MSG_ZGC_EQUIPMENT_ENCHANTMENT",OnResponse_MSG_ZGC_EQUIPMENT_ENCHANTMENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPGRADE_EQUIPMENT_RESULT>.Value, "MSG_ZGC_UPGRADE_EQUIPMENT_RESULT",OnResponse_MSG_ZGC_UPGRADE_EQUIPMENT_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIPMENT_INJECTION_RESULT>.Value, "MSG_ZGC_EQUIPMENT_INJECTION_RESULT",OnResponse_MSG_ZGC_EQUIPMENT_INJECTION_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_EQUIP_BETTER_EQUIPMENT>.Value, "MSG_ZGC_EQUIP_BETTER_EQUIPMENT",OnResponse_MSG_ZGC_EQUIP_BETTER_EQUIPMENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_NATURE>.Value, "MSG_ZGC_HERO_NATURE",OnResponse_MSG_ZGC_HERO_NATURE);

Parser.AddResponser_Msg(Id<MSG_ZGC_HERO_BATTLEPOWER>.Value, "MSG_ZGC_HERO_BATTLEPOWER",OnResponse_MSG_ZGC_HERO_BATTLEPOWER);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_HERO_POWER>.Value, "MSG_ZGC_GET_HERO_POWER",OnResponse_MSG_ZGC_GET_HERO_POWER);

Parser.AddResponser_Msg(Id<MSG_ZGC_DELEGATION_LIST>.Value, "MSG_ZGC_DELEGATION_LIST",OnResponse_MSG_ZGC_DELEGATION_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_DELEGATE_HEROS>.Value, "MSG_ZGC_DELEGATE_HEROS",OnResponse_MSG_ZGC_DELEGATE_HEROS);

Parser.AddResponser_Msg(Id<MSG_ZGC_COMPLETE_DELEGATION>.Value, "MSG_ZGC_COMPLETE_DELEGATION",OnResponse_MSG_ZGC_COMPLETE_DELEGATION);

Parser.AddResponser_Msg(Id<MSG_ZGC_DELEGATION_REWARDS>.Value, "MSG_ZGC_DELEGATION_REWARDS",OnResponse_MSG_ZGC_DELEGATION_REWARDS);

Parser.AddResponser_Msg(Id<MSG_ZGC_DELEGATION_DAILY_REFRESH>.Value, "MSG_ZGC_DELEGATION_DAILY_REFRESH",OnResponse_MSG_ZGC_DELEGATION_DAILY_REFRESH);

Parser.AddResponser_Msg(Id<MSG_ZGC_REFRESH_DELEGATION>.Value, "MSG_ZGC_REFRESH_DELEGATION",OnResponse_MSG_ZGC_REFRESH_DELEGATION);

Parser.AddResponser_Msg(Id<MSG_ZGC_BUY_DELEGATION_COUNT>.Value, "MSG_ZGC_BUY_DELEGATION_COUNT",OnResponse_MSG_ZGC_BUY_DELEGATION_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_HUNTING_INFO>.Value, "MSG_ZGC_HUNTING_INFO",OnResponse_MSG_ZGC_HUNTING_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_BATTLE_START_TIME>.Value, "MSG_ZGC_BATTLE_START_TIME",OnResponse_MSG_ZGC_BATTLE_START_TIME);

Parser.AddResponser_Msg(Id<MSG_ZGC_HUNTING_DROP_SOULRING>.Value, "MSG_ZGC_HUNTING_DROP_SOULRING",OnResponse_MSG_ZGC_HUNTING_DROP_SOULRING);

Parser.AddResponser_Msg(Id<MSG_ZGC_HUNTING_CHALLENBGE_COUNT>.Value, "MSG_ZGC_HUNTING_CHALLENBGE_COUNT",OnResponse_MSG_ZGC_HUNTING_CHALLENBGE_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_HUNTING_SWEEP>.Value, "MSG_ZGC_HUNTING_SWEEP",OnResponse_MSG_ZGC_HUNTING_SWEEP);

Parser.AddResponser_Msg(Id<MSG_ZGC_CONTINUE_HUNTING>.Value, "MSG_ZGC_CONTINUE_HUNTING",OnResponse_MSG_ZGC_CONTINUE_HUNTING);

Parser.AddResponser_Msg(Id<MSG_ZGC_HUNTING_ACTICITY_SWEEP>.Value, "MSG_ZGC_HUNTING_ACTICITY_SWEEP",OnResponse_MSG_ZGC_HUNTING_ACTICITY_SWEEP);

Parser.AddResponser_Msg(Id<MSG_ZGC_HUNTING_ACTICITY_UNLOCK>.Value, "MSG_ZGC_HUNTING_ACTICITY_UNLOCK",OnResponse_MSG_ZGC_HUNTING_ACTICITY_UNLOCK);

Parser.AddResponser_Msg(Id<MSG_ZGC_INTERGRAL_BOSS_STATE>.Value, "MSG_ZGC_INTERGRAL_BOSS_STATE",OnResponse_MSG_ZGC_INTERGRAL_BOSS_STATE);

Parser.AddResponser_Msg(Id<MSG_ZGC_INTERGRAL_BOSS_INFO>.Value, "MSG_ZGC_INTERGRAL_BOSS_INFO",OnResponse_MSG_ZGC_INTERGRAL_BOSS_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_NPC_DISAPPEAR>.Value, "MSG_ZGC_NPC_DISAPPEAR",OnResponse_MSG_ZGC_NPC_DISAPPEAR);

Parser.AddResponser_Msg(Id<MSG_ZGC_NPC_APPEAR>.Value, "MSG_ZGC_NPC_APPEAR",OnResponse_MSG_ZGC_NPC_APPEAR);

Parser.AddResponser_Msg(Id<MSG_ZGC_INTERGRAL_BOSS_KILLINFO>.Value, "MSG_ZGC_INTERGRAL_BOSS_KILLINFO",OnResponse_MSG_ZGC_INTERGRAL_BOSS_KILLINFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_ARENA_MANAGER>.Value, "MSG_ZGC_ARENA_MANAGER",OnResponse_MSG_ZGC_ARENA_MANAGER);

Parser.AddResponser_Msg(Id<MSG_ZGC_SAVE_DEFEMSIVE>.Value, "MSG_ZGC_SAVE_DEFEMSIVE",OnResponse_MSG_ZGC_SAVE_DEFEMSIVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_RESET_ARENA_FIGHT_TIME>.Value, "MSG_ZGC_RESET_ARENA_FIGHT_TIME",OnResponse_MSG_ZGC_RESET_ARENA_FIGHT_TIME);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_RANK_LEVEL_REWARD>.Value, "MSG_ZGC_GET_RANK_LEVEL_REWARD",OnResponse_MSG_ZGC_GET_RANK_LEVEL_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_ARENA_CHALLENGERS>.Value, "MSG_ZGC_GET_ARENA_CHALLENGERS",OnResponse_MSG_ZGC_GET_ARENA_CHALLENGERS);

Parser.AddResponser_Msg(Id<MSG_ZGC_ARENA_RANK_INFO_LIST>.Value, "MSG_ZGC_ARENA_RANK_INFO_LIST",OnResponse_MSG_ZGC_ARENA_RANK_INFO_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_ARENA_CHALLENGER_HERO_INFO>.Value, "MSG_ZGC_ARENA_CHALLENGER_HERO_INFO",OnResponse_MSG_ZGC_ARENA_CHALLENGER_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO>.Value, "MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO",OnResponse_MSG_ZR_ADD_ARENA_CHALLENGER_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_ZRZ_RETURN_ARENA_CHALLENGER>.Value, "MSG_ZRZ_RETURN_ARENA_CHALLENGER",OnResponse_MSG_ZRZ_RETURN_ARENA_CHALLENGER);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHALLENGER_RANK_CHANGE>.Value, "MSG_ZGC_CHALLENGER_RANK_CHANGE",OnResponse_MSG_ZGC_CHALLENGER_RANK_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHALLENGE_RESULT>.Value, "MSG_ZGC_CHALLENGE_RESULT",OnResponse_MSG_ZGC_CHALLENGE_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_SECRET_AREA_INFO>.Value, "MSG_ZGC_SECRET_AREA_INFO",OnResponse_MSG_ZGC_SECRET_AREA_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_SECRET_AREA_SWEEP>.Value, "MSG_ZGC_SECRET_AREA_SWEEP",OnResponse_MSG_ZGC_SECRET_AREA_SWEEP);

Parser.AddResponser_Msg(Id<MSG_ZGC_SECRET_AREA_RANK_INFO>.Value, "MSG_ZGC_SECRET_AREA_RANK_INFO",OnResponse_MSG_ZGC_SECRET_AREA_RANK_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_SECRET_AREA_RANK_LIST>.Value, "MSG_ZGC_SECRET_AREA_RANK_LIST",OnResponse_MSG_ZGC_SECRET_AREA_RANK_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_SECRET_AREA_CONT_FIGHT>.Value, "MSG_ZGC_SECRET_AREA_CONT_FIGHT",OnResponse_MSG_ZGC_SECRET_AREA_CONT_FIGHT);

Parser.AddResponser_Msg(Id<MSG_ZGC_PASSCARD_PANEL_INFO>.Value, "MSG_ZGC_PASSCARD_PANEL_INFO",OnResponse_MSG_ZGC_PASSCARD_PANEL_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT>.Value, "MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT",OnResponse_MSG_ZGC_PASSCARD_LEVEL_REWARD_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT>.Value, "MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT",OnResponse_MSG_ZGC_PASSCARD_DAILY_REWARD_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT>.Value, "MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT",OnResponse_MSG_ZGC_PASSCARD_RECHARGE_LEVEL_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_PASSCARD_RECHARGE_RESULT>.Value, "MSG_ZGC_PASSCARD_RECHARGE_RESULT",OnResponse_MSG_ZGC_PASSCARD_RECHARGE_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_PASSCARD_TASK>.Value, "MSG_ZGC_PASSCARD_TASK",OnResponse_MSG_ZGC_PASSCARD_TASK);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPDATE_PASSCARD_TASK>.Value, "MSG_ZGC_UPDATE_PASSCARD_TASK",OnResponse_MSG_ZGC_UPDATE_PASSCARD_TASK);

Parser.AddResponser_Msg(Id<MSG_ZGC_PASSCARD_REWORDED_SEGMENT>.Value, "MSG_ZGC_PASSCARD_REWORDED_SEGMENT",OnResponse_MSG_ZGC_PASSCARD_REWORDED_SEGMENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_DRAW_HERO>.Value, "MSG_ZGC_DRAW_HERO",OnResponse_MSG_ZGC_DRAW_HERO);

Parser.AddResponser_Msg(Id<MSG_ZGC_ACTIVATE_HERO_COMBO>.Value, "MSG_ZGC_ACTIVATE_HERO_COMBO",OnResponse_MSG_ZGC_ACTIVATE_HERO_COMBO);

Parser.AddResponser_Msg(Id<MSG_ZGC_DRAW_MANAGER>.Value, "MSG_ZGC_DRAW_MANAGER",OnResponse_MSG_ZGC_DRAW_MANAGER);

Parser.AddResponser_Msg(Id<MSG_ZGC_DRAW_ITEN>.Value, "MSG_ZGC_DRAW_ITEN",OnResponse_MSG_ZGC_DRAW_ITEN);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAPTER_INFO>.Value, "MSG_ZGC_CHAPTER_INFO",OnResponse_MSG_ZGC_CHAPTER_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAPTER_REWARD>.Value, "MSG_ZGC_CHAPTER_REWARD",OnResponse_MSG_ZGC_CHAPTER_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAPTER_SWEEP>.Value, "MSG_ZGC_CHAPTER_SWEEP",OnResponse_MSG_ZGC_CHAPTER_SWEEP);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAPTER_BUY_POWER>.Value, "MSG_ZGC_CHAPTER_BUY_POWER",OnResponse_MSG_ZGC_CHAPTER_BUY_POWER);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAPTER_NEXT_PAGE>.Value, "MSG_ZGC_CHAPTER_NEXT_PAGE",OnResponse_MSG_ZGC_CHAPTER_NEXT_PAGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHAPTER_REWATRD_REDDOT>.Value, "MSG_ZGC_CHAPTER_REWATRD_REDDOT",OnResponse_MSG_ZGC_CHAPTER_REWATRD_REDDOT);

Parser.AddResponser_Msg(Id<MSG_ZGC_BENEFIT_INFO>.Value, "MSG_ZGC_BENEFIT_INFO",OnResponse_MSG_ZGC_BENEFIT_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_BENEFIT_SWEEP>.Value, "MSG_ZGC_BENEFIT_SWEEP",OnResponse_MSG_ZGC_BENEFIT_SWEEP);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_HERO_INFO>.Value, "MSG_ZGC_GOD_HERO_INFO",OnResponse_MSG_ZGC_GOD_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_GOD_HERO_INFO>.Value, "MSG_GOD_HERO_INFO",OnResponse_MSG_GOD_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_BUY_POWER>.Value, "MSG_ZGC_GOD_PATH_BUY_POWER",OnResponse_MSG_ZGC_GOD_PATH_BUY_POWER);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START>.Value, "MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START",OnResponse_MSG_ZGC_GOD_PATH_SEVEN_FIGHT_START);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_USE_ITEM>.Value, "MSG_ZGC_GOD_PATH_USE_ITEM",OnResponse_MSG_ZGC_GOD_PATH_USE_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY>.Value, "MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY",OnResponse_MSG_ZGC_GOD_PATH_TRAIN_BODY_BUY);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_TRAIN_BODY>.Value, "MSG_ZGC_GOD_PATH_TRAIN_BODY",OnResponse_MSG_ZGC_GOD_PATH_TRAIN_BODY);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_FINISH_STAGE_TASK>.Value, "MSG_ZGC_GOD_FINISH_STAGE_TASK",OnResponse_MSG_ZGC_GOD_FINISH_STAGE_TASK);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE>.Value, "MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE",OnResponse_MSG_ZGC_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART>.Value, "MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART",OnResponse_MSG_ZGC_GOD_PATH_BUY_OCEAN_HEART);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART>.Value, "MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART",OnResponse_MSG_ZGC_GOD_PATH_REPAINT_OCEAN_HEART);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW>.Value, "MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW",OnResponse_MSG_ZGC_GOD_PATH_OCEAN_HEART_DRAW);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_BUY_TRIDENT>.Value, "MSG_ZGC_GOD_PATH_BUY_TRIDENT",OnResponse_MSG_ZGC_GOD_PATH_BUY_TRIDENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_USE_TRIDENT>.Value, "MSG_ZGC_GOD_PATH_USE_TRIDENT",OnResponse_MSG_ZGC_GOD_PATH_USE_TRIDENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_TRIDENT_RESULT>.Value, "MSG_ZGC_GOD_PATH_TRIDENT_RESULT",OnResponse_MSG_ZGC_GOD_PATH_TRIDENT_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_PUSH_TRIDENT>.Value, "MSG_ZGC_GOD_PATH_PUSH_TRIDENT",OnResponse_MSG_ZGC_GOD_PATH_PUSH_TRIDENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_LIGHT_PUZZLE>.Value, "MSG_ZGC_GOD_PATH_LIGHT_PUZZLE",OnResponse_MSG_ZGC_GOD_PATH_LIGHT_PUZZLE);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP>.Value, "MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP",OnResponse_MSG_ZGC_GOD_PATH_ACROSS_OCEAN_SWEEP);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON>.Value, "MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON",OnResponse_MSG_ZGC_GOD_PATH_ACROSS_OCEAN_NEW_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_HEIGHT_ROCK>.Value, "MSG_ZGC_GOD_PATH_HEIGHT_ROCK",OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_ROCK);

Parser.AddResponser_Msg(Id<MSG_GOD_PATH_HEIGHT_ROCK_EVENT>.Value, "MSG_GOD_PATH_HEIGHT_ROCK_EVENT",OnResponse_MSG_GOD_PATH_HEIGHT_ROCK_EVENT);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM>.Value, "MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM",OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_USE_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM>.Value, "MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM",OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_BUY_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD>.Value, "MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD",OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_BUY_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD>.Value, "MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD",OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_GET_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO>.Value, "MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO",OnResponse_MSG_ZGC_GOD_PATH_HEIGHT_REWARD_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_WELFARE_TRIGGER_INFO>.Value, "MSG_ZGC_WELFARE_TRIGGER_INFO",OnResponse_MSG_ZGC_WELFARE_TRIGGER_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_WELFARE_TRIGGER_CHANGE>.Value, "MSG_ZGC_WELFARE_TRIGGER_CHANGE",OnResponse_MSG_ZGC_WELFARE_TRIGGER_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_WELFARE_TRIGGER_STATE>.Value, "MSG_ZGC_WELFARE_TRIGGER_STATE",OnResponse_MSG_ZGC_WELFARE_TRIGGER_STATE);

Parser.AddResponser_Msg(Id<MSG_ZGC_CROSS_BATTLE_MANAGER>.Value, "MSG_ZGC_CROSS_BATTLE_MANAGER",OnResponse_MSG_ZGC_CROSS_BATTLE_MANAGER);

Parser.AddResponser_Msg(Id<MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE>.Value, "MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE",OnResponse_MSG_ZGC_SAVE_CROSS_BATTLE_DEFEMSIVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD>.Value, "MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD",OnResponse_MSG_ZGC_GET_CROSS_BATTLE_ACTIVE_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD>.Value, "MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD",OnResponse_MSG_ZGC_GET_CROSS_BATTLE_PRELIMINARY_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST>.Value, "MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST",OnResponse_MSG_ZGC_CROSS_BATTLE_RANK_INFO_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS>.Value, "MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS",OnResponse_MSG_ZGC_GET_CROSS_BATTLE_FINALS_INFOS);

Parser.AddResponser_Msg(Id<MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO>.Value, "MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO",OnResponse_MSG_ZGC_CROSS_BATTLE_CHALLENGER_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOW_CROSS_LEADER_INFO>.Value, "MSG_ZGC_SHOW_CROSS_LEADER_INFO",OnResponse_MSG_ZGC_SHOW_CROSS_LEADER_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPDATE_CROSS_QUEUE>.Value, "MSG_ZGC_UPDATE_CROSS_QUEUE",OnResponse_MSG_ZGC_UPDATE_CROSS_QUEUE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO>.Value, "MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO",OnResponse_MSG_ZGC_SHOW_CROSS_BATTLE_FINALS_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO>.Value, "MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO",OnResponse_MSG_ZGC_CROSS_BATTLE_CHALLENGER_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_CROSS_VIDEO>.Value, "MSG_ZGC_GET_CROSS_VIDEO",OnResponse_MSG_ZGC_GET_CROSS_VIDEO);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD>.Value, "MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD",OnResponse_MSG_ZGC_GET_CROSS_BATTLE_SERVER_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD>.Value, "MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD",OnResponse_MSG_ZGC_NEW_CROSS_BATTLE_SERVER_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_GUESSING_INFO>.Value, "MSG_ZGC_GET_GUESSING_INFO",OnResponse_MSG_ZGC_GET_GUESSING_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CROSS_GUESSING_CHOOSE>.Value, "MSG_ZGC_CROSS_GUESSING_CHOOSE",OnResponse_MSG_ZGC_CROSS_GUESSING_CHOOSE);

Parser.AddResponser_Msg(Id<MSG_ZGC_WISHPOOL_INFO>.Value, "MSG_ZGC_WISHPOOL_INFO",OnResponse_MSG_ZGC_WISHPOOL_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_USINIG_WISHPOOL>.Value, "MSG_ZGC_USINIG_WISHPOOL",OnResponse_MSG_ZGC_USINIG_WISHPOOL);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMPBUILD_INFO>.Value, "MSG_ZGC_CAMPBUILD_INFO",OnResponse_MSG_ZGC_CAMPBUILD_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_SYNC_CAMPBUILD_INFO>.Value, "MSG_ZGC_SYNC_CAMPBUILD_INFO",OnResponse_MSG_ZGC_SYNC_CAMPBUILD_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMPBUILD_GO>.Value, "MSG_ZGC_CAMPBUILD_GO",OnResponse_MSG_ZGC_CAMPBUILD_GO);

Parser.AddResponser_Msg(Id<MSG_ZGC_BUY_CAMPBUILD_GO_COUNT>.Value, "MSG_ZGC_BUY_CAMPBUILD_GO_COUNT",OnResponse_MSG_ZGC_BUY_CAMPBUILD_GO_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMPBUILD_RANK_LIST>.Value, "MSG_ZGC_CAMPBUILD_RANK_LIST",OnResponse_MSG_ZGC_CAMPBUILD_RANK_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_OPEN_CAMPBUILD_BOX>.Value, "MSG_ZGC_OPEN_CAMPBUILD_BOX",OnResponse_MSG_ZGC_OPEN_CAMPBUILD_BOX);

Parser.AddResponser_Msg(Id<MSG_ZGC_SYNC_CAMPBATTLE>.Value, "MSG_ZGC_SYNC_CAMPBATTLE",OnResponse_MSG_ZGC_SYNC_CAMPBATTLE);

Parser.AddResponser_Msg(Id<MSG_ZGC_FORT_INFO>.Value, "MSG_ZGC_FORT_INFO",OnResponse_MSG_ZGC_FORT_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMPBATTLE_RANK_LIST>.Value, "MSG_ZGC_CAMPBATTLE_RANK_LIST",OnResponse_MSG_ZGC_CAMPBATTLE_RANK_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_CREATE_DUNGEON>.Value, "MSG_ZGC_CAMP_CREATE_DUNGEON",OnResponse_MSG_ZGC_CAMP_CREATE_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_RANK_LIST_BY_TYPE>.Value, "MSG_ZGC_CAMP_RANK_LIST_BY_TYPE",OnResponse_MSG_ZGC_CAMP_RANK_LIST_BY_TYPE);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHECK_IN_BATTLE_RANK>.Value, "MSG_ZGC_CHECK_IN_BATTLE_RANK",OnResponse_MSG_ZGC_CHECK_IN_BATTLE_RANK);

Parser.AddResponser_Msg(Id<MSG_ZGC_USE_NATURE_ITEM>.Value, "MSG_ZGC_USE_NATURE_ITEM",OnResponse_MSG_ZGC_USE_NATURE_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMP_BOX_COUNT>.Value, "MSG_ZGC_CAMP_BOX_COUNT",OnResponse_MSG_ZGC_CAMP_BOX_COUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPDATE_DEFENSIVE_QUEUE>.Value, "MSG_ZGC_UPDATE_DEFENSIVE_QUEUE",OnResponse_MSG_ZGC_UPDATE_DEFENSIVE_QUEUE);

Parser.AddResponser_Msg(Id<MSG_ZGC_GIVEUP_FORT>.Value, "MSG_ZGC_GIVEUP_FORT",OnResponse_MSG_ZGC_GIVEUP_FORT);

Parser.AddResponser_Msg(Id<MSG_ZGC_HOLD_FORT>.Value, "MSG_ZGC_HOLD_FORT",OnResponse_MSG_ZGC_HOLD_FORT);

Parser.AddResponser_Msg(Id<MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST>.Value, "MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST",OnResponse_MSG_ZGC_CAMPBATTLE_ANNOUNCE_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_INFO>.Value, "MSG_ZGC_TOWER_INFO",OnResponse_MSG_ZGC_TOWER_INFO);

Parser.AddResponser_Msg(Id<MSG_TOWER_NODE_INFO>.Value, "MSG_TOWER_NODE_INFO",OnResponse_MSG_TOWER_NODE_INFO);

Parser.AddResponser_Msg(Id<MSG_TOWER_TASK_INFO>.Value, "MSG_TOWER_TASK_INFO",OnResponse_MSG_TOWER_TASK_INFO);

Parser.AddResponser_Msg(Id<MSG_TOWER_TASK_ITEM_INFO>.Value, "MSG_TOWER_TASK_ITEM_INFO",OnResponse_MSG_TOWER_TASK_ITEM_INFO);

Parser.AddResponser_Msg(Id<MSG_TOWER_HERO_HP>.Value, "MSG_TOWER_HERO_HP",OnResponse_MSG_TOWER_HERO_HP);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_REWARD>.Value, "MSG_ZGC_TOWER_REWARD",OnResponse_MSG_ZGC_TOWER_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_TIME>.Value, "MSG_ZGC_TOWER_TIME",OnResponse_MSG_ZGC_TOWER_TIME);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_EXECUTE_TASK>.Value, "MSG_ZGC_TOWER_EXECUTE_TASK",OnResponse_MSG_ZGC_TOWER_EXECUTE_TASK);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_SELECT_BUFF>.Value, "MSG_ZGC_TOWER_SELECT_BUFF",OnResponse_MSG_ZGC_TOWER_SELECT_BUFF);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_BUFF>.Value, "MSG_ZGC_TOWER_BUFF",OnResponse_MSG_ZGC_TOWER_BUFF);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_RANDOM_BUFF>.Value, "MSG_ZGC_TOWER_RANDOM_BUFF",OnResponse_MSG_ZGC_TOWER_RANDOM_BUFF);

Parser.AddResponser_Msg(Id<MSG_ZGC_UPDATE_TOWER_HERO_POS>.Value, "MSG_ZGC_UPDATE_TOWER_HERO_POS",OnResponse_MSG_ZGC_UPDATE_TOWER_HERO_POS);

Parser.AddResponser_Msg(Id<MSG_ZGC_INIT_TOWER_HERO_INFO>.Value, "MSG_ZGC_INIT_TOWER_HERO_INFO",OnResponse_MSG_ZGC_INIT_TOWER_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_HERO_ENERGY>.Value, "MSG_ZGC_TOWER_HERO_ENERGY",OnResponse_MSG_ZGC_TOWER_HERO_ENERGY);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_HERO_REVIVE>.Value, "MSG_ZGC_TOWER_HERO_REVIVE",OnResponse_MSG_ZGC_TOWER_HERO_REVIVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_DUNGOEN_GROWTH>.Value, "MSG_ZGC_TOWER_DUNGOEN_GROWTH",OnResponse_MSG_ZGC_TOWER_DUNGOEN_GROWTH);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH>.Value, "MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH",OnResponse_MSG_ZGC_TOWER_DUNGOEN_TASK_GROWTH);

Parser.AddResponser_Msg(Id<MSG_ZGC_TOWER_SHOP_ITEM>.Value, "MSG_ZGC_TOWER_SHOP_ITEM",OnResponse_MSG_ZGC_TOWER_SHOP_ITEM);

Parser.AddResponser_Msg(Id<MSG_ZGC_RANK_LIST_BY_TYPE>.Value, "MSG_ZGC_RANK_LIST_BY_TYPE",OnResponse_MSG_ZGC_RANK_LIST_BY_TYPE);

Parser.AddResponser_Msg(Id<MSG_ZGC_NEW_RANK_REWARD>.Value, "MSG_ZGC_NEW_RANK_REWARD",OnResponse_MSG_ZGC_NEW_RANK_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_RANK_REWARD_LIST>.Value, "MSG_ZGC_RANK_REWARD_LIST",OnResponse_MSG_ZGC_RANK_REWARD_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_RANK_REWARD>.Value, "MSG_ZGC_GET_RANK_REWARD",OnResponse_MSG_ZGC_GET_RANK_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_RANK_REWARD_PAGE>.Value, "MSG_ZGC_RANK_REWARD_PAGE",OnResponse_MSG_ZGC_RANK_REWARD_PAGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_TRANSFER_ENTER_MAP>.Value, "MSG_ZGC_TRANSFER_ENTER_MAP",OnResponse_MSG_ZGC_TRANSFER_ENTER_MAP);

Parser.AddResponser_Msg(Id<MSG_ZGC_AUTOPATHFINDING>.Value, "MSG_ZGC_AUTOPATHFINDING",OnResponse_MSG_ZGC_AUTOPATHFINDING);

Parser.AddResponser_Msg(Id<MSG_ZGC_ONHOOK_INFO>.Value, "MSG_ZGC_ONHOOK_INFO",OnResponse_MSG_ZGC_ONHOOK_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_ONHOOK_GET_REWARD>.Value, "MSG_ZGC_ONHOOK_GET_REWARD",OnResponse_MSG_ZGC_ONHOOK_GET_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_PUSHFIGURE_INFO>.Value, "MSG_ZGC_PUSHFIGURE_INFO",OnResponse_MSG_ZGC_PUSHFIGURE_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_PUSHFIGURE_FINISHTASK>.Value, "MSG_ZGC_PUSHFIGURE_FINISHTASK",OnResponse_MSG_ZGC_PUSHFIGURE_FINISHTASK);

Parser.AddResponser_Msg(Id<MSG_ZGC_OPEN_RESONANCE_GRID>.Value, "MSG_ZGC_OPEN_RESONANCE_GRID",OnResponse_MSG_ZGC_OPEN_RESONANCE_GRID);

Parser.AddResponser_Msg(Id<MSG_ZGC_ADD_RESONANCE>.Value, "MSG_ZGC_ADD_RESONANCE",OnResponse_MSG_ZGC_ADD_RESONANCE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SUB_RESONANCE>.Value, "MSG_ZGC_SUB_RESONANCE",OnResponse_MSG_ZGC_SUB_RESONANCE);

Parser.AddResponser_Msg(Id<MSG_ZGC_RESONANCE_GRID_INFO>.Value, "MSG_ZGC_RESONANCE_GRID_INFO",OnResponse_MSG_ZGC_RESONANCE_GRID_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_RESONANCE_LEVEL>.Value, "MSG_ZGC_RESONANCE_LEVEL",OnResponse_MSG_ZGC_RESONANCE_LEVEL);

Parser.AddResponser_Msg(Id<MSG_ZGC_GIFT_CODE_REWARD>.Value, "MSG_ZGC_GIFT_CODE_REWARD",OnResponse_MSG_ZGC_GIFT_CODE_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_CHECK_CODE_UNIQUE>.Value, "MSG_ZGC_CHECK_CODE_UNIQUE",OnResponse_MSG_ZGC_CHECK_CODE_UNIQUE);

Parser.AddResponser_Msg(Id<MSG_ZGC_GIFT_INFO>.Value, "MSG_ZGC_GIFT_INFO",OnResponse_MSG_ZGC_GIFT_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_RECHARGE_GIFT>.Value, "MSG_ZGC_RECHARGE_GIFT",OnResponse_MSG_ZGC_RECHARGE_GIFT);

Parser.AddResponser_Msg(Id<MSG_ZGC_REFRESH_GIFT>.Value, "MSG_ZGC_REFRESH_GIFT",OnResponse_MSG_ZGC_REFRESH_GIFT);

Parser.AddResponser_Msg(Id<MSG_ZGC_TEST_RECHARGE>.Value, "MSG_ZGC_TEST_RECHARGE",OnResponse_MSG_ZGC_TEST_RECHARGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_RECEIVE_RECHARGE_REWARD>.Value, "MSG_ZGC_RECEIVE_RECHARGE_REWARD",OnResponse_MSG_ZGC_RECEIVE_RECHARGE_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_GIFT_OPEN>.Value, "MSG_ZGC_GIFT_OPEN",OnResponse_MSG_ZGC_GIFT_OPEN);

Parser.AddResponser_Msg(Id<MSG_ZGC_LIMIT_TIME_GIFTS>.Value, "MSG_ZGC_LIMIT_TIME_GIFTS",OnResponse_MSG_ZGC_LIMIT_TIME_GIFTS);

Parser.AddResponser_Msg(Id<MSG_ZGC_USE_RECHARGE_TOKEN>.Value, "MSG_ZGC_USE_RECHARGE_TOKEN",OnResponse_MSG_ZGC_USE_RECHARGE_TOKEN);

Parser.AddResponser_Msg(Id<MSG_ZGC_RESET_DOUBLE_FLAG>.Value, "MSG_ZGC_RESET_DOUBLE_FLAG",OnResponse_MSG_ZGC_RESET_DOUBLE_FLAG);

Parser.AddResponser_Msg(Id<MSG_ZGC_RESET_RECHARGE_DISCOUNT>.Value, "MSG_ZGC_RESET_RECHARGE_DISCOUNT",OnResponse_MSG_ZGC_RESET_RECHARGE_DISCOUNT);

Parser.AddResponser_Msg(Id<MSG_ZGC_BROTHERS_INVITE>.Value, "MSG_ZGC_BROTHERS_INVITE",OnResponse_MSG_ZGC_BROTHERS_INVITE);

Parser.AddResponser_Msg(Id<MSG_ZGC_BROTHERS_RESPONSE>.Value, "MSG_ZGC_BROTHERS_RESPONSE",OnResponse_MSG_ZGC_BROTHERS_RESPONSE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SYNC_BROTHERS_LIST>.Value, "MSG_ZGC_SYNC_BROTHERS_LIST",OnResponse_MSG_ZGC_SYNC_BROTHERS_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_SYNC_BROTHERS_INVITER_LIST>.Value, "MSG_ZGC_SYNC_BROTHERS_INVITER_LIST",OnResponse_MSG_ZGC_SYNC_BROTHERS_INVITER_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_BROTHERS_REMOVE>.Value, "MSG_ZGC_BROTHERS_REMOVE",OnResponse_MSG_ZGC_BROTHERS_REMOVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_INVITE>.Value, "MSG_ZGC_FRIEND_INVITE",OnResponse_MSG_ZGC_FRIEND_INVITE);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_RESPONSE>.Value, "MSG_ZGC_FRIEND_RESPONSE",OnResponse_MSG_ZGC_FRIEND_RESPONSE);

Parser.AddResponser_Msg(Id<MSG_ZGC_SYNC_FRIEND_INVITER_LIST>.Value, "MSG_ZGC_SYNC_FRIEND_INVITER_LIST",OnResponse_MSG_ZGC_SYNC_FRIEND_INVITER_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_FRIEND_REMOVE>.Value, "MSG_ZGC_FRIEND_REMOVE",OnResponse_MSG_ZGC_FRIEND_REMOVE);

Parser.AddResponser_Msg(Id<MSG_ZGC_ONEKEY_IGNORE_INVITER>.Value, "MSG_ZGC_ONEKEY_IGNORE_INVITER",OnResponse_MSG_ZGC_ONEKEY_IGNORE_INVITER);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOVEL_GAME_REWARDS>.Value, "MSG_ZGC_SHOVEL_GAME_REWARDS",OnResponse_MSG_ZGC_SHOVEL_GAME_REWARDS);

Parser.AddResponser_Msg(Id<MSG_ZGC_LIGHT_TREASURE_PUZZLE>.Value, "MSG_ZGC_LIGHT_TREASURE_PUZZLE",OnResponse_MSG_ZGC_LIGHT_TREASURE_PUZZLE);

Parser.AddResponser_Msg(Id<MSG_ZGC_RANDOM_PUZZLE>.Value, "MSG_ZGC_RANDOM_PUZZLE",OnResponse_MSG_ZGC_RANDOM_PUZZLE);

Parser.AddResponser_Msg(Id<MSG_ZGC_TREASURE_PUZZLE_REWARD>.Value, "MSG_ZGC_TREASURE_PUZZLE_REWARD",OnResponse_MSG_ZGC_TREASURE_PUZZLE_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOVEL_TREASURE_FLY>.Value, "MSG_ZGC_SHOVEL_TREASURE_FLY",OnResponse_MSG_ZGC_SHOVEL_TREASURE_FLY);

Parser.AddResponser_Msg(Id<MSG_ZGC_SHOVEL_GAME_START>.Value, "MSG_ZGC_SHOVEL_GAME_START",OnResponse_MSG_ZGC_SHOVEL_GAME_START);

Parser.AddResponser_Msg(Id<MSG_ZGC_CONTRIBUTION_INFO>.Value, "MSG_ZGC_CONTRIBUTION_INFO",OnResponse_MSG_ZGC_CONTRIBUTION_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_CONTRIBUTION_REWARD>.Value, "MSG_ZGC_GET_CONTRIBUTION_REWARD",OnResponse_MSG_ZGC_GET_CONTRIBUTION_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_THEME_PASS_LIST>.Value, "MSG_ZGC_THEME_PASS_LIST",OnResponse_MSG_ZGC_THEME_PASS_LIST);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_THEMEPASS_REWARD>.Value, "MSG_ZGC_GET_THEMEPASS_REWARD",OnResponse_MSG_ZGC_GET_THEMEPASS_REWARD);

Parser.AddResponser_Msg(Id<MSG_ZGC_BUY_THEMEPASS_RESULT>.Value, "MSG_ZGC_BUY_THEMEPASS_RESULT",OnResponse_MSG_ZGC_BUY_THEMEPASS_RESULT);

Parser.AddResponser_Msg(Id<MSG_ZGC_THEMEPASS_EXP_CHANGE>.Value, "MSG_ZGC_THEMEPASS_EXP_CHANGE",OnResponse_MSG_ZGC_THEMEPASS_EXP_CHANGE);

Parser.AddResponser_Msg(Id<MSG_ZGC_VIDEO_BTTLE_INFO>.Value, "MSG_ZGC_VIDEO_BTTLE_INFO",OnResponse_MSG_ZGC_VIDEO_BTTLE_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_VIDEO_SHOW_INFO>.Value, "MSG_ZGC_VIDEO_SHOW_INFO",OnResponse_MSG_ZGC_VIDEO_SHOW_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_BATTLE_FPS>.Value, "MSG_ZGC_BATTLE_FPS",OnResponse_MSG_ZGC_BATTLE_FPS);

Parser.AddResponser_Msg(Id<MSG_ZGC_BATTLE_RESULT_FPS>.Value, "MSG_ZGC_BATTLE_RESULT_FPS",OnResponse_MSG_ZGC_BATTLE_RESULT_FPS);

Parser.AddResponser_Msg(Id<MSG_ZGC_VIDEO_INFO>.Value, "MSG_ZGC_VIDEO_INFO",OnResponse_MSG_ZGC_VIDEO_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_THEME_BOSS_INFO>.Value, "MSG_ZGC_THEME_BOSS_INFO",OnResponse_MSG_ZGC_THEME_BOSS_INFO);

Parser.AddResponser_Msg(Id<MSG_ZGC_THEMEBOSS_DUNGEON>.Value, "MSG_ZGC_THEMEBOSS_DUNGEON",OnResponse_MSG_ZGC_THEMEBOSS_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_ZGC_GET_THEMEBOSS_REWARD>.Value, "MSG_ZGC_GET_THEMEBOSS_REWARD",OnResponse_MSG_ZGC_GET_THEMEBOSS_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_CHARACTER_LIST>.Value, "MSG_CG_CHARACTER_LIST",OnResponse_MSG_CG_CHARACTER_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_CREATE_CHARACTER>.Value, "MSG_CG_CREATE_CHARACTER",OnResponse_MSG_CG_CREATE_CHARACTER);

Parser.AddResponser_Msg(Id<MSG_CG_TO_ZONE>.Value, "MSG_CG_TO_ZONE",OnResponse_MSG_CG_TO_ZONE);

Parser.AddResponser_Msg(Id<MSG_CG_MAP_LOADING_DONE>.Value, "MSG_CG_MAP_LOADING_DONE",OnResponse_MSG_CG_MAP_LOADING_DONE);

Parser.AddResponser_Msg(Id<MSG_CG_HEARTBEAT>.Value, "MSG_CG_HEARTBEAT",OnResponse_MSG_CG_HEARTBEAT);

Parser.AddResponser_Msg(Id<MSG_CG_SHIP_STEP>.Value, "MSG_CG_SHIP_STEP",OnResponse_MSG_CG_SHIP_STEP);

Parser.AddResponser_Msg(Id<MSG_CG_CHARACTER_MOVE>.Value, "MSG_CG_CHARACTER_MOVE",OnResponse_MSG_CG_CHARACTER_MOVE);

Parser.AddResponser_Msg(Id<MSG_CG_MOVE_ZONE>.Value, "MSG_CG_MOVE_ZONE",OnResponse_MSG_CG_MOVE_ZONE);

Parser.AddResponser_Msg(Id<MSG_CG_AUTOPATHFINDING>.Value, "MSG_CG_AUTOPATHFINDING",OnResponse_MSG_CG_AUTOPATHFINDING);

Parser.AddResponser_Msg(Id<MSG_CG_GEOGRAPHY>.Value, "MSG_CG_GEOGRAPHY",OnResponse_MSG_CG_GEOGRAPHY);

Parser.AddResponser_Msg(Id<MSG_CG_RECONNECT_LOGIN>.Value, "MSG_CG_RECONNECT_LOGIN",OnResponse_MSG_CG_RECONNECT_LOGIN);

Parser.AddResponser_Msg(Id<MSG_CG_CROSS_PORTAL>.Value, "MSG_CG_CROSS_PORTAL",OnResponse_MSG_CG_CROSS_PORTAL);

Parser.AddResponser_Msg(Id<MSG_CG_GET_BLOWFISHKEY>.Value, "MSG_CG_GET_BLOWFISHKEY",OnResponse_MSG_CG_GET_BLOWFISHKEY);

Parser.AddResponser_Msg(Id<MSG_CG_SUGGEST>.Value, "MSG_CG_SUGGEST",OnResponse_MSG_CG_SUGGEST);

Parser.AddResponser_Msg(Id<MSG_CG_LOGOUT>.Value, "MSG_CG_LOGOUT",OnResponse_MSG_CG_LOGOUT);

Parser.AddResponser_Msg(Id<MSG_CG_SAVE_GUIDE_ID>.Value, "MSG_CG_SAVE_GUIDE_ID",OnResponse_MSG_CG_SAVE_GUIDE_ID);

Parser.AddResponser_Msg(Id<MSG_CG_SAVE_MAIN_LINE_ID>.Value, "MSG_CG_SAVE_MAIN_LINE_ID",OnResponse_MSG_CG_SAVE_MAIN_LINE_ID);

Parser.AddResponser_Msg(Id<MSG_CG_SAVE_GAME_COMMENT>.Value, "MSG_CG_SAVE_GAME_COMMENT",OnResponse_MSG_CG_SAVE_GAME_COMMENT);

Parser.AddResponser_Msg(Id<MSG_CG_CHANGE_CHANNEL>.Value, "MSG_CG_CHANGE_CHANNEL",OnResponse_MSG_CG_CHANGE_CHANNEL);

Parser.AddResponser_Msg(Id<MSG_CG_LOGIN>.Value, "MSG_CG_LOGIN",OnResponse_MSG_CG_LOGIN);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_USE>.Value, "MSG_CG_ITEM_USE",OnResponse_MSG_CG_ITEM_USE);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_SELL>.Value, "MSG_CG_ITEM_SELL",OnResponse_MSG_CG_ITEM_SELL);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_BUY>.Value, "MSG_CG_ITEM_BUY",OnResponse_MSG_CG_ITEM_BUY);

Parser.AddResponser_Msg(Id<MSG_CG_USE_FIREWORKS>.Value, "MSG_CG_USE_FIREWORKS",OnResponse_MSG_CG_USE_FIREWORKS);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_ID_NUM>.Value, "MSG_CG_ITEM_ID_NUM",OnResponse_MSG_CG_ITEM_ID_NUM);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_COMPOSE>.Value, "MSG_CG_ITEM_COMPOSE",OnResponse_MSG_CG_ITEM_COMPOSE);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_RESOLVE>.Value, "MSG_CG_ITEM_RESOLVE",OnResponse_MSG_CG_ITEM_RESOLVE);

Parser.AddResponser_Msg(Id<MSG_CG_SMELT_SOULBONE>.Value, "MSG_CG_SMELT_SOULBONE",OnResponse_MSG_CG_SMELT_SOULBONE);

Parser.AddResponser_Msg(Id<MSG_CG_SOULBONE>.Value, "MSG_CG_SOULBONE",OnResponse_MSG_CG_SOULBONE);

Parser.AddResponser_Msg(Id<MSG_CG_EQUIP_SOULBONE>.Value, "MSG_CG_EQUIP_SOULBONE",OnResponse_MSG_CG_EQUIP_SOULBONE);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_FORGE>.Value, "MSG_CG_ITEM_FORGE",OnResponse_MSG_CG_ITEM_FORGE);

Parser.AddResponser_Msg(Id<MSG_CG_BAGSPACE_INC>.Value, "MSG_CG_BAGSPACE_INC",OnResponse_MSG_CG_BAGSPACE_INC);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_BATCH_RESOLVE>.Value, "MSG_CG_ITEM_BATCH_RESOLVE",OnResponse_MSG_CG_ITEM_BATCH_RESOLVE);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_USE_BATCH>.Value, "MSG_CG_ITEM_USE_BATCH",OnResponse_MSG_CG_ITEM_USE_BATCH);

Parser.AddResponser_Msg(Id<MSG_CG_ITEM_USER_INFO>.Value, "MSG_CG_ITEM_USER_INFO",OnResponse_MSG_CG_ITEM_USER_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_RECEIVE_ITEM>.Value, "MSG_CG_RECEIVE_ITEM",OnResponse_MSG_CG_RECEIVE_ITEM);

Parser.AddResponser_Msg(Id<MSG_CG_EMAIL_READ>.Value, "MSG_CG_EMAIL_READ",OnResponse_MSG_CG_EMAIL_READ);

Parser.AddResponser_Msg(Id<MSG_CG_PICKUP_ATTACHMENT>.Value, "MSG_CG_PICKUP_ATTACHMENT",OnResponse_MSG_CG_PICKUP_ATTACHMENT);

Parser.AddResponser_Msg(Id<MSG_CG_EMAIL_OPENE_BOX>.Value, "MSG_CG_EMAIL_OPENE_BOX",OnResponse_MSG_CG_EMAIL_OPENE_BOX);

Parser.AddResponser_Msg(Id<MSG_CG_SHOP_INFO>.Value, "MSG_CG_SHOP_INFO",OnResponse_MSG_CG_SHOP_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_SHOP_BUY_ITEM>.Value, "MSG_CG_SHOP_BUY_ITEM",OnResponse_MSG_CG_SHOP_BUY_ITEM);

Parser.AddResponser_Msg(Id<MSG_CG_SHOP_REFRESH>.Value, "MSG_CG_SHOP_REFRESH",OnResponse_MSG_CG_SHOP_REFRESH);

Parser.AddResponser_Msg(Id<MSG_CG_SHOP_SOULBONE_BONUS>.Value, "MSG_CG_SHOP_SOULBONE_BONUS",OnResponse_MSG_CG_SHOP_SOULBONE_BONUS);

Parser.AddResponser_Msg(Id<MSG_CG_SHOP_SOULBONE_REWARD>.Value, "MSG_CG_SHOP_SOULBONE_REWARD",OnResponse_MSG_CG_SHOP_SOULBONE_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_BUY_SHOP_ITEM>.Value, "MSG_CG_BUY_SHOP_ITEM",OnResponse_MSG_CG_BUY_SHOP_ITEM);

Parser.AddResponser_Msg(Id<MSG_CG_SAVE_ORDER>.Value, "MSG_CG_SAVE_ORDER",OnResponse_MSG_CG_SAVE_ORDER);

Parser.AddResponser_Msg(Id<MSG_CG_GET_RECHARGE_HISTORY>.Value, "MSG_CG_GET_RECHARGE_HISTORY",OnResponse_MSG_CG_GET_RECHARGE_HISTORY);

Parser.AddResponser_Msg(Id<MSG_CG_DELETE_RECHARGE_HISTORY>.Value, "MSG_CG_DELETE_RECHARGE_HISTORY",OnResponse_MSG_CG_DELETE_RECHARGE_HISTORY);

Parser.AddResponser_Msg(Id<MSG_CG_DEBUG_RECHARGE>.Value, "MSG_CG_DEBUG_RECHARGE",OnResponse_MSG_CG_DEBUG_RECHARGE);

Parser.AddResponser_Msg(Id<MSG_CG_BUY_RECHARGE_GIFT>.Value, "MSG_CG_BUY_RECHARGE_GIFT",OnResponse_MSG_CG_BUY_RECHARGE_GIFT);

Parser.AddResponser_Msg(Id<MSG_CG_RECEIVE_RECHARGE_REWARD>.Value, "MSG_CG_RECEIVE_RECHARGE_REWARD",OnResponse_MSG_CG_RECEIVE_RECHARGE_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_USE_RECHARGE_TOKEN>.Value, "MSG_CG_USE_RECHARGE_TOKEN",OnResponse_MSG_CG_USE_RECHARGE_TOKEN);

Parser.AddResponser_Msg(Id<MSG_CG_GET_ORDER_ID>.Value, "MSG_CG_GET_ORDER_ID",OnResponse_MSG_CG_GET_ORDER_ID);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_RECOMMEND>.Value, "MSG_CG_FRIEND_RECOMMEND",OnResponse_MSG_CG_FRIEND_RECOMMEND);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_SEARCH>.Value, "MSG_CG_FRIEND_SEARCH",OnResponse_MSG_CG_FRIEND_SEARCH);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_ADD>.Value, "MSG_CG_FRIEND_ADD",OnResponse_MSG_CG_FRIEND_ADD);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_DELETE>.Value, "MSG_CG_FRIEND_DELETE",OnResponse_MSG_CG_FRIEND_DELETE);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_RECENT_LIST>.Value, "MSG_CG_FRIEND_RECENT_LIST",OnResponse_MSG_CG_FRIEND_RECENT_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_BLACK_LIST>.Value, "MSG_CG_FRIEND_BLACK_LIST",OnResponse_MSG_CG_FRIEND_BLACK_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_LIST>.Value, "MSG_CG_FRIEND_LIST",OnResponse_MSG_CG_FRIEND_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_BLACK_ADD>.Value, "MSG_CG_FRIEND_BLACK_ADD",OnResponse_MSG_CG_FRIEND_BLACK_ADD);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_BLACK_DEL>.Value, "MSG_CG_FRIEND_BLACK_DEL",OnResponse_MSG_CG_FRIEND_BLACK_DEL);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_HEART_GIVE>.Value, "MSG_CG_FRIEND_HEART_GIVE",OnResponse_MSG_CG_FRIEND_HEART_GIVE);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_HEART_COUNT_BUY>.Value, "MSG_CG_FRIEND_HEART_COUNT_BUY",OnResponse_MSG_CG_FRIEND_HEART_COUNT_BUY);

Parser.AddResponser_Msg(Id<MSG_CG_REPAY_FRIENDS_HEART>.Value, "MSG_CG_REPAY_FRIENDS_HEART",OnResponse_MSG_CG_REPAY_FRIENDS_HEART);

Parser.AddResponser_Msg(Id<MSG_CG_CREATE_GUILD>.Value, "MSG_CG_CREATE_GUILD",OnResponse_MSG_CG_CREATE_GUILD);

Parser.AddResponser_Msg(Id<MSG_CG_CHAT_REPORT>.Value, "MSG_CG_CHAT_REPORT",OnResponse_MSG_CG_CHAT_REPORT);

Parser.AddResponser_Msg(Id<MSG_CG_NEARBY_EMOJI>.Value, "MSG_CG_NEARBY_EMOJI",OnResponse_MSG_CG_NEARBY_EMOJI);

Parser.AddResponser_Msg(Id<MSG_CG_TIP_OFF>.Value, "MSG_CG_TIP_OFF",OnResponse_MSG_CG_TIP_OFF);

Parser.AddResponser_Msg(Id<MSG_CG_ACTIVITY_CHAT_BUBBLE>.Value, "MSG_CG_ACTIVITY_CHAT_BUBBLE",OnResponse_MSG_CG_ACTIVITY_CHAT_BUBBLE);

Parser.AddResponser_Msg(Id<MSG_CG_USE_CHAT_TRUMPET>.Value, "MSG_CG_USE_CHAT_TRUMPET",OnResponse_MSG_CG_USE_CHAT_TRUMPET);

Parser.AddResponser_Msg(Id<MSG_CG_CHAT>.Value, "MSG_CG_CHAT",OnResponse_MSG_CG_CHAT);

Parser.AddResponser_Msg(Id<MSG_CG_CHECK_CHATLIMIT>.Value, "MSG_CG_CHECK_CHATLIMIT",OnResponse_MSG_CG_CHECK_CHATLIMIT);

Parser.AddResponser_Msg(Id<MSG_CG_BUY_TRUMPET>.Value, "MSG_CG_BUY_TRUMPET",OnResponse_MSG_CG_BUY_TRUMPET);

Parser.AddResponser_Msg(Id<MSG_CG_CLEAR_BUBBLE_REDPOINT>.Value, "MSG_CG_CLEAR_BUBBLE_REDPOINT",OnResponse_MSG_CG_CLEAR_BUBBLE_REDPOINT);

Parser.AddResponser_Msg(Id<MSG_CG_TASK_COMPLETE>.Value, "MSG_CG_TASK_COMPLETE",OnResponse_MSG_CG_TASK_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_CG_TASK_COLLECT>.Value, "MSG_CG_TASK_COLLECT",OnResponse_MSG_CG_TASK_COLLECT);

Parser.AddResponser_Msg(Id<MSG_CG_TASK_SELECT>.Value, "MSG_CG_TASK_SELECT",OnResponse_MSG_CG_TASK_SELECT);

Parser.AddResponser_Msg(Id<MSG_CG_TASKFLY_FLY_DONE>.Value, "MSG_CG_TASKFLY_FLY_DONE",OnResponse_MSG_CG_TASKFLY_FLY_DONE);

Parser.AddResponser_Msg(Id<MSG_CG_TASKFLY_STARTPATHFINDING>.Value, "MSG_CG_TASKFLY_STARTPATHFINDING",OnResponse_MSG_CG_TASKFLY_STARTPATHFINDING);

Parser.AddResponser_Msg(Id<MSG_CG_TASK_MAKE>.Value, "MSG_CG_TASK_MAKE",OnResponse_MSG_CG_TASK_MAKE);

Parser.AddResponser_Msg(Id<MSG_CG_OPENE_EMAIL_TASK>.Value, "MSG_CG_OPENE_EMAIL_TASK",OnResponse_MSG_CG_OPENE_EMAIL_TASK);

Parser.AddResponser_Msg(Id<MSG_CG_ACTIVITY_COMPLETE>.Value, "MSG_CG_ACTIVITY_COMPLETE",OnResponse_MSG_CG_ACTIVITY_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_CG_ACTIVITY_TYPE_COMPLETE>.Value, "MSG_CG_ACTIVITY_TYPE_COMPLETE",OnResponse_MSG_CG_ACTIVITY_TYPE_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_CG_ACTIVITY_RELATED_COMPLETE>.Value, "MSG_CG_ACTIVITY_RELATED_COMPLETE",OnResponse_MSG_CG_ACTIVITY_RELATED_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_PLAYER>.Value, "MSG_CG_SHOW_PLAYER",OnResponse_MSG_CG_SHOW_PLAYER);

Parser.AddResponser_Msg(Id<MSG_CG_CHANGE_NAME>.Value, "MSG_CG_CHANGE_NAME",OnResponse_MSG_CG_CHANGE_NAME);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_FACEICON>.Value, "MSG_CG_SHOW_FACEICON",OnResponse_MSG_CG_SHOW_FACEICON);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_FACEJPG>.Value, "MSG_CG_SHOW_FACEJPG",OnResponse_MSG_CG_SHOW_FACEJPG);

Parser.AddResponser_Msg(Id<MSG_CG_SET_SEX>.Value, "MSG_CG_SET_SEX",OnResponse_MSG_CG_SET_SEX);

Parser.AddResponser_Msg(Id<MSG_CG_SET_BIRTHDAY>.Value, "MSG_CG_SET_BIRTHDAY",OnResponse_MSG_CG_SET_BIRTHDAY);

Parser.AddResponser_Msg(Id<MSG_CG_SET_SIGNATURE>.Value, "MSG_CG_SET_SIGNATURE",OnResponse_MSG_CG_SET_SIGNATURE);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_VOICE>.Value, "MSG_CG_SHOW_VOICE",OnResponse_MSG_CG_SHOW_VOICE);

Parser.AddResponser_Msg(Id<MSG_CG_PRESENT_GIFT>.Value, "MSG_CG_PRESENT_GIFT",OnResponse_MSG_CG_PRESENT_GIFT);

Parser.AddResponser_Msg(Id<MSG_CG_GET_GIFTRECORD>.Value, "MSG_CG_GET_GIFTRECORD",OnResponse_MSG_CG_GET_GIFTRECORD);

Parser.AddResponser_Msg(Id<MSG_CG_SET_SOCIAL_NUM>.Value, "MSG_CG_SET_SOCIAL_NUM",OnResponse_MSG_CG_SET_SOCIAL_NUM);

Parser.AddResponser_Msg(Id<MSG_CG_GET_SOCIAL_NUM>.Value, "MSG_CG_GET_SOCIAL_NUM",OnResponse_MSG_CG_GET_SOCIAL_NUM);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_CAREER>.Value, "MSG_CG_SHOW_CAREER",OnResponse_MSG_CG_SHOW_CAREER);

Parser.AddResponser_Msg(Id<MSG_CG_GET_RANKING_FRIEND_LIST>.Value, "MSG_CG_GET_RANKING_FRIEND_LIST",OnResponse_MSG_CG_GET_RANKING_FRIEND_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_GET_RANKING_ALL_LIST>.Value, "MSG_CG_GET_RANKING_ALL_LIST",OnResponse_MSG_CG_GET_RANKING_ALL_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_GET_RANKING_NEARBY_LIST>.Value, "MSG_CG_GET_RANKING_NEARBY_LIST",OnResponse_MSG_CG_GET_RANKING_NEARBY_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_CHANGE_TITLE>.Value, "MSG_CG_CHANGE_TITLE",OnResponse_MSG_CG_CHANGE_TITLE);

Parser.AddResponser_Msg(Id<MSG_CG_TITLE_CONDITION_COUNT>.Value, "MSG_CG_TITLE_CONDITION_COUNT",OnResponse_MSG_CG_TITLE_CONDITION_COUNT);

Parser.AddResponser_Msg(Id<MSG_CG_LOOK_TITLE>.Value, "MSG_CG_LOOK_TITLE",OnResponse_MSG_CG_LOOK_TITLE);

Parser.AddResponser_Msg(Id<MSG_CG_UPLOAD_PHOTO>.Value, "MSG_CG_UPLOAD_PHOTO",OnResponse_MSG_CG_UPLOAD_PHOTO);

Parser.AddResponser_Msg(Id<MSG_CG_REMOVE_PHOTO>.Value, "MSG_CG_REMOVE_PHOTO",OnResponse_MSG_CG_REMOVE_PHOTO);

Parser.AddResponser_Msg(Id<MSG_CG_PHOTO_LIST>.Value, "MSG_CG_PHOTO_LIST",OnResponse_MSG_CG_PHOTO_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_POP_RANK>.Value, "MSG_CG_POP_RANK",OnResponse_MSG_CG_POP_RANK);

Parser.AddResponser_Msg(Id<MSG_CG_QUESTION>.Value, "MSG_CG_QUESTION",OnResponse_MSG_CG_QUESTION);

Parser.AddResponser_Msg(Id<MSG_CG_QUESTIONNAIRE>.Value, "MSG_CG_QUESTIONNAIRE",OnResponse_MSG_CG_QUESTIONNAIRE);

Parser.AddResponser_Msg(Id<MSG_CG_DAILY_QUESTION_COUNTER>.Value, "MSG_CG_DAILY_QUESTION_COUNTER",OnResponse_MSG_CG_DAILY_QUESTION_COUNTER);

Parser.AddResponser_Msg(Id<MSG_CG_DAILY_QUESTION_REWARD>.Value, "MSG_CG_DAILY_QUESTION_REWARD",OnResponse_MSG_CG_DAILY_QUESTION_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_RADIO_GET_ALL_ANCHOR_RANK>.Value, "MSG_CG_RADIO_GET_ALL_ANCHOR_RANK",OnResponse_MSG_CG_RADIO_GET_ALL_ANCHOR_RANK);

Parser.AddResponser_Msg(Id<MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK>.Value, "MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK",OnResponse_MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK);

Parser.AddResponser_Msg(Id<MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK>.Value, "MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK",OnResponse_MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK);

Parser.AddResponser_Msg(Id<MSG_CG_RADIO_GET_CONTRIBUTION_REWARD>.Value, "MSG_CG_RADIO_GET_CONTRIBUTION_REWARD",OnResponse_MSG_CG_RADIO_GET_CONTRIBUTION_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_RADIO_GIVE_GIFT>.Value, "MSG_CG_RADIO_GIVE_GIFT",OnResponse_MSG_CG_RADIO_GIVE_GIFT);

Parser.AddResponser_Msg(Id<MSG_CG_RADIO_ENTER>.Value, "MSG_CG_RADIO_ENTER",OnResponse_MSG_CG_RADIO_ENTER);

Parser.AddResponser_Msg(Id<MSG_CG_RADIO_LEAVE>.Value, "MSG_CG_RADIO_LEAVE",OnResponse_MSG_CG_RADIO_LEAVE);

Parser.AddResponser_Msg(Id<MSG_CG_CALL_PET>.Value, "MSG_CG_CALL_PET",OnResponse_MSG_CG_CALL_PET);

Parser.AddResponser_Msg(Id<MSG_CG_RECALL_PET>.Value, "MSG_CG_RECALL_PET",OnResponse_MSG_CG_RECALL_PET);

Parser.AddResponser_Msg(Id<MSG_CG_CALL_HERO>.Value, "MSG_CG_CALL_HERO",OnResponse_MSG_CG_CALL_HERO);

Parser.AddResponser_Msg(Id<MSG_CG_RECALL_HERO>.Value, "MSG_CG_RECALL_HERO",OnResponse_MSG_CG_RECALL_HERO);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_LEVEL_UP>.Value, "MSG_CG_HERO_LEVEL_UP",OnResponse_MSG_CG_HERO_LEVEL_UP);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_AWAKEN>.Value, "MSG_CG_HERO_AWAKEN",OnResponse_MSG_CG_HERO_AWAKEN);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_TITLE_UP>.Value, "MSG_CG_HERO_TITLE_UP",OnResponse_MSG_CG_HERO_TITLE_UP);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_CLICK_TALENT>.Value, "MSG_CG_HERO_CLICK_TALENT",OnResponse_MSG_CG_HERO_CLICK_TALENT);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_RESET_TALENT>.Value, "MSG_CG_HERO_RESET_TALENT",OnResponse_MSG_CG_HERO_RESET_TALENT);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_CHANGE_FOLLOWER>.Value, "MSG_CG_HERO_CHANGE_FOLLOWER",OnResponse_MSG_CG_HERO_CHANGE_FOLLOWER);

Parser.AddResponser_Msg(Id<MSG_CG_EQUIP_HERO>.Value, "MSG_CG_EQUIP_HERO",OnResponse_MSG_CG_EQUIP_HERO);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_STEPS_UP>.Value, "MSG_CG_HERO_STEPS_UP",OnResponse_MSG_CG_HERO_STEPS_UP);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_REVERT>.Value, "MSG_CG_HERO_REVERT",OnResponse_MSG_CG_HERO_REVERT);

Parser.AddResponser_Msg(Id<MSG_CG_MAIN_HERO_CHANGE>.Value, "MSG_CG_MAIN_HERO_CHANGE",OnResponse_MSG_CG_MAIN_HERO_CHANGE);

Parser.AddResponser_Msg(Id<MSG_CG_UPDATE_HERO_POS>.Value, "MSG_CG_UPDATE_HERO_POS",OnResponse_MSG_CG_UPDATE_HERO_POS);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_POS>.Value, "MSG_CG_HERO_POS",OnResponse_MSG_CG_HERO_POS);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_GOD_UNLOCK>.Value, "MSG_CG_HERO_GOD_UNLOCK",OnResponse_MSG_CG_HERO_GOD_UNLOCK);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_GOD_EQUIP>.Value, "MSG_CG_HERO_GOD_EQUIP",OnResponse_MSG_CG_HERO_GOD_EQUIP);

Parser.AddResponser_Msg(Id<MSG_CG_ONEKEY_HERO_STEPS_UP>.Value, "MSG_CG_ONEKEY_HERO_STEPS_UP",OnResponse_MSG_CG_ONEKEY_HERO_STEPS_UP);

Parser.AddResponser_Msg(Id<MSG_CG_CAST_SKILL>.Value, "MSG_CG_CAST_SKILL",OnResponse_MSG_CG_CAST_SKILL);

Parser.AddResponser_Msg(Id<MSG_CG_CAST_HERO_SKILL>.Value, "MSG_CG_CAST_HERO_SKILL",OnResponse_MSG_CG_CAST_HERO_SKILL);

Parser.AddResponser_Msg(Id<MSG_CG_CHOOSE_CAMP>.Value, "MSG_CG_CHOOSE_CAMP",OnResponse_MSG_CG_CHOOSE_CAMP);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_CAMP_PANEL_INFO>.Value, "MSG_CG_SHOW_CAMP_PANEL_INFO",OnResponse_MSG_CG_SHOW_CAMP_PANEL_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_CAMP_INFO>.Value, "MSG_CG_SHOW_CAMP_INFO",OnResponse_MSG_CG_SHOW_CAMP_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_CAMP_ELECTION_INFO>.Value, "MSG_CG_SHOW_CAMP_ELECTION_INFO",OnResponse_MSG_CG_SHOW_CAMP_ELECTION_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CAMP_REWARD>.Value, "MSG_CG_GET_CAMP_REWARD",OnResponse_MSG_CG_GET_CAMP_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_WORSHIP>.Value, "MSG_CG_WORSHIP",OnResponse_MSG_CG_WORSHIP);

Parser.AddResponser_Msg(Id<MSG_CG_VOTE>.Value, "MSG_CG_VOTE",OnResponse_MSG_CG_VOTE);

Parser.AddResponser_Msg(Id<MSG_CG_RUN_IN_ELECTION>.Value, "MSG_CG_RUN_IN_ELECTION",OnResponse_MSG_CG_RUN_IN_ELECTION);

Parser.AddResponser_Msg(Id<MSG_CG_CAMP_GATHER>.Value, "MSG_CG_CAMP_GATHER",OnResponse_MSG_CG_CAMP_GATHER);

Parser.AddResponser_Msg(Id<MSG_CG_GATHER_DIALOGUE_COMPLETE>.Value, "MSG_CG_GATHER_DIALOGUE_COMPLETE",OnResponse_MSG_CG_GATHER_DIALOGUE_COMPLETE);

Parser.AddResponser_Msg(Id<MSG_CG_GET_STARLEVEL>.Value, "MSG_CG_GET_STARLEVEL",OnResponse_MSG_CG_GET_STARLEVEL);

Parser.AddResponser_Msg(Id<MSG_CG_STAR_LEVELUP>.Value, "MSG_CG_STAR_LEVELUP",OnResponse_MSG_CG_STAR_LEVELUP);

Parser.AddResponser_Msg(Id<MSG_CG_TEAM_TYPE_LIST>.Value, "MSG_CG_TEAM_TYPE_LIST",OnResponse_MSG_CG_TEAM_TYPE_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_CREATE_TEAM>.Value, "MSG_CG_CREATE_TEAM",OnResponse_MSG_CG_CREATE_TEAM);

Parser.AddResponser_Msg(Id<MSG_CG_JOIN_TEAM>.Value, "MSG_CG_JOIN_TEAM",OnResponse_MSG_CG_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_CG_QUIT_TEAM>.Value, "MSG_CG_QUIT_TEAM",OnResponse_MSG_CG_QUIT_TEAM);

Parser.AddResponser_Msg(Id<MSG_CG_KICK_TEAM_MEMBER>.Value, "MSG_CG_KICK_TEAM_MEMBER",OnResponse_MSG_CG_KICK_TEAM_MEMBER);

Parser.AddResponser_Msg(Id<MSG_CG_TRANDSFER_CAPTAIN>.Value, "MSG_CG_TRANDSFER_CAPTAIN",OnResponse_MSG_CG_TRANDSFER_CAPTAIN);

Parser.AddResponser_Msg(Id<MSG_CG_ASK_JOIN_TEAM>.Value, "MSG_CG_ASK_JOIN_TEAM",OnResponse_MSG_CG_ASK_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_CG_INVITE_JOIN_TEAM>.Value, "MSG_CG_INVITE_JOIN_TEAM",OnResponse_MSG_CG_INVITE_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_CG_ANSWER_INVITE_JOIN_TEAM>.Value, "MSG_CG_ANSWER_INVITE_JOIN_TEAM",OnResponse_MSG_CG_ANSWER_INVITE_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_CG_ASK_FOLLOW_CAPTAIN>.Value, "MSG_CG_ASK_FOLLOW_CAPTAIN",OnResponse_MSG_CG_ASK_FOLLOW_CAPTAIN);

Parser.AddResponser_Msg(Id<MSG_CG_CHANGE_TEAM_TYPE>.Value, "MSG_CG_CHANGE_TEAM_TYPE",OnResponse_MSG_CG_CHANGE_TEAM_TYPE);

Parser.AddResponser_Msg(Id<MSG_CG_TEAM_RELIVE_TEAMMEMBER>.Value, "MSG_CG_TEAM_RELIVE_TEAMMEMBER",OnResponse_MSG_CG_TEAM_RELIVE_TEAMMEMBER);

Parser.AddResponser_Msg(Id<MSG_CG_NEED_TEAM_HELP>.Value, "MSG_CG_NEED_TEAM_HELP",OnResponse_MSG_CG_NEED_TEAM_HELP);

Parser.AddResponser_Msg(Id<MSG_CG_RESPONSE_TEAM_HELP>.Value, "MSG_CG_RESPONSE_TEAM_HELP",OnResponse_MSG_CG_RESPONSE_TEAM_HELP);

Parser.AddResponser_Msg(Id<MSG_CG_RELIVE_HERO>.Value, "MSG_CG_RELIVE_HERO",OnResponse_MSG_CG_RELIVE_HERO);

Parser.AddResponser_Msg(Id<MSG_CG_TRY_ASK_FOLLOW_CAPTAIN>.Value, "MSG_CG_TRY_ASK_FOLLOW_CAPTAIN",OnResponse_MSG_CG_TRY_ASK_FOLLOW_CAPTAIN);

Parser.AddResponser_Msg(Id<MSG_CG_INVITE_FRIEND_JOIN_TEAM>.Value, "MSG_CG_INVITE_FRIEND_JOIN_TEAM",OnResponse_MSG_CG_INVITE_FRIEND_JOIN_TEAM);

Parser.AddResponser_Msg(Id<MSG_CG_QUIT_TEAM_INDUNGEON>.Value, "MSG_CG_QUIT_TEAM_INDUNGEON",OnResponse_MSG_CG_QUIT_TEAM_INDUNGEON);

Parser.AddResponser_Msg(Id<MSG_CG_CREATE_DUNGEON>.Value, "MSG_CG_CREATE_DUNGEON",OnResponse_MSG_CG_CREATE_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_CG_LEAVE_DUNGEON>.Value, "MSG_CG_LEAVE_DUNGEON",OnResponse_MSG_CG_LEAVE_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_CG_DUNGEON_STOP_BATTLE>.Value, "MSG_CG_DUNGEON_STOP_BATTLE",OnResponse_MSG_CG_DUNGEON_STOP_BATTLE);

Parser.AddResponser_Msg(Id<MSG_CG_DUNGEON_RESULT>.Value, "MSG_CG_DUNGEON_RESULT",OnResponse_MSG_CG_DUNGEON_RESULT);

Parser.AddResponser_Msg(Id<MSG_CG_DUNGEON_BATTLE_DATA>.Value, "MSG_CG_DUNGEON_BATTLE_DATA",OnResponse_MSG_CG_DUNGEON_BATTLE_DATA);

Parser.AddResponser_Msg(Id<MSG_CG_VERIFY_QUIT_DUNGEON>.Value, "MSG_CG_VERIFY_QUIT_DUNGEON",OnResponse_MSG_CG_VERIFY_QUIT_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_CG_DUNGEON_SKIP_BATTLE>.Value, "MSG_CG_DUNGEON_SKIP_BATTLE",OnResponse_MSG_CG_DUNGEON_SKIP_BATTLE);

Parser.AddResponser_Msg(Id<MSG_CG_DUNGEON_SPEED_UP>.Value, "MSG_CG_DUNGEON_SPEED_UP",OnResponse_MSG_CG_DUNGEON_SPEED_UP);

Parser.AddResponser_Msg(Id<MSG_CG_ABSORB_SOULRING>.Value, "MSG_CG_ABSORB_SOULRING",OnResponse_MSG_CG_ABSORB_SOULRING);

Parser.AddResponser_Msg(Id<MSG_CG_HELP_ABSORB_SOULRING>.Value, "MSG_CG_HELP_ABSORB_SOULRING",OnResponse_MSG_CG_HELP_ABSORB_SOULRING);

Parser.AddResponser_Msg(Id<MSG_CG_GET_ABSORBINFO>.Value, "MSG_CG_GET_ABSORBINFO",OnResponse_MSG_CG_GET_ABSORBINFO);

Parser.AddResponser_Msg(Id<MSG_CG_CANCEL_ABSORB>.Value, "MSG_CG_CANCEL_ABSORB",OnResponse_MSG_CG_CANCEL_ABSORB);

Parser.AddResponser_Msg(Id<MSG_CG_ABSORB_FINISH>.Value, "MSG_CG_ABSORB_FINISH",OnResponse_MSG_CG_ABSORB_FINISH);

Parser.AddResponser_Msg(Id<MSG_CG_GET_HELP_THANKS_LIST>.Value, "MSG_CG_GET_HELP_THANKS_LIST",OnResponse_MSG_CG_GET_HELP_THANKS_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_THANK_FRIEND>.Value, "MSG_CG_THANK_FRIEND",OnResponse_MSG_CG_THANK_FRIEND);

Parser.AddResponser_Msg(Id<MSG_CG_ENHANCE_SOULRING>.Value, "MSG_CG_ENHANCE_SOULRING",OnResponse_MSG_CG_ENHANCE_SOULRING);

Parser.AddResponser_Msg(Id<MSG_CG_GET_All_ABSORBINFO>.Value, "MSG_CG_GET_All_ABSORBINFO",OnResponse_MSG_CG_GET_All_ABSORBINFO);

Parser.AddResponser_Msg(Id<MSG_CG_GET_FRIEND_INFO>.Value, "MSG_CG_GET_FRIEND_INFO",OnResponse_MSG_CG_GET_FRIEND_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_ONEKEY_ENHANCE_SOULRING>.Value, "MSG_CG_ONEKEY_ENHANCE_SOULRING",OnResponse_MSG_CG_ONEKEY_ENHANCE_SOULRING);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_HERO_SOULRING>.Value, "MSG_CG_SHOW_HERO_SOULRING",OnResponse_MSG_CG_SHOW_HERO_SOULRING);

Parser.AddResponser_Msg(Id<MSG_CG_REPLACE_BETTER_SOULRING>.Value, "MSG_CG_REPLACE_BETTER_SOULRING",OnResponse_MSG_CG_REPLACE_BETTER_SOULRING);

Parser.AddResponser_Msg(Id<MSG_CG_EQUIP_EQUIPMENT>.Value, "MSG_CG_EQUIP_EQUIPMENT",OnResponse_MSG_CG_EQUIP_EQUIPMENT);

Parser.AddResponser_Msg(Id<MSG_CG_UPGRADE_EQUIPMENT>.Value, "MSG_CG_UPGRADE_EQUIPMENT",OnResponse_MSG_CG_UPGRADE_EQUIPMENT);

Parser.AddResponser_Msg(Id<MSG_CG_INJECTION_EQUIPMENT>.Value, "MSG_CG_INJECTION_EQUIPMENT",OnResponse_MSG_CG_INJECTION_EQUIPMENT);

Parser.AddResponser_Msg(Id<MSG_CG_EQUIP_BETTER_EQUIPMENT>.Value, "MSG_CG_EQUIP_BETTER_EQUIPMENT",OnResponse_MSG_CG_EQUIP_BETTER_EQUIPMENT);

Parser.AddResponser_Msg(Id<MSG_CG_HERO_NATURE>.Value, "MSG_CG_HERO_NATURE",OnResponse_MSG_CG_HERO_NATURE);

Parser.AddResponser_Msg(Id<MSG_CG_GET_HERO_POWER>.Value, "MSG_CG_GET_HERO_POWER",OnResponse_MSG_CG_GET_HERO_POWER);

Parser.AddResponser_Msg(Id<MSG_CG_COUNTER_BUY_COUNT>.Value, "MSG_CG_COUNTER_BUY_COUNT",OnResponse_MSG_CG_COUNTER_BUY_COUNT);

Parser.AddResponser_Msg(Id<MSG_CG_GET_SPECIAL_COUNT>.Value, "MSG_CG_GET_SPECIAL_COUNT",OnResponse_MSG_CG_GET_SPECIAL_COUNT);

Parser.AddResponser_Msg(Id<MSG_CG_DELEGATION_LIST>.Value, "MSG_CG_DELEGATION_LIST",OnResponse_MSG_CG_DELEGATION_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_DELEGATE_HEROS>.Value, "MSG_CG_DELEGATE_HEROS",OnResponse_MSG_CG_DELEGATE_HEROS);

Parser.AddResponser_Msg(Id<MSG_CG_COMPLETE_DELEGATION>.Value, "MSG_CG_COMPLETE_DELEGATION",OnResponse_MSG_CG_COMPLETE_DELEGATION);

Parser.AddResponser_Msg(Id<MSG_CG_DELEGATION_REWARDS>.Value, "MSG_CG_DELEGATION_REWARDS",OnResponse_MSG_CG_DELEGATION_REWARDS);

Parser.AddResponser_Msg(Id<MSG_CG_REFRESH_DELEGATION>.Value, "MSG_CG_REFRESH_DELEGATION",OnResponse_MSG_CG_REFRESH_DELEGATION);

Parser.AddResponser_Msg(Id<MSG_CG_BUY_DELEGATION_COUNT>.Value, "MSG_CG_BUY_DELEGATION_COUNT",OnResponse_MSG_CG_BUY_DELEGATION_COUNT);

Parser.AddResponser_Msg(Id<MSG_CG_HUNTING_INFO>.Value, "MSG_CG_HUNTING_INFO",OnResponse_MSG_CG_HUNTING_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_HUNTING_SWEEP>.Value, "MSG_CG_HUNTING_SWEEP",OnResponse_MSG_CG_HUNTING_SWEEP);

Parser.AddResponser_Msg(Id<MSG_CG_CONTINUE_HUNTING>.Value, "MSG_CG_CONTINUE_HUNTING",OnResponse_MSG_CG_CONTINUE_HUNTING);

Parser.AddResponser_Msg(Id<MSG_CG_HUNTING_ACTICITY_SWEEP>.Value, "MSG_CG_HUNTING_ACTICITY_SWEEP",OnResponse_MSG_CG_HUNTING_ACTICITY_SWEEP);

Parser.AddResponser_Msg(Id<MSG_CG_HUNTING_ACTICITY_UNLOCK>.Value, "MSG_CG_HUNTING_ACTICITY_UNLOCK",OnResponse_MSG_CG_HUNTING_ACTICITY_UNLOCK);

Parser.AddResponser_Msg(Id<MSG_CG_INTERGRAL_BOSS_INFO>.Value, "MSG_CG_INTERGRAL_BOSS_INFO",OnResponse_MSG_CG_INTERGRAL_BOSS_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_INTERGRAL_BOSS_KILLINFO>.Value, "MSG_CG_INTERGRAL_BOSS_KILLINFO",OnResponse_MSG_CG_INTERGRAL_BOSS_KILLINFO);

Parser.AddResponser_Msg(Id<MSG_CG_SAVE_DEFEMSIVE>.Value, "MSG_CG_SAVE_DEFEMSIVE",OnResponse_MSG_CG_SAVE_DEFEMSIVE);

Parser.AddResponser_Msg(Id<MSG_CG_RESET_ARENA_FIGHT_TIME>.Value, "MSG_CG_RESET_ARENA_FIGHT_TIME",OnResponse_MSG_CG_RESET_ARENA_FIGHT_TIME);

Parser.AddResponser_Msg(Id<MSG_CG_GET_RANK_LEVEL_REWARD>.Value, "MSG_CG_GET_RANK_LEVEL_REWARD",OnResponse_MSG_CG_GET_RANK_LEVEL_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_GET_ARENA_CHALLENGERS>.Value, "MSG_CG_GET_ARENA_CHALLENGERS",OnResponse_MSG_CG_GET_ARENA_CHALLENGERS);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_ARENA_RANK_INFO>.Value, "MSG_CG_SHOW_ARENA_RANK_INFO",OnResponse_MSG_CG_SHOW_ARENA_RANK_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_ARENA_CHALLENGER>.Value, "MSG_CG_SHOW_ARENA_CHALLENGER",OnResponse_MSG_CG_SHOW_ARENA_CHALLENGER);

Parser.AddResponser_Msg(Id<MSG_CG_ENTER_ARENA_MAP>.Value, "MSG_CG_ENTER_ARENA_MAP",OnResponse_MSG_CG_ENTER_ARENA_MAP);

Parser.AddResponser_Msg(Id<MSG_CG_VERSUS_PLAYER>.Value, "MSG_CG_VERSUS_PLAYER",OnResponse_MSG_CG_VERSUS_PLAYER);

Parser.AddResponser_Msg(Id<MSG_CG_SECRET_AREA_INFO>.Value, "MSG_CG_SECRET_AREA_INFO",OnResponse_MSG_CG_SECRET_AREA_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_SECRET_AREA_SWEEP>.Value, "MSG_CG_SECRET_AREA_SWEEP",OnResponse_MSG_CG_SECRET_AREA_SWEEP);

Parser.AddResponser_Msg(Id<MSG_CG_SECRET_AREA_RANK_INFO>.Value, "MSG_CG_SECRET_AREA_RANK_INFO",OnResponse_MSG_CG_SECRET_AREA_RANK_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_SECRET_AREA_CONT_FIGHT>.Value, "MSG_CG_SECRET_AREA_CONT_FIGHT",OnResponse_MSG_CG_SECRET_AREA_CONT_FIGHT);

Parser.AddResponser_Msg(Id<MSG_CG_GET_PASSCARD_LEVEL_REWARD>.Value, "MSG_CG_GET_PASSCARD_LEVEL_REWARD",OnResponse_MSG_CG_GET_PASSCARD_LEVEL_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_GET_PASSCARD_DAILY_REWARD>.Value, "MSG_CG_GET_PASSCARD_DAILY_REWARD",OnResponse_MSG_CG_GET_PASSCARD_DAILY_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_GET_PASSCARD_PANEL_INFO>.Value, "MSG_CG_GET_PASSCARD_PANEL_INFO",OnResponse_MSG_CG_GET_PASSCARD_PANEL_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_GET_PASSCARD_RECHARGED_LEVEL>.Value, "MSG_CG_GET_PASSCARD_RECHARGED_LEVEL",OnResponse_MSG_CG_GET_PASSCARD_RECHARGED_LEVEL);

Parser.AddResponser_Msg(Id<MSG_CG_GET_PASSCARD_RECHARGED>.Value, "MSG_CG_GET_PASSCARD_RECHARGED",OnResponse_MSG_CG_GET_PASSCARD_RECHARGED);

Parser.AddResponser_Msg(Id<MSG_CG_GET_PASSCARD_TASK_EXP>.Value, "MSG_CG_GET_PASSCARD_TASK_EXP",OnResponse_MSG_CG_GET_PASSCARD_TASK_EXP);

Parser.AddResponser_Msg(Id<MSG_CG_DRAW_HERO>.Value, "MSG_CG_DRAW_HERO",OnResponse_MSG_CG_DRAW_HERO);

Parser.AddResponser_Msg(Id<MSG_CG_ACTIVATE_HERO_COMBO>.Value, "MSG_CG_ACTIVATE_HERO_COMBO",OnResponse_MSG_CG_ACTIVATE_HERO_COMBO);

Parser.AddResponser_Msg(Id<MSG_CG_CHAPTER_INFO>.Value, "MSG_CG_CHAPTER_INFO",OnResponse_MSG_CG_CHAPTER_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_CHAPTER_REWARD>.Value, "MSG_CG_CHAPTER_REWARD",OnResponse_MSG_CG_CHAPTER_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_CHAPTER_SWEEP>.Value, "MSG_CG_CHAPTER_SWEEP",OnResponse_MSG_CG_CHAPTER_SWEEP);

Parser.AddResponser_Msg(Id<MSG_CG_CHAPTER_BUY_POWER>.Value, "MSG_CG_CHAPTER_BUY_POWER",OnResponse_MSG_CG_CHAPTER_BUY_POWER);

Parser.AddResponser_Msg(Id<MSG_CG_CHAPTER_NEXT_PAGE>.Value, "MSG_CG_CHAPTER_NEXT_PAGE",OnResponse_MSG_CG_CHAPTER_NEXT_PAGE);

Parser.AddResponser_Msg(Id<MSG_CG_BENEFIT_INFO>.Value, "MSG_CG_BENEFIT_INFO",OnResponse_MSG_CG_BENEFIT_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_BENEFIT_SWEEP>.Value, "MSG_CG_BENEFIT_SWEEP",OnResponse_MSG_CG_BENEFIT_SWEEP);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_HERO_INFO>.Value, "MSG_CG_GOD_HERO_INFO",OnResponse_MSG_CG_GOD_HERO_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_BUY_POWER>.Value, "MSG_CG_GOD_PATH_BUY_POWER",OnResponse_MSG_CG_GOD_PATH_BUY_POWER);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_SEVEN_FIGHT_START>.Value, "MSG_CG_GOD_PATH_SEVEN_FIGHT_START",OnResponse_MSG_CG_GOD_PATH_SEVEN_FIGHT_START);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_USE_ITEM>.Value, "MSG_CG_GOD_PATH_USE_ITEM",OnResponse_MSG_CG_GOD_PATH_USE_ITEM);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_TRAIN_BODY_BUY>.Value, "MSG_CG_GOD_PATH_TRAIN_BODY_BUY",OnResponse_MSG_CG_GOD_PATH_TRAIN_BODY_BUY);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_TRAIN_BODY>.Value, "MSG_CG_GOD_PATH_TRAIN_BODY",OnResponse_MSG_CG_GOD_PATH_TRAIN_BODY);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_FINISH_STAGE_TASK>.Value, "MSG_CG_GOD_FINISH_STAGE_TASK",OnResponse_MSG_CG_GOD_FINISH_STAGE_TASK);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE>.Value, "MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE",OnResponse_MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_BUY_OCEAN_HEART>.Value, "MSG_CG_GOD_PATH_BUY_OCEAN_HEART",OnResponse_MSG_CG_GOD_PATH_BUY_OCEAN_HEART);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART>.Value, "MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART",OnResponse_MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_OCEAN_HEART_DRAW>.Value, "MSG_CG_GOD_PATH_OCEAN_HEART_DRAW",OnResponse_MSG_CG_GOD_PATH_OCEAN_HEART_DRAW);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_BUY_TRIDENT>.Value, "MSG_CG_GOD_PATH_BUY_TRIDENT",OnResponse_MSG_CG_GOD_PATH_BUY_TRIDENT);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_USE_TRIDENT>.Value, "MSG_CG_GOD_PATH_USE_TRIDENT",OnResponse_MSG_CG_GOD_PATH_USE_TRIDENT);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_TRIDENT_RESULT>.Value, "MSG_CG_GOD_PATH_TRIDENT_RESULT",OnResponse_MSG_CG_GOD_PATH_TRIDENT_RESULT);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_PUSH_TRIDENT>.Value, "MSG_CG_GOD_PATH_PUSH_TRIDENT",OnResponse_MSG_CG_GOD_PATH_PUSH_TRIDENT);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_LIGHT_PUZZLE>.Value, "MSG_CG_GOD_PATH_LIGHT_PUZZLE",OnResponse_MSG_CG_GOD_PATH_LIGHT_PUZZLE);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP>.Value, "MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP",OnResponse_MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_HEIGHT_ROCK>.Value, "MSG_CG_GOD_PATH_HEIGHT_ROCK",OnResponse_MSG_CG_GOD_PATH_HEIGHT_ROCK);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_HEIGHT_USE_ITEM>.Value, "MSG_CG_GOD_PATH_HEIGHT_USE_ITEM",OnResponse_MSG_CG_GOD_PATH_HEIGHT_USE_ITEM);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM>.Value, "MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM",OnResponse_MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD>.Value, "MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD",OnResponse_MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_HEIGHT_GET_REWARD>.Value, "MSG_CG_GOD_PATH_HEIGHT_GET_REWARD",OnResponse_MSG_CG_GOD_PATH_HEIGHT_GET_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO>.Value, "MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO",OnResponse_MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_WELFARE_TRIGGER_STATE>.Value, "MSG_CG_WELFARE_TRIGGER_STATE",OnResponse_MSG_CG_WELFARE_TRIGGER_STATE);

Parser.AddResponser_Msg(Id<MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE>.Value, "MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE",OnResponse_MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD>.Value, "MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD",OnResponse_MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD>.Value, "MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD",OnResponse_MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_ENTER_CROSS_BATTLE_MAP>.Value, "MSG_CG_ENTER_CROSS_BATTLE_MAP",OnResponse_MSG_CG_ENTER_CROSS_BATTLE_MAP);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER>.Value, "MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER",OnResponse_MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_CROSS_BATTLE_FINALS>.Value, "MSG_CG_SHOW_CROSS_BATTLE_FINALS",OnResponse_MSG_CG_SHOW_CROSS_BATTLE_FINALS);

Parser.AddResponser_Msg(Id<MSG_CG_SHOW_CROSS_LEADER_INFO>.Value, "MSG_CG_SHOW_CROSS_LEADER_INFO",OnResponse_MSG_CG_SHOW_CROSS_LEADER_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_UPDATE_CROSS_QUEUE>.Value, "MSG_CG_UPDATE_CROSS_QUEUE",OnResponse_MSG_CG_UPDATE_CROSS_QUEUE);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CROSS_VIDEO>.Value, "MSG_CG_GET_CROSS_VIDEO",OnResponse_MSG_CG_GET_CROSS_VIDEO);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD>.Value, "MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD",OnResponse_MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_GET_GUESSING_INFO>.Value, "MSG_CG_GET_GUESSING_INFO",OnResponse_MSG_CG_GET_GUESSING_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_CROSS_GUESSING_CHOOSE>.Value, "MSG_CG_CROSS_GUESSING_CHOOSE",OnResponse_MSG_CG_CROSS_GUESSING_CHOOSE);

Parser.AddResponser_Msg(Id<MSG_CG_GET_WISHPOOL_UPDATE>.Value, "MSG_CG_GET_WISHPOOL_UPDATE",OnResponse_MSG_CG_GET_WISHPOOL_UPDATE);

Parser.AddResponser_Msg(Id<MSG_CG_USINIG_WISHPOOL>.Value, "MSG_CG_USINIG_WISHPOOL",OnResponse_MSG_CG_USINIG_WISHPOOL);

Parser.AddResponser_Msg(Id<MSG_CG_CAMPBUILD_GO>.Value, "MSG_CG_CAMPBUILD_GO",OnResponse_MSG_CG_CAMPBUILD_GO);

Parser.AddResponser_Msg(Id<MSG_CG_BUY_CAMPBUILD_GO_COUNT>.Value, "MSG_CG_BUY_CAMPBUILD_GO_COUNT",OnResponse_MSG_CG_BUY_CAMPBUILD_GO_COUNT);

Parser.AddResponser_Msg(Id<MSG_CG_CAMPBUILD_RANK_LIST>.Value, "MSG_CG_CAMPBUILD_RANK_LIST",OnResponse_MSG_CG_CAMPBUILD_RANK_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_OPEN_CAMPBUILD_BOX>.Value, "MSG_CG_OPEN_CAMPBUILD_BOX",OnResponse_MSG_CG_OPEN_CAMPBUILD_BOX);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CAMPBUILD_INFO>.Value, "MSG_CG_GET_CAMPBUILD_INFO",OnResponse_MSG_CG_GET_CAMPBUILD_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CAMPBATTLE_INFO>.Value, "MSG_CG_GET_CAMPBATTLE_INFO",OnResponse_MSG_CG_GET_CAMPBATTLE_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_GET_FORT_INFO>.Value, "MSG_CG_GET_FORT_INFO",OnResponse_MSG_CG_GET_FORT_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CAMPBATTLE_RANK_LIST>.Value, "MSG_CG_GET_CAMPBATTLE_RANK_LIST",OnResponse_MSG_CG_GET_CAMPBATTLE_RANK_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_CAMP_CREATE_DUNGEON>.Value, "MSG_CG_CAMP_CREATE_DUNGEON",OnResponse_MSG_CG_CAMP_CREATE_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_CG_OPEN_CAMP_BOX>.Value, "MSG_CG_OPEN_CAMP_BOX",OnResponse_MSG_CG_OPEN_CAMP_BOX);

Parser.AddResponser_Msg(Id<MSG_CG_CHECK_IN_BATTLE_RANK>.Value, "MSG_CG_CHECK_IN_BATTLE_RANK",OnResponse_MSG_CG_CHECK_IN_BATTLE_RANK);

Parser.AddResponser_Msg(Id<MSG_CG_USE_NATURE_ITEM>.Value, "MSG_CG_USE_NATURE_ITEM",OnResponse_MSG_CG_USE_NATURE_ITEM);

Parser.AddResponser_Msg(Id<MSG_CG_UPDATE_DEFENSIVE_QUEUE>.Value, "MSG_CG_UPDATE_DEFENSIVE_QUEUE",OnResponse_MSG_CG_UPDATE_DEFENSIVE_QUEUE);

Parser.AddResponser_Msg(Id<MSG_CG_GIVEUP_FORT>.Value, "MSG_CG_GIVEUP_FORT",OnResponse_MSG_CG_GIVEUP_FORT);

Parser.AddResponser_Msg(Id<MSG_CG_HOLD_FORT>.Value, "MSG_CG_HOLD_FORT",OnResponse_MSG_CG_HOLD_FORT);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CAMPBATTLE_ANNOUNCE>.Value, "MSG_CG_GET_CAMPBATTLE_ANNOUNCE",OnResponse_MSG_CG_GET_CAMPBATTLE_ANNOUNCE);

Parser.AddResponser_Msg(Id<MSG_CG_TOWER_INFO>.Value, "MSG_CG_TOWER_INFO",OnResponse_MSG_CG_TOWER_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_TOWER_REWARD>.Value, "MSG_CG_TOWER_REWARD",OnResponse_MSG_CG_TOWER_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_TOWER_EXECUTE_TASK>.Value, "MSG_CG_TOWER_EXECUTE_TASK",OnResponse_MSG_CG_TOWER_EXECUTE_TASK);

Parser.AddResponser_Msg(Id<MSG_CG_TOWER_SELECT_BUFF>.Value, "MSG_CG_TOWER_SELECT_BUFF",OnResponse_MSG_CG_TOWER_SELECT_BUFF);

Parser.AddResponser_Msg(Id<MSG_CG_TOWER_BUFF>.Value, "MSG_CG_TOWER_BUFF",OnResponse_MSG_CG_TOWER_BUFF);

Parser.AddResponser_Msg(Id<MSG_CG_UPDATE_TOWER_HERO_POS>.Value, "MSG_CG_UPDATE_TOWER_HERO_POS",OnResponse_MSG_CG_UPDATE_TOWER_HERO_POS);

Parser.AddResponser_Msg(Id<MSG_CG_TOWER_HERO_REVIVE>.Value, "MSG_CG_TOWER_HERO_REVIVE",OnResponse_MSG_CG_TOWER_HERO_REVIVE);

Parser.AddResponser_Msg(Id<MSG_CG_TOWER_SHOP_ITEM>.Value, "MSG_CG_TOWER_SHOP_ITEM",OnResponse_MSG_CG_TOWER_SHOP_ITEM);

Parser.AddResponser_Msg(Id<MSG_CG_GET_RANK_LIST_BY_TYPE>.Value, "MSG_CG_GET_RANK_LIST_BY_TYPE",OnResponse_MSG_CG_GET_RANK_LIST_BY_TYPE);

Parser.AddResponser_Msg(Id<MSG_CG_RANK_REWARD_LIST>.Value, "MSG_CG_RANK_REWARD_LIST",OnResponse_MSG_CG_RANK_REWARD_LIST);

Parser.AddResponser_Msg(Id<MSG_CG_GET_RANK_REWARD>.Value, "MSG_CG_GET_RANK_REWARD",OnResponse_MSG_CG_GET_RANK_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_TRANSFER_ENTER_MAP>.Value, "MSG_CG_TRANSFER_ENTER_MAP",OnResponse_MSG_CG_TRANSFER_ENTER_MAP);

Parser.AddResponser_Msg(Id<MSG_CG_ONHOOK_INFO>.Value, "MSG_CG_ONHOOK_INFO",OnResponse_MSG_CG_ONHOOK_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_ONHOOK_GET_REWARD>.Value, "MSG_CG_ONHOOK_GET_REWARD",OnResponse_MSG_CG_ONHOOK_GET_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_PUSHFIGURE_FINISHTASK>.Value, "MSG_CG_PUSHFIGURE_FINISHTASK",OnResponse_MSG_CG_PUSHFIGURE_FINISHTASK);

Parser.AddResponser_Msg(Id<MSG_CG_OPEN_RESONANCE_GRID>.Value, "MSG_CG_OPEN_RESONANCE_GRID",OnResponse_MSG_CG_OPEN_RESONANCE_GRID);

Parser.AddResponser_Msg(Id<MSG_CG_ADD_RESONANCE>.Value, "MSG_CG_ADD_RESONANCE",OnResponse_MSG_CG_ADD_RESONANCE);

Parser.AddResponser_Msg(Id<MSG_CG_SUB_RESONANCE>.Value, "MSG_CG_SUB_RESONANCE",OnResponse_MSG_CG_SUB_RESONANCE);

Parser.AddResponser_Msg(Id<MSG_CG_RESONANCE_LEVEL_UP>.Value, "MSG_CG_RESONANCE_LEVEL_UP",OnResponse_MSG_CG_RESONANCE_LEVEL_UP);

Parser.AddResponser_Msg(Id<MSG_CG_GIFT_CODE_REWARD>.Value, "MSG_CG_GIFT_CODE_REWARD",OnResponse_MSG_CG_GIFT_CODE_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_CHECK_CODE_UNIQUE>.Value, "MSG_CG_CHECK_CODE_UNIQUE",OnResponse_MSG_CG_CHECK_CODE_UNIQUE);

Parser.AddResponser_Msg(Id<MSG_CG_BROTHERS_INVITE>.Value, "MSG_CG_BROTHERS_INVITE",OnResponse_MSG_CG_BROTHERS_INVITE);

Parser.AddResponser_Msg(Id<MSG_CG_BROTHERS_RESPONSE>.Value, "MSG_CG_BROTHERS_RESPONSE",OnResponse_MSG_CG_BROTHERS_RESPONSE);

Parser.AddResponser_Msg(Id<MSG_CG_BROTHERS_REMOVE>.Value, "MSG_CG_BROTHERS_REMOVE",OnResponse_MSG_CG_BROTHERS_REMOVE);

Parser.AddResponser_Msg(Id<MSG_CG_FRIEND_RESPONSE>.Value, "MSG_CG_FRIEND_RESPONSE",OnResponse_MSG_CG_FRIEND_RESPONSE);

Parser.AddResponser_Msg(Id<MSG_CG_ONEKEY_IGNORE_INVITER>.Value, "MSG_CG_ONEKEY_IGNORE_INVITER",OnResponse_MSG_CG_ONEKEY_IGNORE_INVITER);

Parser.AddResponser_Msg(Id<MSG_CG_SHOVEL_GAME_REWARDS>.Value, "MSG_CG_SHOVEL_GAME_REWARDS",OnResponse_MSG_CG_SHOVEL_GAME_REWARDS);

Parser.AddResponser_Msg(Id<MSG_CG_SHOVEL_GAME_START>.Value, "MSG_CG_SHOVEL_GAME_START",OnResponse_MSG_CG_SHOVEL_GAME_START);

Parser.AddResponser_Msg(Id<MSG_CG_LIGHT_TREASURE_PUZZLE>.Value, "MSG_CG_LIGHT_TREASURE_PUZZLE",OnResponse_MSG_CG_LIGHT_TREASURE_PUZZLE);

Parser.AddResponser_Msg(Id<MSG_CG_TREASURE_FLY_START>.Value, "MSG_CG_TREASURE_FLY_START",OnResponse_MSG_CG_TREASURE_FLY_START);

Parser.AddResponser_Msg(Id<MSG_CG_TREASURE_FLY_DONE>.Value, "MSG_CG_TREASURE_FLY_DONE",OnResponse_MSG_CG_TREASURE_FLY_DONE);

Parser.AddResponser_Msg(Id<MSG_CG_LOOK_PUZZLE_INFO>.Value, "MSG_CG_LOOK_PUZZLE_INFO",OnResponse_MSG_CG_LOOK_PUZZLE_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_CONTRIBUTION_INFO>.Value, "MSG_CG_CONTRIBUTION_INFO",OnResponse_MSG_CG_CONTRIBUTION_INFO);

Parser.AddResponser_Msg(Id<MSG_CG_GET_CONTRIBUTION_REWARD>.Value, "MSG_CG_GET_CONTRIBUTION_REWARD",OnResponse_MSG_CG_GET_CONTRIBUTION_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_GET_THEMEPASS_REWARD>.Value, "MSG_CG_GET_THEMEPASS_REWARD",OnResponse_MSG_CG_GET_THEMEPASS_REWARD);

Parser.AddResponser_Msg(Id<MSG_CG_THEMEBOSS_DUNGEON>.Value, "MSG_CG_THEMEBOSS_DUNGEON",OnResponse_MSG_CG_THEMEBOSS_DUNGEON);

Parser.AddResponser_Msg(Id<MSG_CG_GET_THEMEBOSS_REWARD>.Value, "MSG_CG_GET_THEMEBOSS_REWARD",OnResponse_MSG_CG_GET_THEMEBOSS_REWARD);

Parser.AddResponser_Msg(Id<MSG_CB_HEARTBEAT>.Value, "MSG_CB_HEARTBEAT",OnResponse_MSG_CB_HEARTBEAT);

Parser.AddResponser_Msg(Id<MSG_CB_USER_LOGIN>.Value, "MSG_CB_USER_LOGIN",OnResponse_MSG_CB_USER_LOGIN);

Parser.AddResponser_Msg(Id<MSG_CB_LOGIN_SERVERS>.Value, "MSG_CB_LOGIN_SERVERS",OnResponse_MSG_CB_LOGIN_SERVERS);

Parser.AddResponser_Msg(Id<MSG_CB_SERVER_STATE>.Value, "MSG_CB_SERVER_STATE",OnResponse_MSG_CB_SERVER_STATE);

Parser.AddResponser_Msg(Id<MSG_BC_HEARTBEAT>.Value, "MSG_BC_HEARTBEAT",OnResponse_MSG_BC_HEARTBEAT);

Parser.AddResponser_Msg(Id<MSG_BC_USER_LOGIN>.Value, "MSG_BC_USER_LOGIN",OnResponse_MSG_BC_USER_LOGIN);

Parser.AddResponser_Msg(Id<MSG_BC_LOGIN_SERVERS>.Value, "MSG_BC_LOGIN_SERVERS",OnResponse_MSG_BC_LOGIN_SERVERS);

Parser.AddResponser_Msg(Id<MSG_BC_USER_LOGIN_ERROR>.Value, "MSG_BC_USER_LOGIN_ERROR",OnResponse_MSG_BC_USER_LOGIN_ERROR);

Parser.AddResponser_Msg(Id<MSG_BC_SERVER_STATE>.Value, "MSG_BC_SERVER_STATE",OnResponse_MSG_BC_SERVER_STATE);


}
public bool RouteSend(SendMethodInterface sendHandler,string className,object msg)
{
switch (className)
{
case "MSG_CG_CHARACTER_LIST":
return sendHandler.Send((MSG_CG_CHARACTER_LIST)msg);

case "MSG_CG_CREATE_CHARACTER":
return sendHandler.Send((MSG_CG_CREATE_CHARACTER)msg);

case "MSG_CG_TO_ZONE":
return sendHandler.Send((MSG_CG_TO_ZONE)msg);

case "MSG_CG_MAP_LOADING_DONE":
return sendHandler.Send((MSG_CG_MAP_LOADING_DONE)msg);

case "MSG_CG_HEARTBEAT":
return sendHandler.Send((MSG_CG_HEARTBEAT)msg);

case "MSG_CG_SHIP_STEP":
return sendHandler.Send((MSG_CG_SHIP_STEP)msg);

case "MSG_CG_CHARACTER_MOVE":
return sendHandler.Send((MSG_CG_CHARACTER_MOVE)msg);

case "MSG_CG_MOVE_ZONE":
return sendHandler.Send((MSG_CG_MOVE_ZONE)msg);

case "MSG_CG_AUTOPATHFINDING":
return sendHandler.Send((MSG_CG_AUTOPATHFINDING)msg);

case "MSG_CG_GEOGRAPHY":
return sendHandler.Send((MSG_CG_GEOGRAPHY)msg);

case "MSG_CG_RECONNECT_LOGIN":
return sendHandler.Send((MSG_CG_RECONNECT_LOGIN)msg);

case "MSG_CG_CROSS_PORTAL":
return sendHandler.Send((MSG_CG_CROSS_PORTAL)msg);

case "MSG_CG_GET_BLOWFISHKEY":
return sendHandler.Send((MSG_CG_GET_BLOWFISHKEY)msg);

case "MSG_CG_SUGGEST":
return sendHandler.Send((MSG_CG_SUGGEST)msg);

case "MSG_CG_LOGOUT":
return sendHandler.Send((MSG_CG_LOGOUT)msg);

case "MSG_CG_SAVE_GUIDE_ID":
return sendHandler.Send((MSG_CG_SAVE_GUIDE_ID)msg);

case "MSG_CG_SAVE_MAIN_LINE_ID":
return sendHandler.Send((MSG_CG_SAVE_MAIN_LINE_ID)msg);

case "MSG_CG_SAVE_GAME_COMMENT":
return sendHandler.Send((MSG_CG_SAVE_GAME_COMMENT)msg);

case "MSG_CG_CHANGE_CHANNEL":
return sendHandler.Send((MSG_CG_CHANGE_CHANNEL)msg);

case "MSG_CG_LOGIN":
return sendHandler.Send((MSG_CG_LOGIN)msg);

case "MSG_CG_ITEM_USE":
return sendHandler.Send((MSG_CG_ITEM_USE)msg);

case "MSG_CG_ITEM_SELL":
return sendHandler.Send((MSG_CG_ITEM_SELL)msg);

case "MSG_CG_ITEM_BUY":
return sendHandler.Send((MSG_CG_ITEM_BUY)msg);

case "MSG_CG_USE_FIREWORKS":
return sendHandler.Send((MSG_CG_USE_FIREWORKS)msg);

case "MSG_CG_ITEM_ID_NUM":
return sendHandler.Send((MSG_CG_ITEM_ID_NUM)msg);

case "MSG_CG_ITEM_COMPOSE":
return sendHandler.Send((MSG_CG_ITEM_COMPOSE)msg);

case "MSG_CG_ITEM_RESOLVE":
return sendHandler.Send((MSG_CG_ITEM_RESOLVE)msg);

case "MSG_CG_SMELT_SOULBONE":
return sendHandler.Send((MSG_CG_SMELT_SOULBONE)msg);

case "MSG_CG_SOULBONE":
return sendHandler.Send((MSG_CG_SOULBONE)msg);

case "MSG_CG_EQUIP_SOULBONE":
return sendHandler.Send((MSG_CG_EQUIP_SOULBONE)msg);

case "MSG_CG_ITEM_FORGE":
return sendHandler.Send((MSG_CG_ITEM_FORGE)msg);

case "MSG_CG_BAGSPACE_INC":
return sendHandler.Send((MSG_CG_BAGSPACE_INC)msg);

case "MSG_CG_ITEM_BATCH_RESOLVE":
return sendHandler.Send((MSG_CG_ITEM_BATCH_RESOLVE)msg);

case "MSG_CG_ITEM_USE_BATCH":
return sendHandler.Send((MSG_CG_ITEM_USE_BATCH)msg);

case "MSG_CG_ITEM_USER_INFO":
return sendHandler.Send((MSG_CG_ITEM_USER_INFO)msg);

case "MSG_CG_RECEIVE_ITEM":
return sendHandler.Send((MSG_CG_RECEIVE_ITEM)msg);

case "MSG_CG_EMAIL_READ":
return sendHandler.Send((MSG_CG_EMAIL_READ)msg);

case "MSG_CG_PICKUP_ATTACHMENT":
return sendHandler.Send((MSG_CG_PICKUP_ATTACHMENT)msg);

case "MSG_CG_EMAIL_OPENE_BOX":
return sendHandler.Send((MSG_CG_EMAIL_OPENE_BOX)msg);

case "MSG_CG_SHOP_INFO":
return sendHandler.Send((MSG_CG_SHOP_INFO)msg);

case "MSG_CG_SHOP_BUY_ITEM":
return sendHandler.Send((MSG_CG_SHOP_BUY_ITEM)msg);

case "MSG_CG_SHOP_REFRESH":
return sendHandler.Send((MSG_CG_SHOP_REFRESH)msg);

case "MSG_CG_SHOP_SOULBONE_BONUS":
return sendHandler.Send((MSG_CG_SHOP_SOULBONE_BONUS)msg);

case "MSG_CG_SHOP_SOULBONE_REWARD":
return sendHandler.Send((MSG_CG_SHOP_SOULBONE_REWARD)msg);

case "MSG_CG_BUY_SHOP_ITEM":
return sendHandler.Send((MSG_CG_BUY_SHOP_ITEM)msg);

case "MSG_CG_SAVE_ORDER":
return sendHandler.Send((MSG_CG_SAVE_ORDER)msg);

case "MSG_CG_GET_RECHARGE_HISTORY":
return sendHandler.Send((MSG_CG_GET_RECHARGE_HISTORY)msg);

case "MSG_CG_DELETE_RECHARGE_HISTORY":
return sendHandler.Send((MSG_CG_DELETE_RECHARGE_HISTORY)msg);

case "MSG_CG_DEBUG_RECHARGE":
return sendHandler.Send((MSG_CG_DEBUG_RECHARGE)msg);

case "MSG_CG_BUY_RECHARGE_GIFT":
return sendHandler.Send((MSG_CG_BUY_RECHARGE_GIFT)msg);

case "MSG_CG_RECEIVE_RECHARGE_REWARD":
return sendHandler.Send((MSG_CG_RECEIVE_RECHARGE_REWARD)msg);

case "MSG_CG_USE_RECHARGE_TOKEN":
return sendHandler.Send((MSG_CG_USE_RECHARGE_TOKEN)msg);

case "MSG_CG_GET_ORDER_ID":
return sendHandler.Send((MSG_CG_GET_ORDER_ID)msg);

case "MSG_CG_FRIEND_RECOMMEND":
return sendHandler.Send((MSG_CG_FRIEND_RECOMMEND)msg);

case "MSG_CG_FRIEND_SEARCH":
return sendHandler.Send((MSG_CG_FRIEND_SEARCH)msg);

case "MSG_CG_FRIEND_ADD":
return sendHandler.Send((MSG_CG_FRIEND_ADD)msg);

case "MSG_CG_FRIEND_DELETE":
return sendHandler.Send((MSG_CG_FRIEND_DELETE)msg);

case "MSG_CG_FRIEND_RECENT_LIST":
return sendHandler.Send((MSG_CG_FRIEND_RECENT_LIST)msg);

case "MSG_CG_FRIEND_BLACK_LIST":
return sendHandler.Send((MSG_CG_FRIEND_BLACK_LIST)msg);

case "MSG_CG_FRIEND_LIST":
return sendHandler.Send((MSG_CG_FRIEND_LIST)msg);

case "MSG_CG_FRIEND_BLACK_ADD":
return sendHandler.Send((MSG_CG_FRIEND_BLACK_ADD)msg);

case "MSG_CG_FRIEND_BLACK_DEL":
return sendHandler.Send((MSG_CG_FRIEND_BLACK_DEL)msg);

case "MSG_CG_FRIEND_HEART_GIVE":
return sendHandler.Send((MSG_CG_FRIEND_HEART_GIVE)msg);

case "MSG_CG_FRIEND_HEART_COUNT_BUY":
return sendHandler.Send((MSG_CG_FRIEND_HEART_COUNT_BUY)msg);

case "MSG_CG_REPAY_FRIENDS_HEART":
return sendHandler.Send((MSG_CG_REPAY_FRIENDS_HEART)msg);

case "MSG_CG_CREATE_GUILD":
return sendHandler.Send((MSG_CG_CREATE_GUILD)msg);

case "MSG_CG_CHAT_REPORT":
return sendHandler.Send((MSG_CG_CHAT_REPORT)msg);

case "MSG_CG_NEARBY_EMOJI":
return sendHandler.Send((MSG_CG_NEARBY_EMOJI)msg);

case "MSG_CG_TIP_OFF":
return sendHandler.Send((MSG_CG_TIP_OFF)msg);

case "MSG_CG_ACTIVITY_CHAT_BUBBLE":
return sendHandler.Send((MSG_CG_ACTIVITY_CHAT_BUBBLE)msg);

case "MSG_CG_USE_CHAT_TRUMPET":
return sendHandler.Send((MSG_CG_USE_CHAT_TRUMPET)msg);

case "MSG_CG_CHAT":
return sendHandler.Send((MSG_CG_CHAT)msg);

case "MSG_CG_CHECK_CHATLIMIT":
return sendHandler.Send((MSG_CG_CHECK_CHATLIMIT)msg);

case "MSG_CG_BUY_TRUMPET":
return sendHandler.Send((MSG_CG_BUY_TRUMPET)msg);

case "MSG_CG_CLEAR_BUBBLE_REDPOINT":
return sendHandler.Send((MSG_CG_CLEAR_BUBBLE_REDPOINT)msg);

case "MSG_CG_TASK_COMPLETE":
return sendHandler.Send((MSG_CG_TASK_COMPLETE)msg);

case "MSG_CG_TASK_COLLECT":
return sendHandler.Send((MSG_CG_TASK_COLLECT)msg);

case "MSG_CG_TASK_SELECT":
return sendHandler.Send((MSG_CG_TASK_SELECT)msg);

case "MSG_CG_TASKFLY_FLY_DONE":
return sendHandler.Send((MSG_CG_TASKFLY_FLY_DONE)msg);

case "MSG_CG_TASKFLY_STARTPATHFINDING":
return sendHandler.Send((MSG_CG_TASKFLY_STARTPATHFINDING)msg);

case "MSG_CG_TASK_MAKE":
return sendHandler.Send((MSG_CG_TASK_MAKE)msg);

case "MSG_CG_OPENE_EMAIL_TASK":
return sendHandler.Send((MSG_CG_OPENE_EMAIL_TASK)msg);

case "MSG_CG_ACTIVITY_COMPLETE":
return sendHandler.Send((MSG_CG_ACTIVITY_COMPLETE)msg);

case "MSG_CG_ACTIVITY_TYPE_COMPLETE":
return sendHandler.Send((MSG_CG_ACTIVITY_TYPE_COMPLETE)msg);

case "MSG_CG_ACTIVITY_RELATED_COMPLETE":
return sendHandler.Send((MSG_CG_ACTIVITY_RELATED_COMPLETE)msg);

case "MSG_CG_SHOW_PLAYER":
return sendHandler.Send((MSG_CG_SHOW_PLAYER)msg);

case "MSG_CG_CHANGE_NAME":
return sendHandler.Send((MSG_CG_CHANGE_NAME)msg);

case "MSG_CG_SHOW_FACEICON":
return sendHandler.Send((MSG_CG_SHOW_FACEICON)msg);

case "MSG_CG_SHOW_FACEJPG":
return sendHandler.Send((MSG_CG_SHOW_FACEJPG)msg);

case "MSG_CG_SET_SEX":
return sendHandler.Send((MSG_CG_SET_SEX)msg);

case "MSG_CG_SET_BIRTHDAY":
return sendHandler.Send((MSG_CG_SET_BIRTHDAY)msg);

case "MSG_CG_SET_SIGNATURE":
return sendHandler.Send((MSG_CG_SET_SIGNATURE)msg);

case "MSG_CG_SHOW_VOICE":
return sendHandler.Send((MSG_CG_SHOW_VOICE)msg);

case "MSG_CG_PRESENT_GIFT":
return sendHandler.Send((MSG_CG_PRESENT_GIFT)msg);

case "MSG_CG_GET_GIFTRECORD":
return sendHandler.Send((MSG_CG_GET_GIFTRECORD)msg);

case "MSG_CG_SET_SOCIAL_NUM":
return sendHandler.Send((MSG_CG_SET_SOCIAL_NUM)msg);

case "MSG_CG_GET_SOCIAL_NUM":
return sendHandler.Send((MSG_CG_GET_SOCIAL_NUM)msg);

case "MSG_CG_SHOW_CAREER":
return sendHandler.Send((MSG_CG_SHOW_CAREER)msg);

case "MSG_CG_GET_RANKING_FRIEND_LIST":
return sendHandler.Send((MSG_CG_GET_RANKING_FRIEND_LIST)msg);

case "MSG_CG_GET_RANKING_ALL_LIST":
return sendHandler.Send((MSG_CG_GET_RANKING_ALL_LIST)msg);

case "MSG_CG_GET_RANKING_NEARBY_LIST":
return sendHandler.Send((MSG_CG_GET_RANKING_NEARBY_LIST)msg);

case "MSG_CG_CHANGE_TITLE":
return sendHandler.Send((MSG_CG_CHANGE_TITLE)msg);

case "MSG_CG_TITLE_CONDITION_COUNT":
return sendHandler.Send((MSG_CG_TITLE_CONDITION_COUNT)msg);

case "MSG_CG_LOOK_TITLE":
return sendHandler.Send((MSG_CG_LOOK_TITLE)msg);

case "MSG_CG_UPLOAD_PHOTO":
return sendHandler.Send((MSG_CG_UPLOAD_PHOTO)msg);

case "MSG_CG_REMOVE_PHOTO":
return sendHandler.Send((MSG_CG_REMOVE_PHOTO)msg);

case "MSG_CG_PHOTO_LIST":
return sendHandler.Send((MSG_CG_PHOTO_LIST)msg);

case "MSG_CG_POP_RANK":
return sendHandler.Send((MSG_CG_POP_RANK)msg);

case "MSG_CG_QUESTION":
return sendHandler.Send((MSG_CG_QUESTION)msg);

case "MSG_CG_QUESTIONNAIRE":
return sendHandler.Send((MSG_CG_QUESTIONNAIRE)msg);

case "MSG_CG_DAILY_QUESTION_COUNTER":
return sendHandler.Send((MSG_CG_DAILY_QUESTION_COUNTER)msg);

case "MSG_CG_DAILY_QUESTION_REWARD":
return sendHandler.Send((MSG_CG_DAILY_QUESTION_REWARD)msg);

case "MSG_CG_RADIO_GET_ALL_ANCHOR_RANK":
return sendHandler.Send((MSG_CG_RADIO_GET_ALL_ANCHOR_RANK)msg);

case "MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK":
return sendHandler.Send((MSG_CG_RADIO_GET_ANCHOR_CONTRIBUTION_RANK)msg);

case "MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK":
return sendHandler.Send((MSG_CG_RADIO_GET_ALL_CONTRIBUTION_RANK)msg);

case "MSG_CG_RADIO_GET_CONTRIBUTION_REWARD":
return sendHandler.Send((MSG_CG_RADIO_GET_CONTRIBUTION_REWARD)msg);

case "MSG_CG_RADIO_GIVE_GIFT":
return sendHandler.Send((MSG_CG_RADIO_GIVE_GIFT)msg);

case "MSG_CG_RADIO_ENTER":
return sendHandler.Send((MSG_CG_RADIO_ENTER)msg);

case "MSG_CG_RADIO_LEAVE":
return sendHandler.Send((MSG_CG_RADIO_LEAVE)msg);

case "MSG_CG_CALL_PET":
return sendHandler.Send((MSG_CG_CALL_PET)msg);

case "MSG_CG_RECALL_PET":
return sendHandler.Send((MSG_CG_RECALL_PET)msg);

case "MSG_CG_CALL_HERO":
return sendHandler.Send((MSG_CG_CALL_HERO)msg);

case "MSG_CG_RECALL_HERO":
return sendHandler.Send((MSG_CG_RECALL_HERO)msg);

case "MSG_CG_HERO_LEVEL_UP":
return sendHandler.Send((MSG_CG_HERO_LEVEL_UP)msg);

case "MSG_CG_HERO_AWAKEN":
return sendHandler.Send((MSG_CG_HERO_AWAKEN)msg);

case "MSG_CG_HERO_TITLE_UP":
return sendHandler.Send((MSG_CG_HERO_TITLE_UP)msg);

case "MSG_CG_HERO_CLICK_TALENT":
return sendHandler.Send((MSG_CG_HERO_CLICK_TALENT)msg);

case "MSG_CG_HERO_RESET_TALENT":
return sendHandler.Send((MSG_CG_HERO_RESET_TALENT)msg);

case "MSG_CG_HERO_CHANGE_FOLLOWER":
return sendHandler.Send((MSG_CG_HERO_CHANGE_FOLLOWER)msg);

case "MSG_CG_EQUIP_HERO":
return sendHandler.Send((MSG_CG_EQUIP_HERO)msg);

case "MSG_CG_HERO_STEPS_UP":
return sendHandler.Send((MSG_CG_HERO_STEPS_UP)msg);

case "MSG_CG_HERO_REVERT":
return sendHandler.Send((MSG_CG_HERO_REVERT)msg);

case "MSG_CG_MAIN_HERO_CHANGE":
return sendHandler.Send((MSG_CG_MAIN_HERO_CHANGE)msg);

case "MSG_CG_UPDATE_HERO_POS":
return sendHandler.Send((MSG_CG_UPDATE_HERO_POS)msg);

case "MSG_CG_HERO_POS":
return sendHandler.Send((MSG_CG_HERO_POS)msg);

case "MSG_CG_HERO_GOD_UNLOCK":
return sendHandler.Send((MSG_CG_HERO_GOD_UNLOCK)msg);

case "MSG_CG_HERO_GOD_EQUIP":
return sendHandler.Send((MSG_CG_HERO_GOD_EQUIP)msg);

case "MSG_CG_ONEKEY_HERO_STEPS_UP":
return sendHandler.Send((MSG_CG_ONEKEY_HERO_STEPS_UP)msg);

case "MSG_CG_CAST_SKILL":
return sendHandler.Send((MSG_CG_CAST_SKILL)msg);

case "MSG_CG_CAST_HERO_SKILL":
return sendHandler.Send((MSG_CG_CAST_HERO_SKILL)msg);

case "MSG_CG_CHOOSE_CAMP":
return sendHandler.Send((MSG_CG_CHOOSE_CAMP)msg);

case "MSG_CG_SHOW_CAMP_PANEL_INFO":
return sendHandler.Send((MSG_CG_SHOW_CAMP_PANEL_INFO)msg);

case "MSG_CG_SHOW_CAMP_INFO":
return sendHandler.Send((MSG_CG_SHOW_CAMP_INFO)msg);

case "MSG_CG_SHOW_CAMP_ELECTION_INFO":
return sendHandler.Send((MSG_CG_SHOW_CAMP_ELECTION_INFO)msg);

case "MSG_CG_GET_CAMP_REWARD":
return sendHandler.Send((MSG_CG_GET_CAMP_REWARD)msg);

case "MSG_CG_WORSHIP":
return sendHandler.Send((MSG_CG_WORSHIP)msg);

case "MSG_CG_VOTE":
return sendHandler.Send((MSG_CG_VOTE)msg);

case "MSG_CG_RUN_IN_ELECTION":
return sendHandler.Send((MSG_CG_RUN_IN_ELECTION)msg);

case "MSG_CG_CAMP_GATHER":
return sendHandler.Send((MSG_CG_CAMP_GATHER)msg);

case "MSG_CG_GATHER_DIALOGUE_COMPLETE":
return sendHandler.Send((MSG_CG_GATHER_DIALOGUE_COMPLETE)msg);

case "MSG_CG_GET_STARLEVEL":
return sendHandler.Send((MSG_CG_GET_STARLEVEL)msg);

case "MSG_CG_STAR_LEVELUP":
return sendHandler.Send((MSG_CG_STAR_LEVELUP)msg);

case "MSG_CG_TEAM_TYPE_LIST":
return sendHandler.Send((MSG_CG_TEAM_TYPE_LIST)msg);

case "MSG_CG_CREATE_TEAM":
return sendHandler.Send((MSG_CG_CREATE_TEAM)msg);

case "MSG_CG_JOIN_TEAM":
return sendHandler.Send((MSG_CG_JOIN_TEAM)msg);

case "MSG_CG_QUIT_TEAM":
return sendHandler.Send((MSG_CG_QUIT_TEAM)msg);

case "MSG_CG_KICK_TEAM_MEMBER":
return sendHandler.Send((MSG_CG_KICK_TEAM_MEMBER)msg);

case "MSG_CG_TRANDSFER_CAPTAIN":
return sendHandler.Send((MSG_CG_TRANDSFER_CAPTAIN)msg);

case "MSG_CG_ASK_JOIN_TEAM":
return sendHandler.Send((MSG_CG_ASK_JOIN_TEAM)msg);

case "MSG_CG_INVITE_JOIN_TEAM":
return sendHandler.Send((MSG_CG_INVITE_JOIN_TEAM)msg);

case "MSG_CG_ANSWER_INVITE_JOIN_TEAM":
return sendHandler.Send((MSG_CG_ANSWER_INVITE_JOIN_TEAM)msg);

case "MSG_CG_ASK_FOLLOW_CAPTAIN":
return sendHandler.Send((MSG_CG_ASK_FOLLOW_CAPTAIN)msg);

case "MSG_CG_CHANGE_TEAM_TYPE":
return sendHandler.Send((MSG_CG_CHANGE_TEAM_TYPE)msg);

case "MSG_CG_TEAM_RELIVE_TEAMMEMBER":
return sendHandler.Send((MSG_CG_TEAM_RELIVE_TEAMMEMBER)msg);

case "MSG_CG_NEED_TEAM_HELP":
return sendHandler.Send((MSG_CG_NEED_TEAM_HELP)msg);

case "MSG_CG_RESPONSE_TEAM_HELP":
return sendHandler.Send((MSG_CG_RESPONSE_TEAM_HELP)msg);

case "MSG_CG_RELIVE_HERO":
return sendHandler.Send((MSG_CG_RELIVE_HERO)msg);

case "MSG_CG_TRY_ASK_FOLLOW_CAPTAIN":
return sendHandler.Send((MSG_CG_TRY_ASK_FOLLOW_CAPTAIN)msg);

case "MSG_CG_INVITE_FRIEND_JOIN_TEAM":
return sendHandler.Send((MSG_CG_INVITE_FRIEND_JOIN_TEAM)msg);

case "MSG_CG_QUIT_TEAM_INDUNGEON":
return sendHandler.Send((MSG_CG_QUIT_TEAM_INDUNGEON)msg);

case "MSG_CG_CREATE_DUNGEON":
return sendHandler.Send((MSG_CG_CREATE_DUNGEON)msg);

case "MSG_CG_LEAVE_DUNGEON":
return sendHandler.Send((MSG_CG_LEAVE_DUNGEON)msg);

case "MSG_CG_DUNGEON_STOP_BATTLE":
return sendHandler.Send((MSG_CG_DUNGEON_STOP_BATTLE)msg);

case "MSG_CG_DUNGEON_RESULT":
return sendHandler.Send((MSG_CG_DUNGEON_RESULT)msg);

case "MSG_CG_DUNGEON_BATTLE_DATA":
return sendHandler.Send((MSG_CG_DUNGEON_BATTLE_DATA)msg);

case "MSG_CG_VERIFY_QUIT_DUNGEON":
return sendHandler.Send((MSG_CG_VERIFY_QUIT_DUNGEON)msg);

case "MSG_CG_DUNGEON_SKIP_BATTLE":
return sendHandler.Send((MSG_CG_DUNGEON_SKIP_BATTLE)msg);

case "MSG_CG_DUNGEON_SPEED_UP":
return sendHandler.Send((MSG_CG_DUNGEON_SPEED_UP)msg);

case "MSG_CG_ABSORB_SOULRING":
return sendHandler.Send((MSG_CG_ABSORB_SOULRING)msg);

case "MSG_CG_HELP_ABSORB_SOULRING":
return sendHandler.Send((MSG_CG_HELP_ABSORB_SOULRING)msg);

case "MSG_CG_GET_ABSORBINFO":
return sendHandler.Send((MSG_CG_GET_ABSORBINFO)msg);

case "MSG_CG_CANCEL_ABSORB":
return sendHandler.Send((MSG_CG_CANCEL_ABSORB)msg);

case "MSG_CG_ABSORB_FINISH":
return sendHandler.Send((MSG_CG_ABSORB_FINISH)msg);

case "MSG_CG_GET_HELP_THANKS_LIST":
return sendHandler.Send((MSG_CG_GET_HELP_THANKS_LIST)msg);

case "MSG_CG_THANK_FRIEND":
return sendHandler.Send((MSG_CG_THANK_FRIEND)msg);

case "MSG_CG_ENHANCE_SOULRING":
return sendHandler.Send((MSG_CG_ENHANCE_SOULRING)msg);

case "MSG_CG_GET_All_ABSORBINFO":
return sendHandler.Send((MSG_CG_GET_All_ABSORBINFO)msg);

case "MSG_CG_GET_FRIEND_INFO":
return sendHandler.Send((MSG_CG_GET_FRIEND_INFO)msg);

case "MSG_CG_ONEKEY_ENHANCE_SOULRING":
return sendHandler.Send((MSG_CG_ONEKEY_ENHANCE_SOULRING)msg);

case "MSG_CG_SHOW_HERO_SOULRING":
return sendHandler.Send((MSG_CG_SHOW_HERO_SOULRING)msg);

case "MSG_CG_REPLACE_BETTER_SOULRING":
return sendHandler.Send((MSG_CG_REPLACE_BETTER_SOULRING)msg);

case "MSG_CG_EQUIP_EQUIPMENT":
return sendHandler.Send((MSG_CG_EQUIP_EQUIPMENT)msg);

case "MSG_CG_UPGRADE_EQUIPMENT":
return sendHandler.Send((MSG_CG_UPGRADE_EQUIPMENT)msg);

case "MSG_CG_INJECTION_EQUIPMENT":
return sendHandler.Send((MSG_CG_INJECTION_EQUIPMENT)msg);

case "MSG_CG_EQUIP_BETTER_EQUIPMENT":
return sendHandler.Send((MSG_CG_EQUIP_BETTER_EQUIPMENT)msg);

case "MSG_CG_HERO_NATURE":
return sendHandler.Send((MSG_CG_HERO_NATURE)msg);

case "MSG_CG_GET_HERO_POWER":
return sendHandler.Send((MSG_CG_GET_HERO_POWER)msg);

case "MSG_CG_COUNTER_BUY_COUNT":
return sendHandler.Send((MSG_CG_COUNTER_BUY_COUNT)msg);

case "MSG_CG_GET_SPECIAL_COUNT":
return sendHandler.Send((MSG_CG_GET_SPECIAL_COUNT)msg);

case "MSG_CG_DELEGATION_LIST":
return sendHandler.Send((MSG_CG_DELEGATION_LIST)msg);

case "MSG_CG_DELEGATE_HEROS":
return sendHandler.Send((MSG_CG_DELEGATE_HEROS)msg);

case "MSG_CG_COMPLETE_DELEGATION":
return sendHandler.Send((MSG_CG_COMPLETE_DELEGATION)msg);

case "MSG_CG_DELEGATION_REWARDS":
return sendHandler.Send((MSG_CG_DELEGATION_REWARDS)msg);

case "MSG_CG_REFRESH_DELEGATION":
return sendHandler.Send((MSG_CG_REFRESH_DELEGATION)msg);

case "MSG_CG_BUY_DELEGATION_COUNT":
return sendHandler.Send((MSG_CG_BUY_DELEGATION_COUNT)msg);

case "MSG_CG_HUNTING_INFO":
return sendHandler.Send((MSG_CG_HUNTING_INFO)msg);

case "MSG_CG_HUNTING_SWEEP":
return sendHandler.Send((MSG_CG_HUNTING_SWEEP)msg);

case "MSG_CG_CONTINUE_HUNTING":
return sendHandler.Send((MSG_CG_CONTINUE_HUNTING)msg);

case "MSG_CG_HUNTING_ACTICITY_SWEEP":
return sendHandler.Send((MSG_CG_HUNTING_ACTICITY_SWEEP)msg);

case "MSG_CG_HUNTING_ACTICITY_UNLOCK":
return sendHandler.Send((MSG_CG_HUNTING_ACTICITY_UNLOCK)msg);

case "MSG_CG_INTERGRAL_BOSS_INFO":
return sendHandler.Send((MSG_CG_INTERGRAL_BOSS_INFO)msg);

case "MSG_CG_INTERGRAL_BOSS_KILLINFO":
return sendHandler.Send((MSG_CG_INTERGRAL_BOSS_KILLINFO)msg);

case "MSG_CG_SAVE_DEFEMSIVE":
return sendHandler.Send((MSG_CG_SAVE_DEFEMSIVE)msg);

case "MSG_CG_RESET_ARENA_FIGHT_TIME":
return sendHandler.Send((MSG_CG_RESET_ARENA_FIGHT_TIME)msg);

case "MSG_CG_GET_RANK_LEVEL_REWARD":
return sendHandler.Send((MSG_CG_GET_RANK_LEVEL_REWARD)msg);

case "MSG_CG_GET_ARENA_CHALLENGERS":
return sendHandler.Send((MSG_CG_GET_ARENA_CHALLENGERS)msg);

case "MSG_CG_SHOW_ARENA_RANK_INFO":
return sendHandler.Send((MSG_CG_SHOW_ARENA_RANK_INFO)msg);

case "MSG_CG_SHOW_ARENA_CHALLENGER":
return sendHandler.Send((MSG_CG_SHOW_ARENA_CHALLENGER)msg);

case "MSG_CG_ENTER_ARENA_MAP":
return sendHandler.Send((MSG_CG_ENTER_ARENA_MAP)msg);

case "MSG_CG_VERSUS_PLAYER":
return sendHandler.Send((MSG_CG_VERSUS_PLAYER)msg);

case "MSG_CG_SECRET_AREA_INFO":
return sendHandler.Send((MSG_CG_SECRET_AREA_INFO)msg);

case "MSG_CG_SECRET_AREA_SWEEP":
return sendHandler.Send((MSG_CG_SECRET_AREA_SWEEP)msg);

case "MSG_CG_SECRET_AREA_RANK_INFO":
return sendHandler.Send((MSG_CG_SECRET_AREA_RANK_INFO)msg);

case "MSG_CG_SECRET_AREA_CONT_FIGHT":
return sendHandler.Send((MSG_CG_SECRET_AREA_CONT_FIGHT)msg);

case "MSG_CG_GET_PASSCARD_LEVEL_REWARD":
return sendHandler.Send((MSG_CG_GET_PASSCARD_LEVEL_REWARD)msg);

case "MSG_CG_GET_PASSCARD_DAILY_REWARD":
return sendHandler.Send((MSG_CG_GET_PASSCARD_DAILY_REWARD)msg);

case "MSG_CG_GET_PASSCARD_PANEL_INFO":
return sendHandler.Send((MSG_CG_GET_PASSCARD_PANEL_INFO)msg);

case "MSG_CG_GET_PASSCARD_RECHARGED_LEVEL":
return sendHandler.Send((MSG_CG_GET_PASSCARD_RECHARGED_LEVEL)msg);

case "MSG_CG_GET_PASSCARD_RECHARGED":
return sendHandler.Send((MSG_CG_GET_PASSCARD_RECHARGED)msg);

case "MSG_CG_GET_PASSCARD_TASK_EXP":
return sendHandler.Send((MSG_CG_GET_PASSCARD_TASK_EXP)msg);

case "MSG_CG_DRAW_HERO":
return sendHandler.Send((MSG_CG_DRAW_HERO)msg);

case "MSG_CG_ACTIVATE_HERO_COMBO":
return sendHandler.Send((MSG_CG_ACTIVATE_HERO_COMBO)msg);

case "MSG_CG_CHAPTER_INFO":
return sendHandler.Send((MSG_CG_CHAPTER_INFO)msg);

case "MSG_CG_CHAPTER_REWARD":
return sendHandler.Send((MSG_CG_CHAPTER_REWARD)msg);

case "MSG_CG_CHAPTER_SWEEP":
return sendHandler.Send((MSG_CG_CHAPTER_SWEEP)msg);

case "MSG_CG_CHAPTER_BUY_POWER":
return sendHandler.Send((MSG_CG_CHAPTER_BUY_POWER)msg);

case "MSG_CG_CHAPTER_NEXT_PAGE":
return sendHandler.Send((MSG_CG_CHAPTER_NEXT_PAGE)msg);

case "MSG_CG_BENEFIT_INFO":
return sendHandler.Send((MSG_CG_BENEFIT_INFO)msg);

case "MSG_CG_BENEFIT_SWEEP":
return sendHandler.Send((MSG_CG_BENEFIT_SWEEP)msg);

case "MSG_CG_GOD_HERO_INFO":
return sendHandler.Send((MSG_CG_GOD_HERO_INFO)msg);

case "MSG_CG_GOD_PATH_BUY_POWER":
return sendHandler.Send((MSG_CG_GOD_PATH_BUY_POWER)msg);

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_START":
return sendHandler.Send((MSG_CG_GOD_PATH_SEVEN_FIGHT_START)msg);

case "MSG_CG_GOD_PATH_USE_ITEM":
return sendHandler.Send((MSG_CG_GOD_PATH_USE_ITEM)msg);

case "MSG_CG_GOD_PATH_TRAIN_BODY_BUY":
return sendHandler.Send((MSG_CG_GOD_PATH_TRAIN_BODY_BUY)msg);

case "MSG_CG_GOD_PATH_TRAIN_BODY":
return sendHandler.Send((MSG_CG_GOD_PATH_TRAIN_BODY)msg);

case "MSG_CG_GOD_FINISH_STAGE_TASK":
return sendHandler.Send((MSG_CG_GOD_FINISH_STAGE_TASK)msg);

case "MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE":
return sendHandler.Send((MSG_CG_GOD_PATH_SEVEN_FIGHT_NEXT_STAGE)msg);

case "MSG_CG_GOD_PATH_BUY_OCEAN_HEART":
return sendHandler.Send((MSG_CG_GOD_PATH_BUY_OCEAN_HEART)msg);

case "MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART":
return sendHandler.Send((MSG_CG_GOD_PATH_REPAINT_OCEAN_HEART)msg);

case "MSG_CG_GOD_PATH_OCEAN_HEART_DRAW":
return sendHandler.Send((MSG_CG_GOD_PATH_OCEAN_HEART_DRAW)msg);

case "MSG_CG_GOD_PATH_BUY_TRIDENT":
return sendHandler.Send((MSG_CG_GOD_PATH_BUY_TRIDENT)msg);

case "MSG_CG_GOD_PATH_USE_TRIDENT":
return sendHandler.Send((MSG_CG_GOD_PATH_USE_TRIDENT)msg);

case "MSG_CG_GOD_PATH_TRIDENT_RESULT":
return sendHandler.Send((MSG_CG_GOD_PATH_TRIDENT_RESULT)msg);

case "MSG_CG_GOD_PATH_PUSH_TRIDENT":
return sendHandler.Send((MSG_CG_GOD_PATH_PUSH_TRIDENT)msg);

case "MSG_CG_GOD_PATH_LIGHT_PUZZLE":
return sendHandler.Send((MSG_CG_GOD_PATH_LIGHT_PUZZLE)msg);

case "MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP":
return sendHandler.Send((MSG_CG_GOD_PATH_ACROSS_OCEAN_SWEEP)msg);

case "MSG_CG_GOD_PATH_HEIGHT_ROCK":
return sendHandler.Send((MSG_CG_GOD_PATH_HEIGHT_ROCK)msg);

case "MSG_CG_GOD_PATH_HEIGHT_USE_ITEM":
return sendHandler.Send((MSG_CG_GOD_PATH_HEIGHT_USE_ITEM)msg);

case "MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM":
return sendHandler.Send((MSG_CG_GOD_PATH_HEIGHT_BUY_ITEM)msg);

case "MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD":
return sendHandler.Send((MSG_CG_GOD_PATH_HEIGHT_BUY_REWARD)msg);

case "MSG_CG_GOD_PATH_HEIGHT_GET_REWARD":
return sendHandler.Send((MSG_CG_GOD_PATH_HEIGHT_GET_REWARD)msg);

case "MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO":
return sendHandler.Send((MSG_CG_GOD_PATH_HEIGHT_REWARD_INFO)msg);

case "MSG_CG_WELFARE_TRIGGER_STATE":
return sendHandler.Send((MSG_CG_WELFARE_TRIGGER_STATE)msg);

case "MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE":
return sendHandler.Send((MSG_CG_SAVE_CROSS_BATTLE_DEFEMSIVE)msg);

case "MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD":
return sendHandler.Send((MSG_CG_GET_CROSS_BATTLE_ACTIVE_REWARD)msg);

case "MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD":
return sendHandler.Send((MSG_CG_GET_CROSS_BATTLE_PRELIMINARY_REWARD)msg);

case "MSG_CG_ENTER_CROSS_BATTLE_MAP":
return sendHandler.Send((MSG_CG_ENTER_CROSS_BATTLE_MAP)msg);

case "MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER":
return sendHandler.Send((MSG_CG_SHOW_CROSS_BATTLE_CHALLENGER)msg);

case "MSG_CG_SHOW_CROSS_BATTLE_FINALS":
return sendHandler.Send((MSG_CG_SHOW_CROSS_BATTLE_FINALS)msg);

case "MSG_CG_SHOW_CROSS_LEADER_INFO":
return sendHandler.Send((MSG_CG_SHOW_CROSS_LEADER_INFO)msg);

case "MSG_CG_UPDATE_CROSS_QUEUE":
return sendHandler.Send((MSG_CG_UPDATE_CROSS_QUEUE)msg);

case "MSG_CG_GET_CROSS_VIDEO":
return sendHandler.Send((MSG_CG_GET_CROSS_VIDEO)msg);

case "MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD":
return sendHandler.Send((MSG_CG_GET_CROSS_BATTLE_SERVER_REWARD)msg);

case "MSG_CG_GET_GUESSING_INFO":
return sendHandler.Send((MSG_CG_GET_GUESSING_INFO)msg);

case "MSG_CG_CROSS_GUESSING_CHOOSE":
return sendHandler.Send((MSG_CG_CROSS_GUESSING_CHOOSE)msg);

case "MSG_CG_GET_WISHPOOL_UPDATE":
return sendHandler.Send((MSG_CG_GET_WISHPOOL_UPDATE)msg);

case "MSG_CG_USINIG_WISHPOOL":
return sendHandler.Send((MSG_CG_USINIG_WISHPOOL)msg);

case "MSG_CG_CAMPBUILD_GO":
return sendHandler.Send((MSG_CG_CAMPBUILD_GO)msg);

case "MSG_CG_BUY_CAMPBUILD_GO_COUNT":
return sendHandler.Send((MSG_CG_BUY_CAMPBUILD_GO_COUNT)msg);

case "MSG_CG_CAMPBUILD_RANK_LIST":
return sendHandler.Send((MSG_CG_CAMPBUILD_RANK_LIST)msg);

case "MSG_CG_OPEN_CAMPBUILD_BOX":
return sendHandler.Send((MSG_CG_OPEN_CAMPBUILD_BOX)msg);

case "MSG_CG_GET_CAMPBUILD_INFO":
return sendHandler.Send((MSG_CG_GET_CAMPBUILD_INFO)msg);

case "MSG_CG_GET_CAMPBATTLE_INFO":
return sendHandler.Send((MSG_CG_GET_CAMPBATTLE_INFO)msg);

case "MSG_CG_GET_FORT_INFO":
return sendHandler.Send((MSG_CG_GET_FORT_INFO)msg);

case "MSG_CG_GET_CAMPBATTLE_RANK_LIST":
return sendHandler.Send((MSG_CG_GET_CAMPBATTLE_RANK_LIST)msg);

case "MSG_CG_CAMP_CREATE_DUNGEON":
return sendHandler.Send((MSG_CG_CAMP_CREATE_DUNGEON)msg);

case "MSG_CG_OPEN_CAMP_BOX":
return sendHandler.Send((MSG_CG_OPEN_CAMP_BOX)msg);

case "MSG_CG_CHECK_IN_BATTLE_RANK":
return sendHandler.Send((MSG_CG_CHECK_IN_BATTLE_RANK)msg);

case "MSG_CG_USE_NATURE_ITEM":
return sendHandler.Send((MSG_CG_USE_NATURE_ITEM)msg);

case "MSG_CG_UPDATE_DEFENSIVE_QUEUE":
return sendHandler.Send((MSG_CG_UPDATE_DEFENSIVE_QUEUE)msg);

case "MSG_CG_GIVEUP_FORT":
return sendHandler.Send((MSG_CG_GIVEUP_FORT)msg);

case "MSG_CG_HOLD_FORT":
return sendHandler.Send((MSG_CG_HOLD_FORT)msg);

case "MSG_CG_GET_CAMPBATTLE_ANNOUNCE":
return sendHandler.Send((MSG_CG_GET_CAMPBATTLE_ANNOUNCE)msg);

case "MSG_CG_TOWER_INFO":
return sendHandler.Send((MSG_CG_TOWER_INFO)msg);

case "MSG_CG_TOWER_REWARD":
return sendHandler.Send((MSG_CG_TOWER_REWARD)msg);

case "MSG_CG_TOWER_EXECUTE_TASK":
return sendHandler.Send((MSG_CG_TOWER_EXECUTE_TASK)msg);

case "MSG_CG_TOWER_SELECT_BUFF":
return sendHandler.Send((MSG_CG_TOWER_SELECT_BUFF)msg);

case "MSG_CG_TOWER_BUFF":
return sendHandler.Send((MSG_CG_TOWER_BUFF)msg);

case "MSG_CG_UPDATE_TOWER_HERO_POS":
return sendHandler.Send((MSG_CG_UPDATE_TOWER_HERO_POS)msg);

case "MSG_CG_TOWER_HERO_REVIVE":
return sendHandler.Send((MSG_CG_TOWER_HERO_REVIVE)msg);

case "MSG_CG_TOWER_SHOP_ITEM":
return sendHandler.Send((MSG_CG_TOWER_SHOP_ITEM)msg);

case "MSG_CG_GET_RANK_LIST_BY_TYPE":
return sendHandler.Send((MSG_CG_GET_RANK_LIST_BY_TYPE)msg);

case "MSG_CG_RANK_REWARD_LIST":
return sendHandler.Send((MSG_CG_RANK_REWARD_LIST)msg);

case "MSG_CG_GET_RANK_REWARD":
return sendHandler.Send((MSG_CG_GET_RANK_REWARD)msg);

case "MSG_CG_TRANSFER_ENTER_MAP":
return sendHandler.Send((MSG_CG_TRANSFER_ENTER_MAP)msg);

case "MSG_CG_ONHOOK_INFO":
return sendHandler.Send((MSG_CG_ONHOOK_INFO)msg);

case "MSG_CG_ONHOOK_GET_REWARD":
return sendHandler.Send((MSG_CG_ONHOOK_GET_REWARD)msg);

case "MSG_CG_PUSHFIGURE_FINISHTASK":
return sendHandler.Send((MSG_CG_PUSHFIGURE_FINISHTASK)msg);

case "MSG_CG_OPEN_RESONANCE_GRID":
return sendHandler.Send((MSG_CG_OPEN_RESONANCE_GRID)msg);

case "MSG_CG_ADD_RESONANCE":
return sendHandler.Send((MSG_CG_ADD_RESONANCE)msg);

case "MSG_CG_SUB_RESONANCE":
return sendHandler.Send((MSG_CG_SUB_RESONANCE)msg);

case "MSG_CG_RESONANCE_LEVEL_UP":
return sendHandler.Send((MSG_CG_RESONANCE_LEVEL_UP)msg);

case "MSG_CG_GIFT_CODE_REWARD":
return sendHandler.Send((MSG_CG_GIFT_CODE_REWARD)msg);

case "MSG_CG_CHECK_CODE_UNIQUE":
return sendHandler.Send((MSG_CG_CHECK_CODE_UNIQUE)msg);

case "MSG_CG_BROTHERS_INVITE":
return sendHandler.Send((MSG_CG_BROTHERS_INVITE)msg);

case "MSG_CG_BROTHERS_RESPONSE":
return sendHandler.Send((MSG_CG_BROTHERS_RESPONSE)msg);

case "MSG_CG_BROTHERS_REMOVE":
return sendHandler.Send((MSG_CG_BROTHERS_REMOVE)msg);

case "MSG_CG_FRIEND_RESPONSE":
return sendHandler.Send((MSG_CG_FRIEND_RESPONSE)msg);

case "MSG_CG_ONEKEY_IGNORE_INVITER":
return sendHandler.Send((MSG_CG_ONEKEY_IGNORE_INVITER)msg);

case "MSG_CG_SHOVEL_GAME_REWARDS":
return sendHandler.Send((MSG_CG_SHOVEL_GAME_REWARDS)msg);

case "MSG_CG_SHOVEL_GAME_START":
return sendHandler.Send((MSG_CG_SHOVEL_GAME_START)msg);

case "MSG_CG_LIGHT_TREASURE_PUZZLE":
return sendHandler.Send((MSG_CG_LIGHT_TREASURE_PUZZLE)msg);

case "MSG_CG_TREASURE_FLY_START":
return sendHandler.Send((MSG_CG_TREASURE_FLY_START)msg);

case "MSG_CG_TREASURE_FLY_DONE":
return sendHandler.Send((MSG_CG_TREASURE_FLY_DONE)msg);

case "MSG_CG_LOOK_PUZZLE_INFO":
return sendHandler.Send((MSG_CG_LOOK_PUZZLE_INFO)msg);

case "MSG_CG_CONTRIBUTION_INFO":
return sendHandler.Send((MSG_CG_CONTRIBUTION_INFO)msg);

case "MSG_CG_GET_CONTRIBUTION_REWARD":
return sendHandler.Send((MSG_CG_GET_CONTRIBUTION_REWARD)msg);

case "MSG_CG_GET_THEMEPASS_REWARD":
return sendHandler.Send((MSG_CG_GET_THEMEPASS_REWARD)msg);

case "MSG_CG_THEMEBOSS_DUNGEON":
return sendHandler.Send((MSG_CG_THEMEBOSS_DUNGEON)msg);

case "MSG_CG_GET_THEMEBOSS_REWARD":
return sendHandler.Send((MSG_CG_GET_THEMEBOSS_REWARD)msg);


default:
return false;
}
}
public void BindMsgId()
{
Message.Gate.Protocol.GateC.GateCIdGenerator.GenerateId();
Message.Client.Protocol.CGate.CGateIdGenerator.GenerateId();
Message.Barrack.Protocol.BarrackC.BarrackCIdGenerator.GenerateId();
Message.Client.Protocol.CBarrack.CBarrackIdGenerator.GenerateId();
}

}
}


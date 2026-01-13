using Google.Protobuf;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System;
using Message.Barrack.Protocol.BarrackC;
using Message.Client.Protocol.CBarrack;
using Message.Client.Protocol.CGate;
using Message.Gate.Protocol.GateC;

namespace NetWork
{
    public class MsgPool<T>
    {
        private Stack<T> objectStack;

        public delegate T CreateAction();
        public delegate void CallbackAction(T obj);

        /// <summary>
        /// 创建对象方法
        /// </summary>
        private CreateAction createAction;

        /// <summary>
        /// 回收对象方法
        /// </summary>
        private CallbackAction OnRecycle;

        /// <summary>
        /// 销毁对象方法
        /// </summary>
        protected CallbackAction disposeAction;

        public MsgPool()
        {
            objectStack = new Stack<T>(30);
        }

        public void SetCreateAction(CreateAction action)
        {
            createAction = action;
        }

        public void SetRecycleAction(CallbackAction action)
        {
            OnRecycle = action;
        }

        public void SetDisposeAction(CallbackAction action)
        {
            disposeAction = action;
        }

        public T Get()
        {
            if (objectStack.Count == 0)
            {
                if (createAction != null)
                {
                    return createAction();
                }
                else
                {
                    return default(T);
                }
            }
            else
            {
                return objectStack.Pop();
            }
        }
        public void Recycle(T t, bool checkExist = true)
        {
            if (t == null)
            {
                return;
            }

            if(!checkExist || (checkExist && !objectStack.Contains(t)))
            {
                objectStack.Push(t);
            }

            if (OnRecycle != null)
            {
                OnRecycle(t);
            }
        }

        public void ClearPool()
        {
            if (disposeAction != null)
            {
                foreach (var obj in objectStack)
                {
                    disposeAction(obj);
                }
            }
            objectStack.Clear();
        }
    }

    public class NetMsgInStream
    {
        private static MsgPool<NetMsgInStream> Pool = new MsgPool<NetMsgInStream>();

        public static void Initialize()
        {
            Pool.SetCreateAction(() => {
                return new NetMsgInStream();
            });
            Pool.SetRecycleAction((s) => {
                s.memoryStream.SetLength(0);
                //s.codedStream.Reset();
            });
            Pool.SetDisposeAction((s) => {
                s.memoryStream.Dispose();
                s.memoryStream = null;
                s.codedStream.Dispose();
                s.codedStream = null;
            });
        }

        public static NetMsgInStream Get()
        {
            var obj = Pool.Get();
            obj.isInPool = false;
            return obj;
        }

        public static void Recycle(NetMsgInStream obj)
        {
            if (obj == null || obj.isInPool)
            {
                return;
            }
            obj.isInPool = true;
            Pool.Recycle(obj, false);
        }

        public static void ClearPool()
        {
            Pool.ClearPool();
        }

        public CodedInputStream codedStream { get; private set; }
        public MemoryStream memoryStream { get; private set; }
        private bool isInPool = false; 
        public NetMsgInStream()
        {
            isInPool = false;
            memoryStream = new MemoryStream();
            codedStream = new CodedInputStream(memoryStream, true);
        }
    }

    public class NetMsgOutStream
    {
        private static MsgPool<NetMsgOutStream> Pool = new MsgPool<NetMsgOutStream>();

        public static void Initialize()
        {
            Pool.SetCreateAction(() => {
                return new NetMsgOutStream();
            });
            Pool.SetRecycleAction((s) => {
                s.memoryStream.SetLength(0);
                s.codedStream.Reset();
            });
            Pool.SetDisposeAction((s) => {
                s.memoryStream.Dispose();
                s.memoryStream = null;
                s.codedStream.Dispose();
                s.codedStream = null;
            });
        }

        public static NetMsgOutStream Get()
        {
            var obj = Pool.Get();
            obj.isInPool = false;
            return obj;
        }

        public static void Recycle(NetMsgOutStream obj)
        {
            if (obj == null || obj.isInPool)
            {
                return;
            }
            obj.isInPool = true;
            Pool.Recycle(obj, false);
        }

        public static void ClearPool()
        {
            Pool.ClearPool();
        }

        public CodedOutputStream codedStream { get; private set; }
        public MemoryStream memoryStream { get; private set; }
        private bool isInPool = false;
        public NetMsgOutStream()
        {
            isInPool = false;
            memoryStream = new MemoryStream();
            codedStream = new CodedOutputStream(memoryStream, true);
        }
    }

    public class NetMsgMemoryStream
    {
        private static MsgPool<NetMsgMemoryStream> Pool = new MsgPool<NetMsgMemoryStream>();

        public static void Initialize()
        {
            Pool.SetCreateAction(() => {
                return new NetMsgMemoryStream();
            });
            Pool.SetRecycleAction((s) => {
                s.memoryStream.SetLength(0);
            });
            Pool.SetDisposeAction((s) => {
                s.memoryStream.Dispose();
                s.memoryStream = null;
            });
        }

        public static void ClearPool()
        {
            Pool.ClearPool();
        }

        public static NetMsgMemoryStream Get()
        {
            return Pool.Get();
        }

        public static void Recycle(NetMsgMemoryStream obj)
        {
            Pool.Recycle(obj);
        }

        public MemoryStream memoryStream { get; private set; }
        public NetMsgMemoryStream()
        {
            memoryStream = new MemoryStream();
        }

        public void Dispose()
        {
            memoryStream.Dispose();
            memoryStream = null;
        }
    }

    #region byte buffer对象池
    public class ByteBuffer
    {
        public byte[] buffer = null;
        public bool isInPool = false;

        public int Length
        {
            get;
            private set;
        }

        public ByteBuffer()
        {
            buffer = new byte[NET.MAX_BUFFER_SIZE];
            Length = 0;
            isInPool = false;
        }

        public void SetData(byte[] buf, int len)
        {
            if(buf == null)
            {
                len = 0;
            }
            else
            {
                Buffer.BlockCopy(buf, 0, buffer, 0, len);
                Length = len;
            }
            isInPool = false;
        }

        public byte[] GetByteArr()
        {
            return buffer;
        }

        public void Clear()
        {
            Array.Clear(buffer, 0, Length);
            Length = 0;
            isInPool = false;
        }
    }

    public class ByteBufferPool
    {
        private static Stack<ByteBuffer> objectStack = new Stack<ByteBuffer>();
        public static ByteBuffer Get(byte[] data, int len)
        {
            if (objectStack.Count == 0)
            {
                ByteBuffer buffer = new ByteBuffer();
                buffer.SetData(data, len);
                return buffer;
            }
            else
            {
                ByteBuffer buffer = objectStack.Pop();
                buffer.SetData(data, len);
                buffer.isInPool = false;
                return buffer;
            }
        }

        public static void Recycle(ByteBuffer buffer)
        {
            if (buffer == null || buffer.isInPool)
            {
                return;
            }
            buffer.Clear();
            buffer.isInPool = true;
            objectStack.Push(buffer);
        }
    }

    #endregion

    public class NetMsgObjectPool<T> : IObjectPool<T> where T : IMessage<T>
    {
        MsgPool<T> pool = new MsgPool<T>();

        private MsgPool<T>.CallbackAction mOnRecycle;
        public MsgPool<T>.CallbackAction OnRecycle
        {
            set
            {
                mOnRecycle = value;
                pool.SetRecycleAction(value);
                pool.SetDisposeAction(value);
            }
            get { return mOnRecycle; }
        }

        public NetMsgObjectPool()
        {
            pool = new MsgPool<T>();
            pool.SetCreateAction(() => {
                return (T)Activator.CreateInstance(typeof(T));
            });
            pool.SetRecycleAction(OnRecycle);
            pool.SetDisposeAction(OnRecycle);

            MessageParser<T>.pool = this;
        }

        public T Get()
        {
            return pool.Get();
        }

        public void Recycle(T t)
        {
            pool.Recycle(t);
        }
    }

    class NetMsgPoolManager
    {
        public static NetMsgObjectPool<MSG_CB_USER_LOGIN> LoginMsgPool = null;
        public static NetMsgObjectPool<MSG_CG_CHARACTER_MOVE> REQ_MoveMsgPool = null;
        public static NetMsgObjectPool<MSG_CG_MAP_LOADING_DONE> REQ_MapLoadingDonePool = null;

        // 回流
        public static NetMsgObjectPool<MSG_GC_BROADCAST_LIST> RES_BroadcastListPool = null;
        public static NetMsgObjectPool<MSG_GC_BROADCAST_INFO> RES_BroadcastInfoPool = null;
        public static NetMsgObjectPool<MSG_ZGC_SKILL_START> RES_SkillStartPool = null;
        public static NetMsgObjectPool<MSG_ZGC_SKILL_EFF> RES_SkillEffectPool = null;
        public static NetMsgObjectPool<MSG_ZGC_DAMAGE> RES_DamagePool = null;
        public static NetMsgObjectPool<MSG_ZGC_CHARACTER_HP> RES_CharacterHpPool = null;
        public static NetMsgObjectPool<MSG_ZGC_SKILL_ENERGY_LIST> RES_SkillEnergyListPool = null;
        public static NetMsgObjectPool<MSG_ZGC_SKILL_ENERGY> RES_SkillEnergyPool = null;
        public static NetMsgObjectPool<MSG_ZGC_SKILL_ALARM> RES_SkillAlarmPool = null;
        public static NetMsgObjectPool<MSG_ZGC_ADD_BUFF> RES_AddBuffPool = null;
        public static NetMsgObjectPool<MSG_ZGC_REMOVE_BUFF> RES_RemoveBuffPool = null;
        public static NetMsgObjectPool<MSG_ZGC_BUFF_SPEC_END> RES_BuffSpecBuffEndPool = null;
        public static NetMsgObjectPool<MSG_ZGC_UPDATE_BASIC_NATURE> RES_UpdateBasicNaturePool = null; 
        public static NetMsgObjectPool<MSG_ZGC_ADD_NORMAL_SKILL_ENERGY> RES_AddNormalSkillPool = null;
        public static NetMsgObjectPool<MSG_ZGC_SKILL_ENERGY_INFO> RES_SkillEnergyInfoPool = null;
        public static NetMsgObjectPool<MSG_ZGC_MARK> RES_MarkPool = null;
        public static NetMsgObjectPool<MSG_ZGC_CAST_SKILL> RES_CastSkillPool = null;
        public static NetMsgObjectPool<MSG_ZGC_REALBODY_TIME> RES_RealBodyTimePool = null;
        public static NetMsgObjectPool<MSG_ZGC_MONSTER_GENERATED_WALK> RES_MonsterGeneratedWalkPool = null; 
        public static NetMsgObjectPool<MSG_ZGC_DUNGEON_EQUIPED_HERO> RES_DungeonEquipedHeroPool = null;
        public static NetMsgObjectPool<MSG_ZGC_EQUIP_HERO_INFO> RES_EquipedHeroInfoPool = null;
        public static NetMsgObjectPool<MSG_ZGC_EQUIP_HERO_SOULRING> RES_EquipedHeroSoulRingPool = null; 
        public static void Initialize()
        {
            LoginMsgPool = new NetMsgObjectPool<MSG_CB_USER_LOGIN>();
            LoginMsgPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            REQ_MoveMsgPool = new NetMsgObjectPool<MSG_CG_CHARACTER_MOVE>();
            REQ_MoveMsgPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            REQ_MapLoadingDonePool = new NetMsgObjectPool<MSG_CG_MAP_LOADING_DONE>();
            REQ_MapLoadingDonePool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };


            // 回流

            // BROADCAST_INFO 如果增加字段，需要在OnRecycle中同步增加，否则会导致对象数据错乱
            RES_BroadcastInfoPool = new NetMsgObjectPool<MSG_GC_BROADCAST_INFO>();
            RES_BroadcastInfoPool.OnRecycle = (obj) =>
            {
                obj.Clear();
                obj.CharSimpleInfo = null;
                obj.CharLeave = null;
                obj.MonsterInfo = null;
                obj.MonsterLeave = null;
                obj.HeroLeave = null;
                obj.HeroSimpleInfo = null;
                obj.PetLeave = null;
                obj.Move = null;
                obj.Stop = null;
                obj.SkillStart = null;
                obj.SkillEff = null;
                obj.Hp = null;
                obj.AddBuff = null;
                obj.RemoveBuff = null;
                obj.UpdateNature = null;
                obj.ReviveInfo = null;
            };

            RES_BroadcastListPool = new NetMsgObjectPool<MSG_GC_BROADCAST_LIST>();
            RES_BroadcastListPool.OnRecycle = (obj) =>
            {
                if (obj.List != null)
                {
                    foreach (var item in obj.List)
                    {
                        RES_BroadcastInfoPool.Recycle(item);
                    }
                    obj.List.Clear();
                }

                obj.Clear();
            };

            RES_SkillStartPool = new NetMsgObjectPool<MSG_ZGC_SKILL_START>();
            RES_SkillStartPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_SkillEffectPool = new NetMsgObjectPool<MSG_ZGC_SKILL_EFF>();
            RES_SkillEffectPool.OnRecycle = (obj) =>
            {
                foreach (var item in obj.DamageList)
                {
                    RES_DamagePool.Recycle(item);
                }
                obj.DamageList.Clear();

                obj.Clear();
            };

            RES_DamagePool = new NetMsgObjectPool<MSG_ZGC_DAMAGE>();
            RES_DamagePool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_CharacterHpPool = new NetMsgObjectPool<MSG_ZGC_CHARACTER_HP>();
            RES_CharacterHpPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_SkillEnergyListPool = new NetMsgObjectPool<MSG_ZGC_SKILL_ENERGY_LIST>();
            RES_SkillEnergyListPool.OnRecycle = (obj) =>
            {
                foreach (var item in obj.List)
                {
                    RES_SkillEnergyPool.Recycle(item);
                }
                obj.List.Clear();
                obj.Clear();
            };

            RES_SkillEnergyPool = new NetMsgObjectPool<MSG_ZGC_SKILL_ENERGY>();
            RES_SkillEnergyPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_SkillAlarmPool = new NetMsgObjectPool<MSG_ZGC_SKILL_ALARM>();
            RES_SkillAlarmPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_AddBuffPool = new NetMsgObjectPool<MSG_ZGC_ADD_BUFF>();
            RES_AddBuffPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_RemoveBuffPool = new NetMsgObjectPool<MSG_ZGC_REMOVE_BUFF>();
            RES_RemoveBuffPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_BuffSpecBuffEndPool = new NetMsgObjectPool<MSG_ZGC_BUFF_SPEC_END>();
            RES_BuffSpecBuffEndPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_UpdateBasicNaturePool = new NetMsgObjectPool<MSG_ZGC_UPDATE_BASIC_NATURE>();
            RES_UpdateBasicNaturePool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_AddNormalSkillPool = new NetMsgObjectPool<MSG_ZGC_ADD_NORMAL_SKILL_ENERGY>();
            RES_AddNormalSkillPool.OnRecycle = (obj) =>
            {
                foreach (var item in obj.EnergyInfo)
                {
                    RES_SkillEnergyInfoPool.Recycle(item);
                }
                obj.EnergyInfo.Clear();
                obj.Clear();
            };

            RES_SkillEnergyInfoPool = new NetMsgObjectPool<MSG_ZGC_SKILL_ENERGY_INFO>();
            RES_SkillEnergyInfoPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_MarkPool = new NetMsgObjectPool<MSG_ZGC_MARK>();
            RES_MarkPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_CastSkillPool = new NetMsgObjectPool<MSG_ZGC_CAST_SKILL>();
            RES_CastSkillPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_RealBodyTimePool = new NetMsgObjectPool<MSG_ZGC_REALBODY_TIME>();
            RES_RealBodyTimePool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_MonsterGeneratedWalkPool = new NetMsgObjectPool<MSG_ZGC_MONSTER_GENERATED_WALK>();
            RES_MonsterGeneratedWalkPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };

            RES_DungeonEquipedHeroPool = new NetMsgObjectPool<MSG_ZGC_DUNGEON_EQUIPED_HERO>();
            RES_DungeonEquipedHeroPool.OnRecycle = (obj) =>
            {
                foreach (var item in obj.HeroNature)
                {
                    RES_EquipedHeroInfoPool.Recycle(item);
                }
                obj.HeroNature.Clear();
                obj.Clear();
            };

            RES_EquipedHeroInfoPool = new NetMsgObjectPool<MSG_ZGC_EQUIP_HERO_INFO>();
            RES_EquipedHeroInfoPool.OnRecycle = (obj) =>
            {
                foreach (var item in obj.SoulRings)
                {
                    RES_EquipedHeroSoulRingPool.Recycle(item);
                }
                obj.SoulRings.Clear();
                obj.Clear();
            };

            RES_EquipedHeroSoulRingPool = new NetMsgObjectPool<MSG_ZGC_EQUIP_HERO_SOULRING>();
            RES_EquipedHeroSoulRingPool.OnRecycle = (obj) =>
            {
                obj.Clear();
            };
        }
    }
}

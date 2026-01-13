using System;

namespace SocketShared
{
	public class ReceiveUserToken
	{
		public object callbackObject;

		public readonly Int32 permanentReceiveMessageOffset;

        public Int32 buffer_base_offset;        // NOTE : 缓冲池中的基础位移
        public Int32 buffer_offset;             // NOTE : 缓冲池中当前缓冲区偏移
        public Int32 left_received_length = 0;  // NOTE : 未处理的缓冲区长度
        
		public ReceiveUserToken(Int32 offset)
		{
            buffer_base_offset = offset;
			buffer_offset = offset;
			permanentReceiveMessageOffset = buffer_offset;
		}

		public void Reset()
		{
            left_received_length = 0;
            buffer_offset = buffer_base_offset;
		}
	}
}
using System;

namespace SocketShared
{
	public class SendUserToken
	{
		public readonly Int32 bufferOffsetSend;
		public Int32 sendBytesRemaining;
		public byte[] dataToSend;
		public Int32 bytesSentAlready;

		public SendUserToken(Int32 offset)
		{
			bufferOffsetSend = offset;
		}
	}
}
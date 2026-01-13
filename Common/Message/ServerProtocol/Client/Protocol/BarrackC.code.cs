using System;
namespace Message.Server.Barrack.Protocol.BarrackC {

	public partial class MSG_BC_HEARTBEAT {}
	public partial class MSG_BC_USER_LOGIN {}
	public class Api {
		static public void GenerateId() {
			Engine.Foundation.Id<Message.Server.Barrack.Protocol.BarrackC.MSG_BC_HEARTBEAT>.Value = 0x7100001;
			Engine.Foundation.Id<Message.Server.Barrack.Protocol.BarrackC.MSG_BC_USER_LOGIN>.Value = 0x7100002;
		}
	}

}
namespace Server.Barrack.Protocol.BarrackC {
	partial class Provider {
		static public void GenerateId() {
			Engine.Foundation.Id<Server.Barrack.Protocol.BarrackC.Provider>.Value = 0x7100000;
		}
	}
}

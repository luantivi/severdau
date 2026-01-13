using System;
namespace Message.Server.Gate.Protocol.Client {

	public class Api {
		static public void GenerateId() {
		}
	}

}
namespace Server.Gate.Protocol.Client {
	partial class Provider {
		static public void GenerateId() {
			Engine.Foundation.Id<Server.Gate.Protocol.Client.Provider>.Value = 0x00300000;
		}
	}
}

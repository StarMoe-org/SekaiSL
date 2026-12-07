using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPresentReceiveResponse
	{
		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("receivedUserPresents")]
		public global::System.Collections.Generic.List<global::Sekai.UserPresentData> receivedUserPresents;
	}
}

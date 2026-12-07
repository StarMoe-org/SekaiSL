using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPlayerFrameChangeAttachedRequest
	{
		[global::MessagePack.KeyAttribute("userPlayerFrameAttaches")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserPlayerFrameAttach> userPlayerFrameAttaches;
	}
}

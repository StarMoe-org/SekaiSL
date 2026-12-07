using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserLiveCharacterArchiveVoice
	{
		[global::MessagePack.KeyAttribute("characterArchiveVoiceGroupIds")]
		public global::System.Collections.Generic.List<int> characterArchiveVoiceGroupIds;
	}
}

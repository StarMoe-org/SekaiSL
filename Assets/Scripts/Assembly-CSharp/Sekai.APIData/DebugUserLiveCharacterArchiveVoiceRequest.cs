using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserLiveCharacterArchiveVoiceRequest
	{
		[global::MessagePack.KeyAttribute("operationType")]
		public string operationType;

		[global::MessagePack.KeyAttribute("ingameCutinCharacterId")]
		public int ingameCutinCharacterId;

		[global::MessagePack.KeyAttribute("gameCharacterUnitIds")]
		public global::System.Collections.Generic.List<int> gameCharacterUnitIds;
	}
}

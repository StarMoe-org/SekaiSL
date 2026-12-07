using System.Collections.Generic;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugReleaseLiveCharacterArchiveVoiceRequest
	{
		public enum ReleaseType
		{
			by_ingame_cutin_character_id,
			by_character_pair,
			all
		}

		[global::MessagePack.KeyAttribute("operationType")]
		public string OperationType;

		[global::MessagePack.KeyAttribute("ingameCutinCharacterId")]
		public int IngameCutinCharacterId;

		[global::MessagePack.KeyAttribute("gameCharacterUnitIds")]
		public global::System.Collections.Generic.List<int> GameCharacterUnitIds;
	}
}

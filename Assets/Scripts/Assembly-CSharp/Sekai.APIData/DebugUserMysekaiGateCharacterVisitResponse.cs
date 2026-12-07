using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiGateCharacterVisitResponse
	{
		[global::MessagePack.KeyAttribute("userMysekaiGate")]
		public UserMysekaiGate userMysekaiGate;

		[global::MessagePack.KeyAttribute("userMysekaiGateCharacters")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiGateCharacter> userMysekaiGateCharacters;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkWithReadHistories")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiCharacterTalkWithReadHistory> mysekaiCharacterTalkWithReadHistories;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public global::Sekai.SuiteUser updatedResources;
	}
}

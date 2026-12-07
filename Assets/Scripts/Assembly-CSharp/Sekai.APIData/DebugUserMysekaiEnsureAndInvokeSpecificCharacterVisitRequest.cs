using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class DebugUserMysekaiEnsureAndInvokeSpecificCharacterVisitRequest
	{
		[global::MessagePack.KeyAttribute("gameCharacterUnitIds")]
		public global::System.Collections.Generic.List<int> gameCharacterUnitIds;
	}
}

using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class GachaCharacterRepeatedBonusObtain
	{
		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("obtainedResources")]
		public global::System.Collections.Generic.List<global::Sekai.UserResource> obtainedResources;
	}
}

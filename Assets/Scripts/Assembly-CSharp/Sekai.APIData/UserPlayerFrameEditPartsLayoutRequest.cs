using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserPlayerFrameEditPartsLayoutRequest
	{
		[global::MessagePack.KeyAttribute("partsLayout")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> partsLayout;
	}
}

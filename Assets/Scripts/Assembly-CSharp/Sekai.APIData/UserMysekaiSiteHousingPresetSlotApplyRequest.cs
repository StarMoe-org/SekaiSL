using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingPresetSlotApplyRequest
	{
		[global::MessagePack.KeyAttribute("layouts")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest> layouts;
	}
}

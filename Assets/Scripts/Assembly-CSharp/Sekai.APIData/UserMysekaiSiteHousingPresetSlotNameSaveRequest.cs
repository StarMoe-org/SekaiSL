using System.Collections.Generic;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingPresetSlotNameSaveRequest
	{
		[global::MessagePack.KeyAttribute("userMysekaiSiteHousingPresetSlotNames")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest> userMysekaiSiteHousingPresetSlotNames;
	}
}

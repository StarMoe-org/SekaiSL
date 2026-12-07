using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingPresetSlotNameRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteHousingPresetGroupId")]
		public int mysekaiSiteHousingPresetGroupId;

		[global::MessagePack.KeyAttribute("slotNo")]
		public int slotNo;

		[global::MessagePack.KeyAttribute("name")]
		public string name;
	}
}

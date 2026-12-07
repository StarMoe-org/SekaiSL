using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHousingPresetSaveRequest
	{
		[global::MessagePack.KeyAttribute("mysekaiSiteId")]
		public int mysekaiSiteId;

		[global::MessagePack.KeyAttribute("thumbnail")]
		public string thumbnail;
	}
}

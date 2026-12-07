using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaTicket
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("gachaDisplayType")]
		public string gachaDisplayType;

		[global::MessagePack.IgnoreMemberAttribute]
		public DisplayType GachaDisplayType => global::CP.TextUtility.StringToEnum(gachaDisplayType, DisplayType.always);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsAllowedConsumedInsteadOfFreeCrystal => id == 1;
	}
}

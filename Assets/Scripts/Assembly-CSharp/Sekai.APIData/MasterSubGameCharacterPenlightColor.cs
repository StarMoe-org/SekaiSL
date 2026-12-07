using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSubGameCharacterPenlightColor
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("penlightColorDisplayPositionType")]
		public string penlightColorDisplayPositionType;

		[global::MessagePack.KeyAttribute("penlightColorDisplayPositionTypeId")]
		public int penlightColorDisplayPositionTypeId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("uiColorCode")]
		public string uiColorCode;

		[global::MessagePack.KeyAttribute("penlightColorCode")]
		public string penlightColorCode;

		[global::MessagePack.KeyAttribute("character2dId")]
		public int character2dId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;
	}
}

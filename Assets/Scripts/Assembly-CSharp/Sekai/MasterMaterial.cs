using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMaterial
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("flavorText")]
		public string flavorText;

		[global::MessagePack.KeyAttribute("flavorText2")]
		public string flavorText2;

		[global::MessagePack.KeyAttribute("changeFlavorTextAt")]
		public long changeFlavorTextAt;

		[global::MessagePack.KeyAttribute("canUse")]
		public bool canUse;

		[global::MessagePack.KeyAttribute("materialType")]
		public string materialType;

		[global::MessagePack.KeyAttribute("expiredAt")]
		public long? expiredAt;

		[global::MessagePack.IgnoreMemberAttribute]
		public MaterialType MaterialType => global::CP.TextUtility.StringToEnum(materialType, MaterialType.common);
	}
}

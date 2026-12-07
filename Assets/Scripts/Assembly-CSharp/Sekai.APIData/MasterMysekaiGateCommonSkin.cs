using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGateCommonSkin : IMasterMysekaiGateSkin
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.IgnoreMemberAttribute]
		public int Id => id;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UnitType Unit => global::Sekai.UnitType.any;

		[global::MessagePack.IgnoreMemberAttribute]
		public string Name => name.ToString();

		[global::MessagePack.IgnoreMemberAttribute]
		public string AssetBundleName => assetbundleName;
	}
}

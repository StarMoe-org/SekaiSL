using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterUnitAsset
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("logoAssetbundleName")]
		public string logoAssetbundleName;

		[global::MessagePack.KeyAttribute("iconAssetbundleName")]
		public string iconAssetbundleName;
	}
}

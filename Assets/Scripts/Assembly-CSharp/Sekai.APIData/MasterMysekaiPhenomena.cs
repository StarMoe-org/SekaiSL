using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiPhenomena : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const int DEFAULT_PHENOMENA_ID = 1;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaBrightnessType")]
		public string mysekaiPhenomenaBrightnessType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("englishName")]
		public string englishName;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaTimePeriodType")]
		public string mysekaiPhenomenaTimePeriodType;

		[global::MessagePack.KeyAttribute("mysekaiPhenomenaBackgroundColorId")]
		public int mysekaiPhenomenaBackgroundColorId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("rampTextureAssetbundleName")]
		public string rampTextureAssetbundleName;

		[global::MessagePack.KeyAttribute("iconAssetbundleName")]
		public string iconAssetbundleName;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}

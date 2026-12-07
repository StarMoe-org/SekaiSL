using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiSite : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const int DEFAULT_SITE_ID = 1;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiSiteType")]
		public string mysekaiSiteType;

		[global::MessagePack.KeyAttribute("mysekaiSiteCategory")]
		public string mysekaiSiteCategory;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("positionX")]
		public int positionX;

		[global::MessagePack.KeyAttribute("positionY")]
		public int positionY;

		[global::MessagePack.KeyAttribute("positionZ")]
		public int positionZ;

		[global::MessagePack.KeyAttribute("isBase")]
		public bool isBase;

		[global::MessagePack.KeyAttribute("isEnabledForMulti")]
		public bool isEnabledForMulti;

		[global::MessagePack.KeyAttribute("presetGroupId")]
		public int presetGroupId;

		[global::MessagePack.IgnoreMemberAttribute]
		public int SiteId => id;

		

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
			
		}
	}
}

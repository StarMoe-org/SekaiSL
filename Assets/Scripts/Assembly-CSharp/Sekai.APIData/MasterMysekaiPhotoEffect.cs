using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiPhotoEffect : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiPhotoEffectType")]
		public string mysekaiPhotoEffectType;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}

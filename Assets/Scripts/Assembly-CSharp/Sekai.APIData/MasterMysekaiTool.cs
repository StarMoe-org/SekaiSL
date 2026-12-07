using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiTool : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("mysekaiToolType")]
		public string mysekaiToolType;

		[global::MessagePack.KeyAttribute("toolLevel")]
		public int toolLevel;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("spriteName")]
		public string spriteName;

		[global::MessagePack.KeyAttribute("attackPower")]
		public int attackPower;

		[global::MessagePack.KeyAttribute("maxDurability")]
		public int maxDurability;

		[global::MessagePack.KeyAttribute("coolTimeMicroSeconds")]
		public float coolTimeMicroSeconds;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}

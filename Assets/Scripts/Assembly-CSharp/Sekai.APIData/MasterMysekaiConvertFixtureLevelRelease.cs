using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiConvertFixtureLevelRelease : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiConvertFixtureLevel")]
		public int mysekaiConvertFixtureLevel;

		[global::MessagePack.KeyAttribute("mysekaiConvertFixtureLevelReleaseType")]
		public string mysekaiConvertFixtureLevelReleaseType;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}

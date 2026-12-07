using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiNormalMission : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionSheetId")]
		public int mysekaiNormalMissionSheetId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionType")]
		public string mysekaiNormalMissionType;

		[global::MessagePack.KeyAttribute("mysekaiNormalMissionCategory")]
		public string mysekaiNormalMissionCategory;

		[global::MessagePack.KeyAttribute("requirement1")]
		public int requirement1;

		[global::MessagePack.KeyAttribute("requirement2")]
		public int requirement2;

		[global::MessagePack.KeyAttribute("conditionValue1")]
		public int conditionValue1;

		[global::MessagePack.KeyAttribute("conditionValue2")]
		public int conditionValue2;

		

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
			
		}
	}
}

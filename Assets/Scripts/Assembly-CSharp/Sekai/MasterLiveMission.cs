using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterLiveMission : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("liveMissionPeriodId")]
		public int liveMissionPeriodId;

		[global::MessagePack.KeyAttribute("liveMissionType")]
		public string liveMissionType;

		[global::MessagePack.KeyAttribute("requirement")]
		public int requirement;

		[global::MessagePack.KeyAttribute("rewards")]
		public MasterMissionReward[] rewards;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = liveMissionType;
			liveMissionType = ((text == null) ? null : string.Intern(text));
		}
	}
}

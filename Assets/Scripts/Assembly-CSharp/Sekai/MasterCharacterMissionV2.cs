using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacterMissionV2 : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("characterMissionType")]
		public string characterMissionType;

		[global::MessagePack.KeyAttribute("parameterGroupId")]
		public int parameterGroupId;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("isAchievementMission")]
		public bool isAchievementMission;

		[global::MessagePack.KeyAttribute("progressSentence")]
		public string progressSentence;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsExMission { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			string text = this.characterMissionType;
			this.characterMissionType = ((text != null) ? string.Intern(text) : null);
			
			string missionType = this.characterMissionType;
			
			
		}
	}
}

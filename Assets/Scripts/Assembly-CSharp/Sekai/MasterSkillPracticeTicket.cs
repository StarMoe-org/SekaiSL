using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSkillPracticeTicket : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("exp")]
		public int exp;

		[global::MessagePack.KeyAttribute("flavorText")]
		public string flavorText;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		

		public void SetPracticeCostTargetType()
		{
			
		}

		public void OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
		}
	}
}

using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCharacterProfile
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("birthday")]
		public string birthday;

		[global::MessagePack.KeyAttribute("height")]
		public string height;

		[global::MessagePack.KeyAttribute("school")]
		public string school;

		[global::MessagePack.KeyAttribute("schoolYear")]
		public string schoolYear;

		[global::MessagePack.KeyAttribute("hobby")]
		public string hobby;

		[global::MessagePack.KeyAttribute("specialSkill")]
		public string specialSkill;

		[global::MessagePack.KeyAttribute("favoriteFood")]
		public string favoriteFood;

		[global::MessagePack.KeyAttribute("hatedFood")]
		public string hatedFood;

		[global::MessagePack.KeyAttribute("weak")]
		public string weak;

		[global::MessagePack.KeyAttribute("introduction")]
		public string introduction;

		[global::MessagePack.KeyAttribute("scenarioId")]
		public string scenarioId;

		[global::MessagePack.KeyAttribute("characterVoice")]
		public string characterVoice;
	}
}

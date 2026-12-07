using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterIngameCutinCharacters : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("priority")]
		public int priority;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId1")]
		public int gameCharacterUnitId1;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId2")]
		public int gameCharacterUnitId2;

		[global::MessagePack.KeyAttribute("assetbundleName1")]
		public string assetbundleName1;

		[global::MessagePack.KeyAttribute("assetbundleName2")]
		public string assetbundleName2;

		[global::MessagePack.KeyAttribute("ingameCutinCharacterType")]
		public string ingameCutinCharacterType = string.Empty;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("isLotteryTarget")]
		public bool isLotteryTarget;

		[global::MessagePack.KeyAttribute("firstCharacterArchiveVoiceId")]
		public int firstCharacterArchiveVoiceId;

		[global::MessagePack.KeyAttribute("secondCharacterArchiveVoiceId")]
		public int secondCharacterArchiveVoiceId;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = ingameCutinCharacterType;
			ingameCutinCharacterType = ((text == null) ? null : string.Intern(text));
		}
	}
}

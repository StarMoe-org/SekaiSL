using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicVocalCharacter : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicVocalId")]
		public int musicVocalId;

		[global::MessagePack.KeyAttribute("characterType")]
		public string characterType;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.IgnoreMemberAttribute]
		public CharacterType CharacterType => global::CP.TextUtility.StringToEnum(characterType, CharacterType.game_character);

		public UnitType GetUnitType()
		{
			if (CharacterType != CharacterType.game_character)
			{
				return UnitType.none;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(characterId)?.UnitType ?? UnitType.none;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = characterType;
			characterType = ((text == null) ? null : string.Intern(text));
		}
	}
}

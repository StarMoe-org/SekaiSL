using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterMusicVocalCharacterModel
	{
		internal MasterMusicVocalCharacter _masterMusicVocalCharacter;

		public int Id => _masterMusicVocalCharacter.id;

		public int MusicId => _masterMusicVocalCharacter.musicId;

		public int MusicVocalId => _masterMusicVocalCharacter.musicVocalId;

		public CharacterType CharacterType { get; }

		public int CharacterId => _masterMusicVocalCharacter.characterId;

		public int Seq => _masterMusicVocalCharacter.seq;

		public UnitType GetUnitType()
		{
			if (CharacterType != CharacterType.game_character)
			{
				return UnitType.none;
			}
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(_masterMusicVocalCharacter.characterId)?.UnitType ?? UnitType.none;
		}

		public MasterMusicVocalCharacterModel(MasterMusicVocalCharacter masterMusicVocalCharacter)
		{
			if (masterMusicVocalCharacter != null)
			{
				_masterMusicVocalCharacter = masterMusicVocalCharacter;
				CharacterType characterType;
				if (global::System.Enum.TryParse<CharacterType>(_masterMusicVocalCharacter.characterType, out var result))
				{
					characterType = result;
				}
				else
				{
					global::UnityEngine.Debug.LogError("invalid character type: " + _masterMusicVocalCharacter.characterType);
					characterType = CharacterType.game_character;
				}
				CharacterType = characterType;
			}
			else
			{
				global::UnityEngine.Debug.LogError("masterMusicVocIlCharacter is null");
			}
		}
	}
}

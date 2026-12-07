using System;
using CP;
using UnityEngine.U2D;

namespace Sekai
{
	public sealed class SDGameCharacterIconConfiguration : IUIPartsCharacterIconConfiguration
	{
		public enum IconType
		{
			IconOnly,
			WithFrame
		}

		private const string IconNamePrefix = "chr_sp_";

		private readonly IconType _iconType;

		private readonly int _gameCharacterId;

		private readonly string _iconSpriteName;

		private readonly UIPartsCharacterIcon.Size _iconSize;

		int IUIPartsCharacterIconConfiguration.Character2DId => _gameCharacterId;

		string IUIPartsCharacterIconConfiguration.IconSpriteName => _iconSpriteName;

		UIPartsCharacterIcon.Size IUIPartsCharacterIconConfiguration.IconSize => _iconSize;

		bool IUIPartsCharacterIconConfiguration.UseAssetBundle => false;

		global::UnityEngine.U2D.SpriteAtlas IUIPartsCharacterIconConfiguration.CharacterIconAtlas => null;

		public SDGameCharacterIconConfiguration(Character2DModel character2DModel, UIPartsCharacterIcon.Size iconSize, IconType iconType)
		{
			int characterId = character2DModel.CharacterId;
			_iconType = iconType;
			_gameCharacterId = characterId;
			_iconSize = iconSize;
			string iconSpriteName;
			switch (character2DModel.CharacterType)
			{
			default:
				return;
			case Character2DModel.Character2DType.game_character:
				iconSpriteName = GetGameCharacterIconName(gameCharacter: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(_gameCharacterId), unitType: character2DModel.Unit);
				break;
			case Character2DModel.Character2DType.sub_game_character:
				iconSpriteName = GetSubGameCharacterIconName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSubGameCharacter(_gameCharacterId));
				break;
			}
			_iconSpriteName = iconSpriteName;
		}

		private string GetGameCharacterIconName(UnitType unitType, MasterGameCharacter gameCharacter)
		{
			string iconNamePrefix = GetIconNamePrefix();
			if ((uint)(gameCharacter.SupportUnitType + -1) > 1u)
			{
				int gameCharacterId = _gameCharacterId;
				if (gameCharacterId != 0)
				{
					return iconNamePrefix + gameCharacterId;
				}
				return "chr_ts_empty";
			}
			return iconNamePrefix + GetGameCharacterVirtualSingerIconName(unitType);
		}

		private string GetSubGameCharacterIconName(MasterSubGameCharacter subGameCharacter)
		{
			return GetIconNamePrefix() + "sub_" + subGameCharacter.id;
		}

		private string GetIconNamePrefix()
		{
			return _iconType switch
			{
				IconType.WithFrame => "chr_sp_80_", 
				IconType.IconOnly => "chr_sp_", 
				_ => throw new global::System.ArgumentOutOfRangeException(), 
			};
		}

		private string GetGameCharacterVirtualSingerIconName(UnitType unitType)
		{
			if ((uint)(unitType + -1) <= 5u)
			{
				object arg;
				string format;
				switch (unitType + -1)
				{
				case UnitType.light_sound:
					arg = _gameCharacterId;
					format = "{0}_6";
					break;
				case UnitType.street:
					arg = _gameCharacterId;
					format = "{0}_2";
					break;
				case UnitType.idol:
					arg = _gameCharacterId;
					format = "{0}_4";
					break;
				case UnitType.theme_park:
					arg = _gameCharacterId;
					format = "{0}_3";
					break;
				case UnitType.piapro:
					arg = _gameCharacterId;
					format = "{0}_5";
					break;
				default:
					arg = _gameCharacterId;
					format = "{0}_1";
					break;
				}
				return string.Format(format, arg);
			}
			return "";
		}
	}
}

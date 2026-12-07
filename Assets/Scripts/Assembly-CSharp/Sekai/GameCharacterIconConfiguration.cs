using System.Collections.Generic;
using CP;
using UnityEngine.U2D;

namespace Sekai
{
	public sealed class GameCharacterIconConfiguration : IUIPartsCharacterIconConfiguration
	{
		private static readonly global::System.Collections.Generic.Dictionary<global::Sekai.AreaTimeType, string> _characterGradeDictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.AreaTimeType, string>
		{
			{
				AreaTimeType.Memory,
				"g1"
			},
			{
				AreaTimeType.Current,
				"g2"
			}
		};

		private readonly UIPartsCharacterIcon.Size _iconSize;

		private readonly MasterGameCharacter _gameCharacter;

		private readonly string _iconSpriteName;

		int IUIPartsCharacterIconConfiguration.Character2DId => _gameCharacter.id;

		string IUIPartsCharacterIconConfiguration.IconSpriteName => _iconSpriteName;

		UIPartsCharacterIcon.Size IUIPartsCharacterIconConfiguration.IconSize => _iconSize;

		bool IUIPartsCharacterIconConfiguration.UseAssetBundle => false;

		global::UnityEngine.U2D.SpriteAtlas IUIPartsCharacterIconConfiguration.CharacterIconAtlas => null;

		public static string GetGameCharacterIconName(int gameCharacterId, AreaTimeType areaTimeType)
		{
			string text = _characterGradeDictionary[areaTimeType];
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance)
			{
				return "chr_ts_" + global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterResourceName(gameCharacterId) + "_" + text;
			}
			return $"chr_ts_{gameCharacterId}_{text}";
		}

		public static string GetGameCharacterMikuIconName(int gameCharacterId, UnitType unitType, AreaTimeType areaTimeType)
		{
			string text = _characterGradeDictionary[areaTimeType];
			if ((uint)(unitType + -1) <= 5u)
			{
				string text2;
				switch (unitType + -1)
				{
				case UnitType.light_sound:
					text2 = "chr_ts_21_6_";
					goto IL_00e0;
				case UnitType.street:
					text2 = "chr_ts_21_2_";
					goto IL_00e0;
				case UnitType.idol:
					text2 = "chr_ts_21_4_";
					goto IL_00e0;
				case UnitType.theme_park:
					text2 = "chr_ts_21_3_";
					goto IL_00e0;
				case UnitType.piapro:
					{
						text2 = "chr_ts_21_5_";
						goto IL_00e0;
					}
					IL_00e0:
					return text2 + text;
				}
			}
			return GetGameCharacterIconName(gameCharacterId, areaTimeType);
		}

		public GameCharacterIconConfiguration(Character2DModel character2D, UIPartsCharacterIcon.Size iconSize, AreaTimeType areaTimeType)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(character2D.CharacterId), character2D.Unit, iconSize, areaTimeType)
		{
		}

		public GameCharacterIconConfiguration(MasterGameCharacter gameCharacter, UnitType unitType, UIPartsCharacterIcon.Size iconSize, AreaTimeType areaTimeType)
		{
			if (gameCharacter != null)
			{
				_gameCharacter = gameCharacter;
				_iconSpriteName = GetGameCharacterIconName(unitType, areaTimeType);
				_iconSize = iconSize;
			}
			else
			{
				global::CP.LogUtility.LogError("MasterGameCharacterがnullです");
			}
		}

		private string GetGameCharacterIconName(UnitType unitType, AreaTimeType areaTimeType)
		{
			MasterGameCharacter gameCharacter = _gameCharacter;
			int id = gameCharacter.id;
			if (gameCharacter.SupportUnitType == SupportUnitType.full)
			{
				return GetGameCharacterMikuIconName(id, unitType, AreaTimeType.Current);
			}
			if (id != 0)
			{
				return GetGameCharacterIconName(id, areaTimeType);
			}
			return "chr_ts_empty";
		}
	}
}

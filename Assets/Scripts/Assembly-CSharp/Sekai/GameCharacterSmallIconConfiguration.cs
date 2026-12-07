using System.Collections.Generic;
using CP;
using UnityEngine.U2D;

namespace Sekai
{
	public sealed class GameCharacterSmallIconConfiguration : IUIPartsSmallCharacterIconConfiguration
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

		private string _iconSpriteName;

		bool IUIPartsSmallCharacterIconConfiguration.UseAssetBundle => false;

		global::UnityEngine.U2D.SpriteAtlas IUIPartsSmallCharacterIconConfiguration.CharacterIconAtlas => null;

		string IUIPartsSmallCharacterIconConfiguration.IconSpriteName => _iconSpriteName;

		public static string GetSmallCharacterIconSpriteName(int gameCharacterId, string appendText, AreaTimeType areaTimeType)
		{
			string text = _characterGradeDictionary[areaTimeType];
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.ExistsInstance)
			{
				return "chr_ts_90_" + global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCharacterResourceName(gameCharacterId) + appendText + "_" + text;
			}
			return $"chr_ts_90_{gameCharacterId}{appendText}_{text}";
		}

		public GameCharacterSmallIconConfiguration(Character2DModel character2D)
		{
			MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(character2D.CharacterId);
			if (masterGameCharacter != null)
			{
				Initialize(masterGameCharacter.id, (masterGameCharacter.SupportUnitType != SupportUnitType.full) ? "" : GetAppendText(character2D.Unit), AreaTimeType.Current);
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterGameCharacterが存在しません > characterId : {character2D.CharacterId}");
			}
		}

		public GameCharacterSmallIconConfiguration(int gameCharacterId)
		{
			Initialize(gameCharacterId, "", AreaTimeType.Current);
		}

		private void Initialize(int gameCharacterId, string appendText, AreaTimeType areaTimeType)
		{
			_iconSpriteName = GetSmallCharacterIconSpriteName(gameCharacterId, appendText, areaTimeType);
		}

		private string GetAppendText(UnitType unitType)
		{
			if ((uint)(unitType + -2) <= 4u)
			{
				return unitType switch
				{
					UnitType.theme_park => "_5", 
					UnitType.idol => "_3", 
					UnitType.street => "_4", 
					UnitType.light_sound => "_2", 
					_ => "_6", 
				};
			}
			return "";
		}
	}
}

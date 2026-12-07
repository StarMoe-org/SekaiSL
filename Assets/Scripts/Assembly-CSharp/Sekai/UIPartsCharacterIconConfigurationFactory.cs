using System.Collections.Generic;
using CP;
using UnityEngine.U2D;

namespace Sekai
{
	public static class UIPartsCharacterIconConfigurationFactory
	{
		public static IUIPartsCharacterIconConfiguration Create(Character2DModel character2D, UIPartsCharacterIcon.Size iconSize, AreaTimeType areaTimeType, global::UnityEngine.U2D.SpriteAtlas atlas = null)
		{
			Character2DModel.Character2DType characterType = character2D.CharacterType;
			switch (characterType)
			{
			case Character2DModel.Character2DType.game_character:
				return new GameCharacterIconConfiguration(character2D, iconSize, areaTimeType);
			default:
				global::CP.LogUtility.LogError($"キャラクタータイプが不正です > {characterType}");
				return null;
			case Character2DModel.Character2DType.sub_game_character:
				return new SubGameCharacterIconConfiguration(character2D, iconSize, atlas);
			case Character2DModel.Character2DType.mob:
				return new MobCharacterIconConfiguration(iconSize);
			}
		}

		public static IUIPartsCharacterIconConfiguration CreateVirtualLiveCharacterIcon(MasterVirtualLiveCharacter virtualLiveCharacter, UIPartsCharacterIcon.Size iconSize, global::System.Collections.Generic.IReadOnlyDictionary<string, global::UnityEngine.U2D.SpriteAtlas> atlases)
		{
			bool isRelateSubGameCharacter = virtualLiveCharacter.IsRelateSubGameCharacter;
			MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			if (isRelateSubGameCharacter)
			{
				MasterCharacter2D masterCharacter2D = instance.GetMasterCharacter2D(virtualLiveCharacter.subGameCharacter2dId);
				if (masterCharacter2D != null)
				{
					Character2DModel character2DModel = new Character2DModel(masterCharacter2D);
					bool flag = atlases.TryGetValue(AssetBundleNames.GetUIPartsCharacterIconAssetBundleName(character2DModel.CharacterIconAssetBundleName), out var value);
					return new SubGameCharacterIconConfiguration(character2DModel, iconSize, value);
				}
			}
			else
			{
				MasterGameCharacterUnit masterGameCharacterUnit = instance.GetMasterGameCharacterUnit(virtualLiveCharacter.gameCharacterUnitId);
				if (masterGameCharacterUnit == null)
				{
					return null;
				}
				MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId);
				if (masterGameCharacter != null)
				{
					return new GameCharacterIconConfiguration(masterGameCharacter, masterGameCharacterUnit.UnitType, iconSize, AreaTimeType.Current);
				}
			}
			return null;
		}
	}
}

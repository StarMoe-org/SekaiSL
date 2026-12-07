using CP;
using UnityEngine.U2D;

namespace Sekai
{
	public static class UIPartsSmallCharacterIconConfigurationFactory
	{
		public static IUIPartsSmallCharacterIconConfiguration Create(Character2DModel character2D, global::UnityEngine.U2D.SpriteAtlas characterIconAtlas = null)
		{
			Character2DModel.Character2DType characterType = character2D.CharacterType;
			switch (characterType)
			{
			case Character2DModel.Character2DType.game_character:
				return new GameCharacterSmallIconConfiguration(character2D);
			default:
				global::CP.LogUtility.LogError($"不正なキャラクタータイプです。アイコン設定が生成できません > {characterType}");
				return null;
			case Character2DModel.Character2DType.sub_game_character:
				return new SubGameCharacterSmallIconConfiguration(character2D, characterIconAtlas);
			}
		}
	}
}

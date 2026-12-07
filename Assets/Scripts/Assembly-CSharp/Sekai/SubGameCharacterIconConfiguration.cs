using CP;
using UnityEngine.U2D;

namespace Sekai
{
	public sealed class SubGameCharacterIconConfiguration : IUIPartsCharacterIconConfiguration
	{
		public const string CHARACTER_ICON_ATLAS_FILE_NAME = "CharacterIconAtlas";

		private readonly Character2DModel _character2D;

		private readonly int _subGameCharacterId;

		private readonly string _iconSpriteName;

		private readonly UIPartsCharacterIcon.Size _iconSize;

		private readonly bool _isUseAssetBundle;

		private global::UnityEngine.U2D.SpriteAtlas _characterIconAtlas;

		int IUIPartsCharacterIconConfiguration.Character2DId => _subGameCharacterId;

		string IUIPartsCharacterIconConfiguration.IconSpriteName => _iconSpriteName;

		UIPartsCharacterIcon.Size IUIPartsCharacterIconConfiguration.IconSize => _iconSize;

		bool IUIPartsCharacterIconConfiguration.UseAssetBundle => _character2D.IsUseCharacterIconAssetBundle;

		global::UnityEngine.U2D.SpriteAtlas IUIPartsCharacterIconConfiguration.CharacterIconAtlas => _characterIconAtlas;

		public SubGameCharacterIconConfiguration(Character2DModel character2D, UIPartsCharacterIcon.Size iconSize, global::UnityEngine.U2D.SpriteAtlas atlas)
		{
			int characterId = character2D.CharacterId;
			MasterSubGameCharacter masterSubGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterSubGameCharacter(characterId);
			if (masterSubGameCharacter != null)
			{
				_character2D = character2D;
				_iconSpriteName = $"chr_ts_sub_{_subGameCharacterId = masterSubGameCharacter.id}";
				_characterIconAtlas = atlas;
				_iconSize = iconSize;
			}
			else
			{
				global::CP.LogUtility.LogError($"MasterSubGameCharacterが存在しません > subGameCharacterId : {characterId}");
			}
		}
	}
}
